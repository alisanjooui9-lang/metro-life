using UnityEngine;

namespace MetroLife.Auth
{
    [CreateAssetMenu(
        fileName = "MetroLifeAuthConfig",
        menuName = "METRO LIFE/Authentication Config")]
    public sealed class MetroLifeAuthConfig : ScriptableObject
    {
        [Header("Supabase project")]
        [SerializeField] private string projectUrl = "https://mwddkefqelnarrmjfmkn.supabase.co";
        [SerializeField] private string publishableKey = "sb_publishable_nOU9WnfJYioP_ve5uTy2kQ_oGb4WRBt";

        [Header("Mobile OAuth")]
        [Tooltip("Must exactly match a Redirect URL allowed in Supabase Auth settings.")]
        [SerializeField] private string redirectUrl = "metrolife://auth/callback";

        [Header("Network")]
        [SerializeField, Min(5)] private int requestTimeoutSeconds = 25;

        public string ProjectUrl => NormalizeProjectUrl(projectUrl);
        public string PublishableKey => publishableKey?.Trim() ?? string.Empty;
        public string RedirectUrl => redirectUrl?.Trim() ?? string.Empty;
        public int RequestTimeoutSeconds => Mathf.Max(5, requestTimeoutSeconds);

        public bool IsConfigured =>
            IsValidHttpsUrl(ProjectUrl) &&
            !string.IsNullOrWhiteSpace(PublishableKey) &&
            !PublishableKey.Contains("YOUR_") &&
            UriIsValid(RedirectUrl);

        private static string NormalizeProjectUrl(string value)
        {
            return (value ?? string.Empty).Trim().TrimEnd('/');
        }

        private static bool IsValidHttpsUrl(string value)
        {
            return System.Uri.TryCreate(value, System.UriKind.Absolute, out var uri)
                && uri.Scheme == System.Uri.UriSchemeHttps;
        }

        private static bool UriIsValid(string value)
        {
            return System.Uri.TryCreate(value, System.UriKind.Absolute, out _);
        }
    }
}
