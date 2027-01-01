using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MetroLife.Auth
{
    /// <summary>
    /// Simple global-chat UI adapter with bounded polling and message de-duplication.
    /// Replace polling with a Realtime subscription when that transport is configured.
    /// </summary>
    public sealed class MetroLifeChatPanel : MonoBehaviour
    {
        [SerializeField] private TMP_Text chatLog;
        [SerializeField] private TMP_InputField messageInput;
        [SerializeField] private Button sendButton;
        [SerializeField] private TMP_Text statusLabel;
        [SerializeField] private string channelId = "global";
        [SerializeField, Range(2f, 15f)] private float refreshIntervalSeconds = 5f;
        [SerializeField, Range(20, 100)] private int maxVisibleMessages = 60;

        private readonly HashSet<string> knownMessageIds = new HashSet<string>();
        private readonly Queue<string> visibleLines = new Queue<string>();
        private MetroLifeAuthBootstrap bootstrap;
        private bool loading;
        private bool sending;

        private void Awake()
        {
            if (sendButton != null)
                sendButton.onClick.AddListener(SendPressed);
            SetStatus("در انتظار اتصال...");
        }

        private void Start()
        {
            bootstrap = FindObjectOfType<MetroLifeAuthBootstrap>();
            if (bootstrap == null)
            {
                SetStatus("سرویس بازی پیدا نشد.");
                SetSendEnabled(false);
                return;
            }

            StartCoroutine(PollLoop());
        }

        private void OnDestroy()
        {
            if (sendButton != null)
                sendButton.onClick.RemoveListener(SendPressed);
        }

        private IEnumerator PollLoop()
        {
            var wait = new WaitForSecondsRealtime(
                Mathf.Clamp(refreshIntervalSeconds, 2f, 15f));

            while (true)
            {
                RefreshMessages();
                yield return wait;
            }
        }

        private async void RefreshMessages()
        {
            if (loading || bootstrap == null || bootstrap.Chat == null ||
                bootstrap.AuthClient == null || !bootstrap.AuthClient.IsSignedIn)
                return;

            loading = true;
            try
            {
                var messages = await bootstrap.Chat.GetRecentMessagesAsync(
                    channelId, maxVisibleMessages);

                for (var i = 0; i < messages.Length; i++)
                {
                    var message = messages[i];
                    if (message == null || string.IsNullOrWhiteSpace(message.id))
                        continue;
                    if (knownMessageIds.Add(message.id))
                        AddLine(FormatMessage(message));
                }

                SetStatus("چت آنلاین · " + knownMessageIds.Count + " پیام دریافت‌شده");
            }
            catch (Exception ex)
            {
                SetStatus("اتصال چت برقرار نشد: " + ex.Message);
            }
            finally
            {
                loading = false;
            }
        }

        public async void SendPressed()
        {
            if (sending || bootstrap == null || bootstrap.Chat == null ||
                messageInput == null)
                return;

            var body = messageInput.text;
            if (string.IsNullOrWhiteSpace(body))
                return;

            sending = true;
            SetSendEnabled(false);
            try
            {
                await bootstrap.Chat.SendMessageAsync(body, channelId);
                messageInput.text = string.Empty;
                SetStatus("پیام ارسال شد.");
                RefreshMessages();
            }
            catch (Exception ex)
            {
                SetStatus(ex.Message);
            }
            finally
            {
                sending = false;
                SetSendEnabled(true);
            }
        }

        private void AddLine(string line)
        {
            visibleLines.Enqueue(line);
            while (visibleLines.Count > maxVisibleMessages)
                visibleLines.Dequeue();

            if (chatLog == null) return;
            var builder = new StringBuilder();
            foreach (var item in visibleLines)
                builder.AppendLine(item);
            chatLog.text = builder.ToString();
        }

        private static string FormatMessage(MetroLifeChatMessage message)
        {
            var time = "--:--";
            if (DateTimeOffset.TryParse(message.created_at, out var parsed))
                time = parsed.ToLocalTime().ToString("HH:mm");

            var player = "player";
            if (!string.IsNullOrWhiteSpace(message.sender_id))
                player += "-" + message.sender_id.Substring(
                    0, Math.Min(6, message.sender_id.Length));

            return "[" + time + "] " + player + ": " + message.body;
        }

        private void SetStatus(string value)
        {
            if (statusLabel != null)
                statusLabel.text = value ?? string.Empty;
        }

        private void SetSendEnabled(bool enabled)
        {
            if (sendButton != null)
                sendButton.interactable = enabled;
        }
    }
}
