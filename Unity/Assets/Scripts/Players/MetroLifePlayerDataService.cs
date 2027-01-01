using System;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using MetroLife.Core;

namespace MetroLife.Auth
{
    [Serializable]
    internal sealed class ProfileRow
    {
        public string id;
        public string display_name;
        public string avatar_key;
    }

    [Serializable]
    internal sealed class ProfileRows
    {
        public ProfileRow[] items;
    }

    [Serializable]
    internal sealed class WalletRow
    {
        public long coin;
        public long gem;
    }

    [Serializable]
    internal sealed class WalletRows
    {
        public WalletRow[] items;
    }

    [Serializable]
    internal sealed class PlayerReportPayload
    {
        public string reporter_id;
        public string reported_player_id;
        public string category;
        public string description;
    }

    /// <summary>
    /// Reads the signed-in player's profile and wallet through Supabase REST.
    /// Wallet and profile writes are intentionally not exposed by this client service.
    /// </summary>
    public sealed class MetroLifePlayerDataService
    {
        private readonly MetroLifeAuthConfig config;
        private readonly MetroLifeAuthClient authClient;

        public MetroLifePlayerDataService(
            MetroLifeAuthConfig config,
            MetroLifeAuthClient authClient)
        {
            this.config = config ?? throw new ArgumentNullException(nameof(config));
            this.authClient = authClient ?? throw new ArgumentNullException(nameof(authClient));
        }

        public async Task<PlayerProfileData> GetMyProfileAsync()
        {
            var userId = RequireUserId();
            var path = "/rest/v1/profiles?select=id,display_name,avatar_key&id=eq."
                + Uri.EscapeDataString(userId);

            var json = await GetAsync(path);
            var rows = JsonUtility.FromJson<ProfileRows>("{\"items\":" + json + "}");
            if (rows?.items == null || rows.items.Length == 0)
                throw new InvalidOperationException("پروفایل بازیکن هنوز ساخته نشده است.");

            var row = rows.items[0];
            return new PlayerProfileData(row.id, row.display_name, row.avatar_key);
        }

        public async Task<WalletSnapshot> GetMyWalletAsync()
        {
            var userId = RequireUserId();
            var path = "/rest/v1/player_wallets?select=coin,gem&player_id=eq."
                + Uri.EscapeDataString(userId);

            var json = await GetAsync(path);
            var rows = JsonUtility.FromJson<WalletRows>("{\"items\":" + json + "}");
            if (rows?.items == null || rows.items.Length == 0)
                throw new InvalidOperationException("کیف پول بازیکن هنوز ساخته نشده است.");

            return new WalletSnapshot(rows.items[0].coin, rows.items[0].gem);
        }

        public async Task SubmitPlayerReportAsync(
            string reportedPlayerId, string category, string description)
        {
            var reporterId = RequireUserId();

            if (string.IsNullOrWhiteSpace(reportedPlayerId))
                throw new ArgumentException("شناسه بازیکن گزارش‌شده معتبر نیست.");
            if (string.IsNullOrWhiteSpace(category) || category.Trim().Length > 40)
                throw new ArgumentException("دسته‌بندی گزارش معتبر نیست.");
            if (string.IsNullOrWhiteSpace(description) ||
                description.Trim().Length < 5 || description.Trim().Length > 1000)
                throw new ArgumentException("توضیحات گزارش باید بین ۵ تا ۱۰۰۰ نویسه باشد.");

            var payload = new PlayerReportPayload
            {
                reporter_id = reporterId,
                reported_player_id = reportedPlayerId,
                category = category.Trim(),
                description = description.Trim()
            };

            var body = Encoding.UTF8.GetBytes(JsonUtility.ToJson(payload));
            using (var request = new UnityWebRequest(
                config.ProjectUrl + "/rest/v1/player_reports",
                UnityWebRequest.kHttpVerbPOST))
            {
                request.uploadHandler = new UploadHandlerRaw(body);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.timeout = config.RequestTimeoutSeconds;
                ApplyHeaders(request);
                request.SetRequestHeader("Content-Type", "application/json");
                request.SetRequestHeader("Prefer", "return=minimal");

                await SendAsync(request);
                EnsureSuccess(request);
            }
        }

        private async Task<string> GetAsync(string path)
        {
            using (var request = UnityWebRequest.Get(config.ProjectUrl + path))
            {
                request.timeout = config.RequestTimeoutSeconds;
                ApplyHeaders(request);
                await SendAsync(request);
                EnsureSuccess(request);
                return request.downloadHandler?.text ?? "[]";
            }
        }

        private void ApplyHeaders(UnityWebRequest request)
        {
            var session = authClient.CurrentSession;
            if (session == null || !session.IsValid)
                throw new InvalidOperationException("ابتدا وارد حساب کاربری شو.");

            if (!config.IsConfigured)
                throw new InvalidOperationException("تنظیمات Supabase کامل نیست.");

            request.SetRequestHeader("apikey", config.PublishableKey);
            request.SetRequestHeader("Authorization", "Bearer " + session.access_token);
            request.SetRequestHeader("Accept", "application/json");
            request.SetRequestHeader("Accept-Profile", "public");
            request.SetRequestHeader("Content-Profile", "public");
        }

        private string RequireUserId()
        {
            var session = authClient.CurrentSession;
            if (session == null || !session.IsValid)
                throw new InvalidOperationException("ابتدا وارد حساب کاربری شو.");
            return session.user.id;
        }

        private static async Task SendAsync(UnityWebRequest request)
        {
            var operation = request.SendWebRequest();
            while (!operation.isDone)
                await Task.Yield();
        }

        private static void EnsureSuccess(UnityWebRequest request)
        {
            if (request.result == UnityWebRequest.Result.Success) return;

            var details = request.downloadHandler?.text;
            if (string.IsNullOrWhiteSpace(details)) details = request.error;
            throw new InvalidOperationException(
                "خطای دریافت اطلاعات بازیکن: " + details);
        }
    }
}
