using System;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MetroLife.Auth
{
    /// <summary>
    /// Lightweight UI adapter for a Unity login/register screen.
    /// Assign TMP fields, buttons, and optional mode containers in the Inspector.
    /// </summary>
    public sealed class MetroLifeAuthPanel : MonoBehaviour
    {
        [Header("Input fields")]
        [SerializeField] private TMP_InputField emailInput;
        [SerializeField] private TMP_InputField passwordInput;
        [SerializeField] private TMP_InputField confirmPasswordInput;
        [SerializeField] private TMP_InputField displayNameInput;

        [Header("Actions")]
        [SerializeField] private Button loginButton;
        [SerializeField] private Button registerButton;
        [SerializeField] private Button googleButton;
        [SerializeField] private Button recoverButton;
        [SerializeField] private Button switchModeButton;

        [Header("Optional visual states")]
        [SerializeField] private GameObject registerFieldsRoot;
        [SerializeField] private GameObject loginFieldsRoot;
        [SerializeField] private TMP_Text statusText;
        [SerializeField] private TMP_Text switchModeLabel;

        private MetroLifeAuthBootstrap bootstrap;
        private bool isBusy;
        private bool isRegisterMode;

        private void Awake()
        {
            if (loginButton != null) loginButton.onClick.AddListener(LoginPressed);
            if (registerButton != null) registerButton.onClick.AddListener(RegisterPressed);
            if (googleButton != null) googleButton.onClick.AddListener(GooglePressed);
            if (recoverButton != null) recoverButton.onClick.AddListener(RecoverPressed);
            if (switchModeButton != null) switchModeButton.onClick.AddListener(ToggleMode);

            SetRegisterMode(false);
            SetStatus(string.Empty);
        }

        private void Start()
        {
            bootstrap = FindObjectOfType<MetroLifeAuthBootstrap>();
            if (bootstrap == null)
            {
                SetStatus("سرویس ورود بازی در صحنه پیدا نشد.", true);
                SetButtonsInteractable(false);
                return;
            }

            bootstrap.AuthenticationCompleted += OnAuthenticationCompleted;
            bootstrap.AuthenticationFailed += OnAuthenticationFailed;
        }

        private void OnDestroy()
        {
            if (loginButton != null) loginButton.onClick.RemoveListener(LoginPressed);
            if (registerButton != null) registerButton.onClick.RemoveListener(RegisterPressed);
            if (googleButton != null) googleButton.onClick.RemoveListener(GooglePressed);
            if (recoverButton != null) recoverButton.onClick.RemoveListener(RecoverPressed);
            if (switchModeButton != null) switchModeButton.onClick.RemoveListener(ToggleMode);

            if (bootstrap != null)
            {
                bootstrap.AuthenticationCompleted -= OnAuthenticationCompleted;
                bootstrap.AuthenticationFailed -= OnAuthenticationFailed;
            }
        }

        public void SetRegisterMode(bool enabled)
        {
            isRegisterMode = enabled;
            if (registerFieldsRoot != null) registerFieldsRoot.SetActive(enabled);
            if (loginFieldsRoot != null) loginFieldsRoot.SetActive(!enabled);
            if (switchModeLabel != null)
                switchModeLabel.text = enabled
                    ? "حساب داری؟ ورود"
                    : "حساب نداری؟ ثبت‌نام";
            SetStatus(string.Empty);
        }

        public void ToggleMode()
        {
            if (isBusy) return;
            SetRegisterMode(!isRegisterMode);
        }

        public async void LoginPressed()
        {
            if (!CanSubmit()) return;
            if (!ValidateEmailAndPassword(out var email, out var password)) return;
            await RunBusyAsync(async () =>
            {
                await bootstrap.LoginAsync(email, password);
            });
        }

        public async void RegisterPressed()
        {
            if (!CanSubmit()) return;
            if (!ValidateEmailAndPassword(out var email, out var password)) return;

            var displayName = displayNameInput != null ? displayNameInput.text.Trim() : string.Empty;
            if (displayName.Length < 3 || displayName.Length > 20)
            {
                SetStatus("نام بازیکن باید بین ۳ تا ۲۰ نویسه باشد.", true);
                return;
            }

            var confirmation = confirmPasswordInput != null ? confirmPasswordInput.text : string.Empty;
            if (!string.Equals(password, confirmation, StringComparison.Ordinal))
            {
                SetStatus("تکرار رمز عبور با رمز اصلی یکسان نیست.", true);
                return;
            }

            await RunBusyAsync(async () =>
            {
                var session = await bootstrap.RegisterAsync(email, password, displayName);
                if (session == null || !session.IsValid)
                    SetStatus("حساب ساخته شد؛ ایمیل خود را برای تأیید حساب بررسی کن.");
            });
        }

        public void GooglePressed()
        {
            if (!CanSubmit()) return;
            try
            {
                bootstrap.LoginWithGoogle();
                SetStatus("صفحه ورود گوگل باز شد. پس از تأیید، به بازی برمی‌گردی.");
            }
            catch (Exception ex)
            {
                SetStatus(ex.Message, true);
            }
        }

        public async void RecoverPressed()
        {
            if (!CanSubmit()) return;
            var email = emailInput != null ? emailInput.text.Trim() : string.Empty;
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                SetStatus("ابتدا ایمیل معتبر خود را وارد کن.", true);
                return;
            }

            await RunBusyAsync(async () =>
            {
                await bootstrap.RecoverPasswordAsync(email);
                SetStatus("اگر حسابی با این ایمیل وجود داشته باشد، راهنمای بازیابی ارسال می‌شود.");
            });
        }

        private async Task RunBusyAsync(Func<Task> action)
        {
            SetBusy(true);
            SetStatus("در حال اتصال به سرور...");
            try
            {
                await action();
            }
            catch (Exception ex)
            {
                SetStatus(ex.Message, true);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private bool ValidateEmailAndPassword(out string email, out string password)
        {
            email = emailInput != null ? emailInput.text.Trim() : string.Empty;
            password = passwordInput != null ? passwordInput.text : string.Empty;

            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                SetStatus("ایمیل معتبر وارد کن.", true);
                return false;
            }

            if (password.Length < 8)
            {
                SetStatus("رمز عبور باید حداقل ۸ نویسه داشته باشد.", true);
                return false;
            }

            return true;
        }

        private bool CanSubmit()
        {
            if (isBusy) return false;
            if (bootstrap == null)
            {
                SetStatus("سرویس ورود آماده نیست.", true);
                return false;
            }
            return true;
        }

        private void SetBusy(bool busy)
        {
            isBusy = busy;
            SetButtonsInteractable(!busy);
        }

        private void SetButtonsInteractable(bool interactable)
        {
            if (loginButton != null) loginButton.interactable = interactable;
            if (registerButton != null) registerButton.interactable = interactable;
            if (googleButton != null) googleButton.interactable = interactable;
            if (recoverButton != null) recoverButton.interactable = interactable;
            if (switchModeButton != null) switchModeButton.interactable = interactable;
        }

        private void SetStatus(string message, bool isError = false)
        {
            if (statusText == null) return;
            statusText.text = message ?? string.Empty;
            statusText.color = isError
                ? new Color(1f, 0.38f, 0.38f)
                : new Color(0.72f, 0.82f, 0.92f);
        }

        private void OnAuthenticationCompleted(MetroLifeAuthSession session)
        {
            var name = session?.user?.email;
            SetStatus(string.IsNullOrWhiteSpace(name)
                ? "ورود موفق بود."
                : "ورود موفق بود: " + name);
        }

        private void OnAuthenticationFailed(string message)
        {
            SetStatus(message, true);
        }
    }
}
