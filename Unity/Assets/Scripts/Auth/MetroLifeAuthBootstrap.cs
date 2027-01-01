using System;
using System.Threading.Tasks;
using System.Collections;
using UnityEngine;

namespace MetroLife.Auth
{
    /// <summary>
    /// Scene-level bridge between Unity deep links and the Supabase PKCE callback.
    /// Place one instance in the first scene and assign the Auth Config asset.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MetroLifeAuthBootstrap : MonoBehaviour
    {
        [SerializeField] private MetroLifeAuthConfig authConfig;
        private MetroLifeAuthClient authClient;
        private bool handlingCallback;
        private bool refreshingSession;

        public MetroLifeAuthClient AuthClient => authClient;
        public MetroLifePlayerDataService PlayerData { get; private set; }
        public MetroLifeChatService Chat { get; private set; }
        public MetroLifeCityDataService CityData { get; private set; }

        public event Action<MetroLifeAuthSession> AuthenticationCompleted;
        public event Action<string> AuthenticationFailed;

        private void Awake()
        {
            var existing = FindObjectsOfType<MetroLifeAuthBootstrap>();
            if (existing.Length > 1)
            {
                Destroy(gameObject);
                return;
            }

            DontDestroyOnLoad(gameObject);

            if (authConfig == null)
            {
                Debug.LogError("[METRO LIFE] Auth Config asset is not assigned.");
                AuthenticationFailed?.Invoke("تنظیمات ورود بازی مشخص نشده است.");
                return;
            }

            authClient = new MetroLifeAuthClient(authConfig);
            PlayerData = new MetroLifePlayerDataService(authConfig, authClient);
            Chat = new MetroLifeChatService(authConfig, authClient);
            CityData = new MetroLifeCityDataService(authConfig, authClient);
            authClient.SignedIn += HandleSignedIn;
            StartCoroutine(SessionRefreshLoop());
            Application.deepLinkActivated += HandleDeepLink;

            if (!string.IsNullOrEmpty(Application.absoluteURL))
                HandleDeepLink(Application.absoluteURL);
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus)
                RefreshIfNeeded();
        }

        private IEnumerator SessionRefreshLoop()
        {
            var wait = new WaitForSecondsRealtime(30f);
            while (true)
            {
                yield return wait;
                RefreshIfNeeded();
            }
        }

        private async void RefreshIfNeeded()
        {
            if (refreshingSession || authClient == null || !authClient.IsSignedIn)
                return;

            if (authClient.SessionExpiresAtUtc > DateTime.UtcNow.AddMinutes(2))
                return;

            refreshingSession = true;
            try
            {
                await authClient.RefreshSessionAsync();
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[METRO LIFE] Session refresh failed: " + ex.Message);
                AuthenticationFailed?.Invoke("نشست ورود نیاز به تمدید دارد. دوباره وارد شو.");
            }
            finally
            {
                refreshingSession = false;
            }
        }

        private void OnDestroy()
        {
            Application.deepLinkActivated -= HandleDeepLink;
            if (authClient != null)
                authClient.SignedIn -= HandleSignedIn;
        }

        private void HandleSignedIn(MetroLifeAuthSession session)
        {
            AuthenticationCompleted?.Invoke(session);
        }

        private async void HandleDeepLink(string url)
        {
            if (handlingCallback || authClient == null ||
                string.IsNullOrWhiteSpace(url))
                return;

            if (!IsExpectedRedirect(url, authConfig.RedirectUrl))
                return;

            handlingCallback = true;
            try
            {
                await authClient.CompleteGoogleSignInAsync(url);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[METRO LIFE] Authentication callback failed: " + ex.Message);
                AuthenticationFailed?.Invoke(ex.Message);
            }
            finally
            {
                handlingCallback = false;
            }
        }

        private static bool IsExpectedRedirect(string callbackUrl, string expectedUrl)
        {
            if (!Uri.TryCreate(callbackUrl, UriKind.Absolute, out var callback) ||
                !Uri.TryCreate(expectedUrl, UriKind.Absolute, out var expected))
                return false;

            return string.Equals(callback.Scheme, expected.Scheme, StringComparison.OrdinalIgnoreCase)
                && string.Equals(callback.Host, expected.Host, StringComparison.OrdinalIgnoreCase)
                && string.Equals(callback.AbsolutePath.TrimEnd('/'),
                    expected.AbsolutePath.TrimEnd('/'), StringComparison.OrdinalIgnoreCase);
        }

        public Task<MetroLifeAuthSession> RegisterAsync(
            string email, string password, string displayName)
        {
            EnsureClient();
            return authClient.SignUpWithEmailAsync(email, password, displayName);
        }

        public Task<MetroLifeAuthSession> LoginAsync(string email, string password)
        {
            EnsureClient();
            return authClient.SignInWithEmailAsync(email, password);
        }

        public Task RecoverPasswordAsync(string email)
        {
            EnsureClient();
            return authClient.SendPasswordRecoveryAsync(email);
        }

        public void LoginWithGoogle()
        {
            EnsureClient();
            authClient.BeginGoogleSignIn();
        }

        public Task LogoutAsync()
        {
            EnsureClient();
            return authClient.SignOutAsync();
        }

        private void EnsureClient()
        {
            if (authClient == null)
                throw new InvalidOperationException(
                    "MetroLifeAuthBootstrap is not configured. Assign the Auth Config asset.");
        }
    }
}
