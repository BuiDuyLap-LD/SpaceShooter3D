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

    public enum ShipStatType
    {
        Hull,
        FireRate,
        Damage
    }

    [Serializable]
    public struct CampaignStageInfo
    {
        public int stageIndex;
        public string code;
        public string stageName;
        public bool isBossStage;
        public bool isImplemented;
        public int rewardCoins;
    }

    /// <summary>
    /// Persistent player profile (Coin wallet, unlocked ship tier 1..5, Tier 1 stat upgrades, Campaign 1..5) stored in PlayerPrefs.
    /// </summary>
    public static class PlayerProfile
    {
        private const string CoinsKey = "SS3D_Coins";
        private const string TierKey = "SS3D_ShipTier";
        private const string HullLvKey = "SS3D_T1_HullLv";
        private const string FireRateLvKey = "SS3D_T1_FireRateLv";
        private const string DamageLvKey = "SS3D_T1_DamageLv";
        private const string HighestStageKey = "SS3D_HighestStage";
        private const string SelectedStageKey = "SS3D_SelectedStage";

        public static readonly CampaignStageInfo[] CampaignStages =
        {
            new CampaignStageInfo { stageIndex = 1, code = "1-1", stageName = "Earth Orbit", isBossStage = false, isImplemented = true, rewardCoins = 150 },
            new CampaignStageInfo { stageIndex = 2, code = "1-2", stageName = "Lunar Belt", isBossStage = false, isImplemented = false, rewardCoins = 200 },
            new CampaignStageInfo { stageIndex = 3, code = "1-3", stageName = "Mars Outpost", isBossStage = false, isImplemented = false, rewardCoins = 260 },
            new CampaignStageInfo { stageIndex = 4, code = "1-4", stageName = "Asteroid Storm", isBossStage = false, isImplemented = false, rewardCoins = 340 },
            new CampaignStageInfo { stageIndex = 5, code = "1-5", stageName = "Invasion Core", isBossStage = true, isImplemented = false, rewardCoins = 500 }
        };

        public const int MaxStatLevel = 5;
        private static readonly int[] UpgradeCosts = { 50, 100, 175, 275, 400 };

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

        public static int GetStatLevel(ShipStatType stat)
        {
            string key = GetStatKey(stat);
            return Mathf.Clamp(PlayerPrefs.GetInt(key, 0), 0, MaxStatLevel);
        }

        public static int GetNextUpgradeCost(ShipStatType stat)
        {
            int lv = GetStatLevel(stat);
            if (lv >= MaxStatLevel) return 0;
            return UpgradeCosts[lv];
        }

        public static bool CanAffordUpgrade(ShipStatType stat)
        {
            int lv = GetStatLevel(stat);
            return lv < MaxStatLevel && Coins >= UpgradeCosts[lv];
        }

        public static bool TryUpgradeStat(ShipStatType stat)
        {
            int lv = GetStatLevel(stat);
            if (lv >= MaxStatLevel) return false;
            int cost = UpgradeCosts[lv];
            if (Coins < cost) return false;

            Coins -= cost;
            PlayerPrefs.SetInt(GetStatKey(stat), lv + 1);
            PlayerPrefs.Save();
            return true;
        }

        public static float GetEffectiveHull() => Tiers[0].hull + GetStatLevel(ShipStatType.Hull) * 25f;
        public static float GetEffectiveDamage() => Tiers[0].damage + GetStatLevel(ShipStatType.Damage) * 4f;
        public static float GetEffectiveFireRateMultiplier() => 1f + GetStatLevel(ShipStatType.FireRate) * 0.10f;
        public static float GetEffectiveFireRateDisplay() => Tiers[0].fireRate * GetEffectiveFireRateMultiplier();

        private static string GetStatKey(ShipStatType stat) => stat switch
        {
            ShipStatType.Hull => HullLvKey,
            ShipStatType.FireRate => FireRateLvKey,
            ShipStatType.Damage => DamageLvKey,
            _ => HullLvKey
        };

        public static int HighestUnlockedStage
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(HighestStageKey, 1), 1, CampaignStages.Length);
            private set
            {
                PlayerPrefs.SetInt(HighestStageKey, Mathf.Clamp(value, 1, CampaignStages.Length));
                PlayerPrefs.Save();
            }
        }

        public static int SelectedStage
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(SelectedStageKey, 1), 1, CampaignStages.Length);
            set
            {
                PlayerPrefs.SetInt(SelectedStageKey, Mathf.Clamp(value, 1, CampaignStages.Length));
                PlayerPrefs.Save();
            }
        }

        public static bool IsStageUnlocked(int stageIndex) => stageIndex <= HighestUnlockedStage;
        public static bool IsStageCompleted(int stageIndex) => PlayerPrefs.GetInt($"SS3D_StageDone_{stageIndex}", 0) == 1;
        public static int GetStageBestScore(int stageIndex) => PlayerPrefs.GetInt($"SS3D_StageBest_{stageIndex}", 0);

        public static int GetCompletedStageCount()
        {
            int count = 0;
            for (int i = 1; i <= CampaignStages.Length; i++)
                if (IsStageCompleted(i)) count++;
            return count;
        }

        public static void MarkStageCompleted(int stageIndex, int score)
        {
            PlayerPrefs.SetInt($"SS3D_StageDone_{stageIndex}", 1);
            int prevBest = GetStageBestScore(stageIndex);
            if (score > prevBest)
                PlayerPrefs.SetInt($"SS3D_StageBest_{stageIndex}", score);
            if (stageIndex >= HighestUnlockedStage && stageIndex < CampaignStages.Length)
                HighestUnlockedStage = stageIndex + 1;
            PlayerPrefs.Save();
        }
    }
}
