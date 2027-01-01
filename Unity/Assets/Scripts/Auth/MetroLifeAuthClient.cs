using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace MetroLife.Auth
{
    [Serializable]
    public sealed class MetroLifeAuthUser
    {
        public string id;
        public string email;
        public string role;
        public string created_at;
    }

    [Serializable]
    public sealed class MetroLifeAuthSession
    {
        public string access_token;
        public string refresh_token;
        public int expires_in;
        public string token_type;
        public MetroLifeAuthUser user;

        public bool IsValid =>
            !string.IsNullOrWhiteSpace(access_token) &&
            !string.IsNullOrWhiteSpace(refresh_token) &&
            user != null &&
            !string.IsNullOrWhiteSpace(user.id);
    }

    [Serializable]
    internal sealed class AuthEmptyResponse { }

    [Serializable]
    internal sealed class AuthErrorPayload
    {
        public string message;
        public string error_description;
        public string msg;
        public string error;
    }

    [Serializable]
    internal sealed class PasswordRequest
    {
        public string email;
        public string password;
        public UserMetadata data;
    }

    [Serializable]
    internal sealed class UserMetadata
    {
        public string display_name;
    }

    [Serializable]
    internal sealed class RefreshRequest
    {
        public string refresh_token;
    }

    [Serializable]
    internal sealed class RecoveryRequest
    {
        public string email;
        public string redirect_to;
    }

    [Serializable]
    internal sealed class PkceRequest
    {
        public string auth_code;
        public string code_verifier;
    }

    /// <summary>
    /// Supabase Auth REST client for Unity.
    /// Uses only the project's publishable/anon key. Never place a service-role key here.
    /// Tokens are held in memory in this initial implementation.
    /// </summary>
    public sealed class MetroLifeAuthClient
    {
        private readonly MetroLifeAuthConfig config;
        private MetroLifeAuthSession currentSession;
        private string pendingCodeVerifier;

        public MetroLifeAuthSession CurrentSession => currentSession;
        public DateTime SessionExpiresAtUtc { get; private set; }
        public bool IsSignedIn => currentSession != null && currentSession.IsValid;

        public event Action<MetroLifeAuthSession> SignedIn;
        public event Action SignedOut;

        public MetroLifeAuthClient(MetroLifeAuthConfig config)
        {
            this.config = config ?? throw new ArgumentNullException(nameof(config));
            if (!config.IsConfigured)
                Debug.LogWarning("[METRO LIFE] Supabase config is not complete. Add your project URL, publishable key, and redirect URL in the Inspector.");
        }

        public async Task<MetroLifeAuthSession> SignUpWithEmailAsync(
            string email, string password, string displayName)
        {
            ValidateCredentials(email, password);
            if (string.IsNullOrWhiteSpace(displayName) ||
                displayName.Trim().Length < 3 || displayName.Trim().Length > 20)
                throw new ArgumentException("نام بازیکن باید بین ۳ تا ۲۰ نویسه باشد.");

            var payload = new PasswordRequest
            {
                email = email.Trim(),
                password = password,
                data = new UserMetadata { display_name = displayName.Trim() }
            };

            var response = await SendJsonAsync<MetroLifeAuthSession>(
                "/auth/v1/signup", payload, null);

            if (response != null && response.IsValid)
                SetSession(response);

            // With email confirmation enabled, Supabase may return a user without a session.
            return response;
        }

        public async Task<MetroLifeAuthSession> SignInWithEmailAsync(
            string email, string password)
        {
            ValidateCredentials(email, password);
            var response = await SendJsonAsync<MetroLifeAuthSession>(
                "/auth/v1/token?grant_type=password",
                new PasswordRequest { email = email.Trim(), password = password },
                null);

            EnsureValidSession(response);
            SetSession(response);
            return response;
        }

        public async Task SendPasswordRecoveryAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                throw new ArgumentException("ایمیل معتبر وارد کنید.");

            await SendJsonAsync<AuthEmptyResponse>(
                "/auth/v1/recover",
                new RecoveryRequest
                {
                    email = email.Trim(),
                    redirect_to = config.RedirectUrl
                },
                null);
        }

        public async Task<MetroLifeAuthSession> RefreshSessionAsync()
        {
            if (currentSession == null ||
                string.IsNullOrWhiteSpace(currentSession.refresh_token))
                throw new InvalidOperationException("نشست فعالی برای تمدید وجود ندارد.");

            var response = await SendJsonAsync<MetroLifeAuthSession>(
                "/auth/v1/token?grant_type=refresh_token",
                new RefreshRequest { refresh_token = currentSession.refresh_token },
                null);

            EnsureValidSession(response);
            SetSession(response);
            return response;
        }

        public async Task SignOutAsync()
        {
            try
            {
                if (currentSession != null &&
                    !string.IsNullOrWhiteSpace(currentSession.access_token))
                {
                    await SendEmptyAsync(
                        "/auth/v1/logout",
                        currentSession.access_token);
                }
            }
            finally
            {
                currentSession = null;
                SessionExpiresAtUtc = DateTime.MinValue;
                pendingCodeVerifier = null;
                SignedOut?.Invoke();
            }
        }

        /// <summary>
        /// Opens Supabase Google OAuth using PKCE and a registered mobile deep link.
        /// Add the exact redirect URI to Supabase Auth URL Configuration.
        /// </summary>
        public void BeginGoogleSignIn()
        {
            EnsureConfigured();

            pendingCodeVerifier = CreateCodeVerifier();
            var challenge = CreateCodeChallenge(pendingCodeVerifier);

            var url = config.ProjectUrl + "/auth/v1/authorize" +
                "?provider=google" +
                "&redirect_to=" + Uri.EscapeDataString(config.RedirectUrl) +
                "&code_challenge=" + Uri.EscapeDataString(challenge) +
                "&code_challenge_method=s256";

            Application.OpenURL(url);
        }

        /// <summary>
        /// Call this with the callback URL received by AuthDeepLinkReceiver.
        /// </summary>
        public async Task<MetroLifeAuthSession> CompleteGoogleSignInAsync(string callbackUrl)
        {
            EnsureConfigured();
            if (string.IsNullOrWhiteSpace(pendingCodeVerifier))
                throw new InvalidOperationException("درخواست ورود گوگل منقضی شده است. دوباره تلاش کنید.");

            if (!Uri.TryCreate(callbackUrl, UriKind.Absolute, out var callback))
                throw new ArgumentException("آدرس بازگشت ورود معتبر نیست.");

            var query = ParseQuery(callback.Query);
            if (query.TryGetValue("error_description", out var errorDescription))
                throw new InvalidOperationException(Uri.UnescapeDataString(errorDescription.Replace("+", " ")));
            if (query.TryGetValue("error", out var error))
                throw new InvalidOperationException("Google sign-in failed: " + error);
            if (!query.TryGetValue("code", out var code) || string.IsNullOrWhiteSpace(code))
                throw new InvalidOperationException("کد تأیید ورود در آدرس بازگشت وجود ندارد.");

            var verifier = pendingCodeVerifier;
            pendingCodeVerifier = null;

            var response = await SendJsonAsync<MetroLifeAuthSession>(
                "/auth/v1/token?grant_type=pkce",
                new PkceRequest
                {
                    auth_code = Uri.UnescapeDataString(code),
                    code_verifier = verifier
                },
                null);

            EnsureValidSession(response);
            SetSession(response);
            return response;
        }

        private void SetSession(MetroLifeAuthSession session)
        {
            currentSession = session;
            SessionExpiresAtUtc = DateTime.UtcNow.AddSeconds(
                Math.Max(60, session.expires_in));
            SignedIn?.Invoke(currentSession);
        }

        private void EnsureConfigured()
        {
            if (!config.IsConfigured)
                throw new InvalidOperationException("ابتدا Supabase URL، publishable key و redirect URL را در تنظیمات بازی وارد کنید.");
        }

        private static void EnsureValidSession(MetroLifeAuthSession session)
        {
            if (session == null || !session.IsValid)
                throw new InvalidOperationException("پاسخ احراز هویت کامل نبود یا نشست معتبر دریافت نشد.");
        }

        private static void ValidateCredentials(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                throw new ArgumentException("ایمیل معتبر وارد کنید.");
            if (string.IsNullOrEmpty(password) || password.Length < 8)
                throw new ArgumentException("رمز عبور باید حداقل ۸ نویسه داشته باشد.");
        }

        private async Task<T> SendJsonAsync<T>(string path, object payload, string accessToken)
        {
            EnsureConfigured();
            var json = JsonUtility.ToJson(payload);
            var body = Encoding.UTF8.GetBytes(json);

            using (var request = new UnityWebRequest(config.ProjectUrl + path, UnityWebRequest.kHttpVerbPOST))
            {
                request.uploadHandler = new UploadHandlerRaw(body);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.timeout = config.RequestTimeoutSeconds;
                request.SetRequestHeader("Content-Type", "application/json");
                request.SetRequestHeader("Accept", "application/json");
                request.SetRequestHeader("apikey", config.PublishableKey);
                if (!string.IsNullOrWhiteSpace(accessToken))
                    request.SetRequestHeader("Authorization", "Bearer " + accessToken);

                await SendRequestAsync(request);
                var responseText = request.downloadHandler?.text ?? string.Empty;

                if (request.result != UnityWebRequest.Result.Success)
                    throw new InvalidOperationException(ExtractError(responseText, request.error));

                if (string.IsNullOrWhiteSpace(responseText))
                    return default(T);

                try { return JsonUtility.FromJson<T>(responseText); }
                catch (Exception ex)
                {
                    throw new InvalidOperationException("پاسخ سرور قابل خواندن نبود.", ex);
                }
            }
        }

        private async Task SendEmptyAsync(string path, string accessToken)
        {
            EnsureConfigured();
            using (var request = new UnityWebRequest(config.ProjectUrl + path, UnityWebRequest.kHttpVerbPOST))
            {
                request.uploadHandler = new UploadHandlerRaw(Array.Empty<byte>());
                request.downloadHandler = new DownloadHandlerBuffer();
                request.timeout = config.RequestTimeoutSeconds;
                request.SetRequestHeader("Content-Type", "application/json");
                request.SetRequestHeader("apikey", config.PublishableKey);
                request.SetRequestHeader("Authorization", "Bearer " + accessToken);

                await SendRequestAsync(request);
                if (request.result != UnityWebRequest.Result.Success)
                    throw new InvalidOperationException(ExtractError(
                        request.downloadHandler?.text, request.error));
            }
        }

        private static async Task SendRequestAsync(UnityWebRequest request)
        {
            var operation = request.SendWebRequest();
            while (!operation.isDone)
                await Task.Yield();
        }

        private static string ExtractError(string response, string fallback)
        {
            if (!string.IsNullOrWhiteSpace(response))
            {
                try
                {
                    var parsed = JsonUtility.FromJson<AuthErrorPayload>(response);
                    if (parsed != null)
                    {
                        if (!string.IsNullOrWhiteSpace(parsed.msg)) return parsed.msg;
                        if (!string.IsNullOrWhiteSpace(parsed.message)) return parsed.message;
                        if (!string.IsNullOrWhiteSpace(parsed.error_description)) return parsed.error_description;
                        if (!string.IsNullOrWhiteSpace(parsed.error)) return parsed.error;
                    }
                }
                catch { /* Use the transport fallback below. */ }
            }
            return string.IsNullOrWhiteSpace(fallback) ? "خطای ارتباط با سرور احراز هویت." : fallback;
        }

        private static string CreateCodeVerifier()
        {
            const string alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._~";
            var bytes = new byte[64];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(bytes);

            var chars = new char[bytes.Length];
            for (var i = 0; i < bytes.Length; i++)
                chars[i] = alphabet[bytes[i] % alphabet.Length];
            return new string(chars);
        }

        private static string CreateCodeChallenge(string verifier)
        {
            using (var sha = SHA256.Create())
            {
                var hash = sha.ComputeHash(Encoding.ASCII.GetBytes(verifier));
                return Convert.ToBase64String(hash)
                    .TrimEnd('=')
                    .Replace('+', '-')
                    .Replace('/', '_');
            }
        }

        private static System.Collections.Generic.Dictionary<string, string> ParseQuery(string query)
        {
            var result = new System.Collections.Generic.Dictionary<string, string>();
            if (string.IsNullOrEmpty(query)) return result;

            var parts = query.TrimStart('?').Split('&');
            foreach (var part in parts)
            {
                if (string.IsNullOrEmpty(part)) continue;
                var pair = part.Split(new[] { '=' }, 2);
                var key = Uri.UnescapeDataString(pair[0].Replace("+", " "));
                var value = pair.Length > 1 ? pair[1] : string.Empty;
                result[key] = value;
            }
            return result;
        }
    }
}
