using System;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace MetroLife.Auth
{
    [Serializable] public sealed class MetroLifeJobDefinition
    {
        public string id;
        public string display_name;
        public string description;
        public bool is_active;
    }

    [Serializable] public sealed class MetroLifeVehicleDefinition
    {
        public string id;
        public string display_name;
        public string vehicle_type;
        public long price_coin;
        public string asset_key;
        public bool is_active;
    }

    [Serializable] public sealed class MetroLifeOwnedVehicle
    {
        public string id;
        public string owner_id;
        public string catalog_id;
        public string nickname;
        public string paint_code;
        public int condition;
        public int fuel;
        public bool is_parked;
        public string purchased_at;
    }

    [Serializable] public sealed class MetroLifePhoneMessage
    {
        public string id;
        public string sender_id;
        public string recipient_id;
        public string body;
        public string created_at;
        public string read_at;
    }

    [Serializable] internal sealed class JobRows { public MetroLifeJobDefinition[] items; }
    [Serializable] internal sealed class VehicleRows { public MetroLifeVehicleDefinition[] items; }
    [Serializable] internal sealed class OwnedVehicleRows { public MetroLifeOwnedVehicle[] items; }
    [Serializable] internal sealed class MessageRows { public MetroLifePhoneMessage[] items; }

    /// <summary>
    /// Authenticated, read-only access to the live city catalog and player-owned data.
    /// Mutations are deliberately excluded until a trusted authoritative game API exists.
    /// </summary>
    public sealed class MetroLifeCityDataService
    {
        private readonly MetroLifeAuthConfig config;
        private readonly MetroLifeAuthClient auth;

        public MetroLifeCityDataService(MetroLifeAuthConfig config, MetroLifeAuthClient auth)
        {
            this.config = config ?? throw new ArgumentNullException(nameof(config));
            this.auth = auth ?? throw new ArgumentNullException(nameof(auth));
        }

        public Task<MetroLifeJobDefinition[]> GetActiveJobsAsync()
        {
            return GetRowsAsync<MetroLifeJobDefinition, JobRows>(
                "/rest/v1/job_definitions?select=id,display_name,description,is_active&is_active=eq.true&order=display_name.asc",
                x => x.items);
        }

        public Task<MetroLifeVehicleDefinition[]> GetVehicleCatalogAsync()
        {
            return GetRowsAsync<MetroLifeVehicleDefinition, VehicleRows>(
                "/rest/v1/vehicle_catalog?select=id,display_name,vehicle_type,price_coin,asset_key,is_active&is_active=eq.true&order=price_coin.asc",
                x => x.items);
        }

        public Task<MetroLifeOwnedVehicle[]> GetMyVehiclesAsync()
        {
            var userId = RequireUserId();
            return GetRowsAsync<MetroLifeOwnedVehicle, OwnedVehicleRows>(
                "/rest/v1/player_vehicles?select=id,owner_id,catalog_id,nickname,paint_code,condition,fuel,is_parked,purchased_at&owner_id=eq."
                + Uri.EscapeDataString(userId) + "&order=purchased_at.desc",
                x => x.items);
        }

        public Task<MetroLifePhoneMessage[]> GetMyInboxAsync(int limit = 40)
        {
            var userId = RequireUserId();
            limit = Mathf.Clamp(limit, 1, 100);
            return GetRowsAsync<MetroLifePhoneMessage, MessageRows>(
                "/rest/v1/phone_messages?select=id,sender_id,recipient_id,body,created_at,read_at&recipient_id=eq."
                + Uri.EscapeDataString(userId) + "&order=created_at.desc&limit=" + limit,
                x => x.items);
        }

        private async Task<TItem[]> GetRowsAsync<TItem, TEnvelope>(
            string path, Func<TEnvelope, TItem[]> select)
        {
            EnsureConfigured();
            var session = auth.CurrentSession;
            if (session == null || !session.IsValid)
                throw new InvalidOperationException("برای دریافت اطلاعات شهر ابتدا وارد حساب شو.");

            using (var request = UnityWebRequest.Get(config.ProjectUrl + path))
            {
                request.timeout = config.RequestTimeoutSeconds;
                request.SetRequestHeader("apikey", config.PublishableKey);
                request.SetRequestHeader("Authorization", "Bearer " + session.access_token);
                request.SetRequestHeader("Accept", "application/json");
                request.SetRequestHeader("Accept-Profile", "public");
                var operation = request.SendWebRequest();
                while (!operation.isDone) await Task.Yield();

                var body = request.downloadHandler == null ? "[]" : request.downloadHandler.text;
                if (request.result != UnityWebRequest.Result.Success)
                    throw new InvalidOperationException("خطای دریافت اطلاعات آنلاین شهر: " + (string.IsNullOrWhiteSpace(body) ? request.error : body));

                try
                {
                    var envelope = JsonUtility.FromJson<TEnvelope>("{\"items\":" + body + "}");
                    return select(envelope) ?? Array.Empty<TItem>();
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException("ساختار پاسخ سرور با نسخه بازی سازگار نیست.", ex);
                }
            }
        }

        private string RequireUserId()
        {
            var session = auth.CurrentSession;
            if (session == null || !session.IsValid)
                throw new InvalidOperationException("ابتدا وارد حساب کاربری شو.");
            return session.user.id;
        }

        private void EnsureConfigured()
        {
            if (!config.IsConfigured)
                throw new InvalidOperationException("تنظیمات Supabase برای METRO LIFE هنوز تکمیل نشده است.");
        }
    }
}