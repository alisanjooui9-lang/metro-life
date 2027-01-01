using System;
using UnityEngine;

namespace MetroLife.Core
{
    /// <summary>
    /// Read-only display snapshot. Never use client values to grant or spend currency.
    /// All wallet mutations must be validated by trusted backend code.
    /// </summary>
    [Serializable]
    public sealed class WalletSnapshot
    {
        [SerializeField] private long coin;
        [SerializeField] private long gem;

        public long Coin => coin;
        public long Gem => gem;

        public WalletSnapshot(long coin, long gem)
        {
            this.coin = Math.Max(0L, coin);
            this.gem = Math.Max(0L, gem);
        }
    }
}
