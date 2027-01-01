using System;
using System.Threading.Tasks;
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

        public MetroLifeAuthClient AuthClient => authClient;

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
            authClient.SignedIn += HandleSignedIn;
            Application.deepLinkActivated += HandleDeepLink;

            if (!string.IsNullOrEmpty(Application.absoluteURL))
                HandleDeepLink(Application.absoluteURL);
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

            if (!url.StartsWith(authConfig.RedirectUrl, StringComparison.OrdinalIgnoreCase))
                return;

            handlingCallback = true;
            try
            {
                var session = await authClient.CompleteGoogleSignInAsync(url);
                AuthenticationCompleted?.Invoke(session);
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
