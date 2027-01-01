using System;
using UnityEngine;

namespace MetroLife.Core
{
    /// <summary>
    /// Client-side representation of a player's public profile.
    /// The backend remains authoritative for identity and permissions.
    /// </summary>
    [Serializable]
    public sealed class PlayerProfileData
    {
        [SerializeField] private string userId;
        [SerializeField] private string displayName;
        [SerializeField] private string avatarKey;

        public string UserId => userId;
        public string DisplayName => displayName;
        public string AvatarKey => avatarKey;

        public PlayerProfileData(string userId, string displayName, string avatarKey = null)
        {
            this.userId = userId ?? string.Empty;
            this.displayName = displayName ?? string.Empty;
            this.avatarKey = avatarKey ?? string.Empty;
        }

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(userId)
                && !string.IsNullOrWhiteSpace(displayName)
                && displayName.Length >= 3
                && displayName.Length <= 20;
        }
    }
}
