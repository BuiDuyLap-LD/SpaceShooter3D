using System;
using UnityEngine;

namespace SpaceShooter3D.Progression
{
    [Serializable]
    public struct ShipTierInfo
    {
        public int tier;
        public string shipName;
        public bool isUnlocked;
        public float hull;
        public float shield;
        public float damage;
        public float fireRate;
        public string perkTitle;
        public string perkDescription;
        public int upgradeCost;
    }

    /// <summary>
    /// Persistent player profile (Coin wallet, unlocked ship tier 1..5) stored in PlayerPrefs.
    /// </summary>
    public static class PlayerProfile
    {
        private const string CoinsKey = "SS3D_Coins";
        private const string TierKey = "SS3D_ShipTier";

        public static readonly ShipTierInfo[] Tiers =
        {
            new ShipTierInfo
            {
                tier = 1,
                shipName = "STAR SPARROW MK-I",
                isUnlocked = true,
                hull = 125f,
                shield = 40f,
                damage = 18f,
                fireRate = 5.5f,
                perkTitle = "Twin Plasma + EMP Pulse",
                perkDescription = "Động cơ Plasma Cyan · Súng đôi tự động · Kỹ năng EMP xóa đạn",
                upgradeCost = 0
            },
            new ShipTierInfo
            {
                tier = 2,
                shipName = "STAR SPARROW MK-II",
                isUnlocked = false,
                hull = 175f,
                shield = 65f,
                damage = 24f,
                fireRate = 6.2f,
                perkTitle = "Tri-Barrel Spread",
                perkDescription = "Đang cập nhật (Sẽ mở thêm nòng bắn chéo & hiệu ứng cánh)",
                upgradeCost = 300
            },
            new ShipTierInfo
            {
                tier = 3,
                shipName = "VANGUARD MK-III",
                isUnlocked = false,
                hull = 240f,
                shield = 95f,
                damage = 32f,
                fireRate = 7.0f,
                perkTitle = "Wingman Attack Drone",
                perkDescription = "Đang cập nhật (Triển khai Drone tự động nhắm bắn mục tiêu)",
                upgradeCost = 700
            },
            new ShipTierInfo
            {
                tier = 4,
                shipName = "PHANTOM MK-IV",
                isUnlocked = false,
                hull = 320f,
                shield = 130f,
                damage = 42f,
                fireRate = 8.0f,
                perkTitle = "Overdrive Shield Nova",
                perkDescription = "Đang cập nhật (Hiệu ứng khiên năng lượng & đạn xuyên phá)",
                upgradeCost = 1400
            },
            new ShipTierInfo
            {
                tier = 5,
                shipName = "APEX CELESTIAL MK-V",
                isUnlocked = false,
                hull = 450f,
                shield = 180f,
                damage = 58f,
                fireRate = 9.5f,
                perkTitle = "Hyperion Omega Beam",
                perkDescription = "Đang cập nhật (Cấp tối thượng · Siêu pháo Laser & 2 Drone)",
                upgradeCost = 2500
            }
        };

        public static int Coins
        {
            get => PlayerPrefs.GetInt(CoinsKey, 0);
            private set
            {
                PlayerPrefs.SetInt(CoinsKey, Mathf.Max(0, value));
                PlayerPrefs.Save();
            }
        }

        public static int SelectedTier
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(TierKey, 1), 1, 5);
            set
            {
                PlayerPrefs.SetInt(TierKey, Mathf.Clamp(value, 1, 5));
                PlayerPrefs.Save();
            }
        }

        public static ShipTierInfo GetTierInfo(int tier)
        {
            int idx = Mathf.Clamp(tier - 1, 0, Tiers.Length - 1);
            return Tiers[idx];
        }

        public static void AddCoins(int amount)
        {
            if (amount <= 0) return;
            Coins += amount;
        }
    }
}
