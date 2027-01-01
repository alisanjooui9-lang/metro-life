using System;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace MetroLife.Auth
{
    [Serializable]
    public sealed class MetroLifeChatMessage
    {
        public string id;
        public string channel_id;
        public string sender_id;
        public string body;
        public string created_at;
    }

    [Serializable]
    internal sealed class ChatMessageRows
    {
        public MetroLifeChatMessage[] items;
    }

    [Serializable]
    internal sealed class ChatMessagePayload
    {
        public string channel_id;
        public string sender_id;
        public string body;
    }

    [Serializable]
    internal sealed class ChatReportPayload
    {
        public string reporter_id;
        public string reported_player_id;
        public string chat_message_id;
        public string category;
        public string description;
    }

    /// <summary>
    /// Authenticated REST operations for the initial global chat.
    /// Live push subscription is a separate Realtime integration milestone.
    /// </summary>
    public sealed class MetroLifeChatService
    {
        private readonly MetroLifeAuthConfig config;
        private readonly MetroLifeAuthClient authClient;
        private float lastSendRealtime;

        public MetroLifeChatService(
            MetroLifeAuthConfig config,
            MetroLifeAuthClient authClient)
        {
            this.config = config ?? throw new ArgumentNullException(nameof(config));
            this.authClient = authClient ?? throw new ArgumentNullException(nameof(authClient));
        }

        public async Task<MetroLifeChatMessage[]> GetRecentMessagesAsync(
            string channelId = "global", int limit = 50)
        {
            ValidateChannel(channelId);
            var safeLimit = Math.Max(1, Math.Min(100, limit));
            var path = "/rest/v1/chat_messages?select=id,channel_id,sender_id,body,created_at"
                + "&channel_id=eq." + Uri.EscapeDataString(channelId)
                + "&moderation_state=eq.visible"
                + "&order=created_at.desc"
                + "&limit=" + safeLimit;

            var json = await GetAsync(path);
            var rows = JsonUtility.FromJson<ChatMessageRows>("{\"items\":" + json + "}");
            var messages = rows?.items ?? Array.Empty<MetroLifeChatMessage>();
            Array.Reverse(messages);
            return messages;
        }

        public async Task<MetroLifeChatMessage[]> GetMessagesAfterAsync(
            string iso8601Timestamp, string channelId = "global", int limit = 100)
        {
            ValidateChannel(channelId);
            if (string.IsNullOrWhiteSpace(iso8601Timestamp))
                return await GetRecentMessagesAsync(channelId, limit);

            if (!DateTimeOffset.TryParse(iso8601Timestamp, out var parsed))
                throw new ArgumentException("زمان آخرین پیام معتبر نیست.");

            var normalized = parsed.ToUniversalTime().ToString("o");
            var path = "/rest/v1/chat_messages?select=id,channel_id,sender_id,body,created_at"
                + "&channel_id=eq." + Uri.EscapeDataString(channelId)
                + "&moderation_state=eq.visible"
                + "&created_at=gt." + Uri.EscapeDataString(normalized)
                + "&order=created_at.asc"
                + "&limit=" + Math.Max(1, Math.Min(100, limit));

            var json = await GetAsync(path);
            var rows = JsonUtility.FromJson<ChatMessageRows>("{\"items\":" + json + "}");
            return rows?.items ?? Array.Empty<MetroLifeChatMessage>();
        }

        public async Task SendMessageAsync(string body, string channelId = "global")
        {
            ValidateChannel(channelId);
            var cleanBody = (body ?? string.Empty).Trim();

            if (cleanBody.Length == 0 || cleanBody.Length > 500)
                throw new ArgumentException("پیام باید بین ۱ تا ۵۰۰ نویسه باشد.");

            // UX-level throttle only. A trusted backend rate limit is still required.
            if (Time.realtimeSinceStartup - lastSendRealtime < 1.0f)
                throw new InvalidOperationException("برای ارسال پیام بعدی کمی صبر کن.");

            var userId = RequireUserId();
            var payload = new ChatMessagePayload
            {
                channel_id = channelId,
                sender_id = userId,
                body = cleanBody
            };

            await PostAsync("/rest/v1/chat_messages", payload);
            lastSendRealtime = Time.realtimeSinceStartup;
        }

        public async Task ReportMessageAsync(
            MetroLifeChatMessage message, string category, string description)
        {
            if (message == null || string.IsNullOrWhiteSpace(message.id))
                throw new ArgumentException("پیام انتخاب‌شده معتبر نیست.");
            if (string.IsNullOrWhiteSpace(category) || category.Trim().Length > 40)
                throw new ArgumentException("دسته‌بندی گزارش معتبر نیست.");
            if (string.IsNullOrWhiteSpace(description) ||
                description.Trim().Length < 5 || description.Trim().Length > 1000)
                throw new ArgumentException("توضیحات گزارش باید بین ۵ تا ۱۰۰۰ نویسه باشد.");

            var payload = new ChatReportPayload
            {
                reporter_id = RequireUserId(),
                reported_player_id = message.sender_id,
                chat_message_id = message.id,
                category = category.Trim(),
                description = description.Trim()
            };

            await PostAsync("/rest/v1/player_reports", payload);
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

        private async Task PostAsync(string path, object payload)
        {
            var body = Encoding.UTF8.GetBytes(JsonUtility.ToJson(payload));
            using (var request = new UnityWebRequest(
                config.ProjectUrl + path, UnityWebRequest.kHttpVerbPOST))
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

        private void ApplyHeaders(UnityWebRequest request)
        {
            if (!config.IsConfigured)
                throw new InvalidOperationException("تنظیمات Supabase کامل نیست.");

            var session = authClient.CurrentSession;
            if (session == null || !session.IsValid)
                throw new InvalidOperationException("برای استفاده از چت ابتدا وارد حساب شو.");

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

        private static void ValidateChannel(string channelId)
        {
            if (string.IsNullOrWhiteSpace(channelId) || channelId.Length > 48)
                throw new ArgumentException("شناسه کانال معتبر نیست.");

            for (var i = 0; i < channelId.Length; i++)
            {
                var ch = channelId[i];
                var valid = (ch >= 'a' && ch <= 'z')
                    || (ch >= '0' && ch <= '9')
                    || ch == '_' || ch == '-';
                if (!valid)
                    throw new ArgumentException("شناسه کانال فقط می‌تواند شامل حروف کوچک انگلیسی، عدد، خط تیره و زیرخط باشد.");
            }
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
            throw new InvalidOperationException("خطای چت: " + details);
        }
    }
}
