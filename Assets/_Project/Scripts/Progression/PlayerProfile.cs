using System;
using UnityEngine;

namespace SpaceShooter3D.Progression
{
    [Serializable]
    public struct ShipTierInfo
    {
        public int tier;
        public string shipName;
        public string rarityLabel;
        public bool isUnlocked;
        public float hull;
        public float shield;
        public float damage;
        public float fireRate;
        public string perkTitle;
        public string perkDescription;
        public int upgradeCost;
        public int gemUnlockCost;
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
        public string subtitle;
        public bool isBossStage;
        public bool isImplemented;
        public int rewardCoins;
        public int rewardGems;
    }

    [Serializable]
    public struct HighTierGearInfo
    {
        public int index;
        public string gearName;
        public string description;
        public int unlockGemCost;
        public int maxLevel;
    }

    /// <summary>
    /// Persistent player profile (Gold Coins, Purple Gems, Player Level/XP, Ship Tiers 1..5,
    /// Tier 1 Coin upgrades, High-Tier Gem gear, and Campaign 1..5) stored in PlayerPrefs.
    /// </summary>
    public static class PlayerProfile
    {
        private const string CoinsKey = "SS3D_Coins";
        private const string GemsKey = "SS3D_PurpleGems";
        private const string PlayerLevelKey = "SS3D_PlayerLevel";
        private const string PlayerXpKey = "SS3D_PlayerXp";
        private const string TierKey = "SS3D_ShipTier";
        private const string HullLvKey = "SS3D_T1_HullLv";
        private const string FireRateLvKey = "SS3D_T1_FireRateLv";
        private const string DamageLvKey = "SS3D_T1_DamageLv";
        private const string HighestStageKey = "SS3D_HighestStage";
        private const string SelectedStageKey = "SS3D_SelectedStage";

        public const int GemsPerLevelUp = 20;

        public static readonly CampaignStageInfo[] CampaignStages =
        {
            new CampaignStageInfo { stageIndex = 1, code = "AST-01", stageName = "Quỹ Đạo Trái Đất", subtitle = "3 Boss đặc biệt · Đội hình Trinh sát", isBossStage = false, isImplemented = true, rewardCoins = 150, rewardGems = 10 },
            new CampaignStageInfo { stageIndex = 2, code = "AST-02", stageName = "Tinh Vân Ngọc Lục", subtitle = "Không gian Xanh · 3 Boss Chiến hạm", isBossStage = false, isImplemented = true, rewardCoins = 200, rewardGems = 15 },
            new CampaignStageInfo { stageIndex = 3, code = "AST-03", stageName = "Vực Thẳm Tím", subtitle = "Không gian Tím · Đội hình Tấn công", isBossStage = false, isImplemented = true, rewardCoins = 260, rewardGems = 25 },
            new CampaignStageInfo { stageIndex = 4, code = "AST-04", stageName = "Vành Đai Tinh Tú", subtitle = "Không gian Hồng · Hạm đội Hạng nặng", isBossStage = false, isImplemented = true, rewardCoins = 340, rewardGems = 30 },
            new CampaignStageInfo { stageIndex = 5, code = "AST-05", stageName = "Pháo Đài Thép", subtitle = "Không gian Xanh · Hạm đội Tinh nhuệ", isBossStage = false, isImplemented = true, rewardCoins = 420, rewardGems = 40 },
            new CampaignStageInfo { stageIndex = 6, code = "AST-06 BASTION", stageName = "Bastion Core", subtitle = "Trùm Cuối · 3 Siêu Chiến Hạm", isBossStage = true, isImplemented = true, rewardCoins = 600, rewardGems = 60 }
        };

        public static readonly HighTierGearInfo[] HighTierGears =
        {
            new HighTierGearInfo
            {
                index = 0,
                gearName = "LÕI PLASMA HYPERION",
                description = "Trang bị cấp cao · +12% Sát thương mỗi cấp (Chỉ nâng bằng Gem tím)",
                unlockGemCost = 40,
                maxLevel = 5
            },
            new HighTierGearInfo
            {
                index = 1,
                gearName = "KHIÊN LƯỢNG TỬ AEGIS",
                description = "Trang bị cấp cao · +25 Giáp tối đa mỗi cấp (Chỉ nâng bằng Gem tím)",
                unlockGemCost = 50,
                maxLevel = 5
            },
            new HighTierGearInfo
            {
                index = 2,
                gearName = "PHÁO TỰ ĐỘNG NOVA",
                description = "Trang bị cấp cao · +8% Tốc độ bắn mỗi cấp (Chỉ nâng bằng Gem tím)",
                unlockGemCost = 65,
                maxLevel = 5
            }
        };

        public static readonly HighTierGearInfo[] ResearchTechs =
        {
            new HighTierGearInfo
            {
                index = 0,
                gearName = "NAM CHÂM THU HÚT",
                description = "Nghiên cứu · +25% tầm hút XP & Xu trong trận mỗi cấp (Dùng Xu)",
                unlockGemCost = 1500,
                maxLevel = 5
            },
            new HighTierGearInfo
            {
                index = 1,
                gearName = "TỤ ĐIỆN EMP",
                description = "Nghiên cứu · -6% thời gian hồi chiêu EMP mỗi cấp (Dùng Xu)",
                unlockGemCost = 2000,
                maxLevel = 5
            },
            new HighTierGearInfo
            {
                index = 2,
                gearName = "KHO BẠC CHIẾN LỢI PHẨM",
                description = "Nghiên cứu · +15% Xu thưởng nhận được mỗi cấp (Dùng Xu)",
                unlockGemCost = 2500,
                maxLevel = 5
            }
        };

        public const int MaxSupportItemStack = 9;
        public static readonly HighTierGearInfo[] SupportItems =
        {
            new HighTierGearInfo
            {
                index = 0,
                gearName = "BỘ SỬA CHỮA NANO",
                description = "Vật phẩm · Hồi ngay 50% Máu & 50% Khiên trong trận",
                unlockGemCost = 1200,
                maxLevel = MaxSupportItemStack
            },
            new HighTierGearInfo
            {
                index = 1,
                gearName = "KHIÊN BẤT TỬ AEGIS",
                description = "Vật phẩm · Miễn nhiễm mọi sát thương trong 5 giây",
                unlockGemCost = 1800,
                maxLevel = MaxSupportItemStack
            },
            new HighTierGearInfo
            {
                index = 2,
                gearName = "QUÁ TẢI HỎA LỰC",
                description = "Vật phẩm · +60% Sát thương & +40% Tốc độ bắn trong 8 giây",
                unlockGemCost = 2400,
                maxLevel = MaxSupportItemStack
            }
        };

        public const int MaxStatLevel = 5;
        private static readonly int[] UpgradeCosts = { 1200, 2600, 4800, 7800, 12000 };

        public static readonly ShipTierInfo[] Tiers =
        {
            new ShipTierInfo
            {
                tier = 1,
                shipName = "STAR SPARROW MK-I",
                rarityLabel = "COMMON",
                isUnlocked = true,
                hull = 125f,
                shield = 40f,
                damage = 18f,
                fireRate = 5.5f,
                perkTitle = "Twin Plasma + EMP Pulse",
                perkDescription = "Động cơ Plasma Cyan · Súng đôi tự động · Kỹ năng EMP",
                upgradeCost = 0,
                gemUnlockCost = 0
            },
            new ShipTierInfo
            {
                tier = 2,
                shipName = "STAR SPARROW MK-II",
                rarityLabel = "UNCOMMON",
                isUnlocked = false,
                hull = 175f,
                shield = 65f,
                damage = 24f,
                fireRate = 6.2f,
                perkTitle = "Tri-Barrel Spread",
                perkDescription = "Cấu trúc tăng cường · Sát thương và tốc độ bắn cao hơn",
                upgradeCost = 300,
                gemUnlockCost = 80
            },
            new ShipTierInfo
            {
                tier = 3,
                shipName = "VANGUARD MK-III",
                rarityLabel = "RARE",
                isUnlocked = false,
                hull = 240f,
                shield = 95f,
                damage = 32f,
                fireRate = 7.0f,
                perkTitle = "Wingman Attack Drone",
                perkDescription = "Giáp dày · Hỏa lực tầm xa ổn định",
                upgradeCost = 700,
                gemUnlockCost = 160
            },
            new ShipTierInfo
            {
                tier = 4,
                shipName = "PHANTOM MK-IV",
                rarityLabel = "EPIC",
                isUnlocked = false,
                hull = 320f,
                shield = 130f,
                damage = 42f,
                fireRate = 8.0f,
                perkTitle = "Overdrive Shield Nova",
                perkDescription = "Tàng hình xung kích · Chí mạng & né tránh cao",
                upgradeCost = 1400,
                gemUnlockCost = 280
            },
            new ShipTierInfo
            {
                tier = 5,
                shipName = "APEX CELESTIAL MK-V",
                rarityLabel = "LEGENDARY",
                isUnlocked = false,
                hull = 450f,
                shield = 180f,
                damage = 58f,
                fireRate = 9.5f,
                perkTitle = "Hyperion Omega Beam",
                perkDescription = "Cấp tối thượng · Siêu pháo Laser & Khiên cực đại",
                upgradeCost = 2500,
                gemUnlockCost = 450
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

        public static int Gems
        {
            get => PlayerPrefs.GetInt(GemsKey, 0);
            private set
            {
                PlayerPrefs.SetInt(GemsKey, Mathf.Max(0, value));
                PlayerPrefs.Save();
            }
        }

        public static int PlayerLevel
        {
            get => Mathf.Max(1, PlayerPrefs.GetInt(PlayerLevelKey, 1));
            private set
            {
                PlayerPrefs.SetInt(PlayerLevelKey, Mathf.Max(1, value));
                PlayerPrefs.Save();
            }
        }

        public static int PlayerXp
        {
            get => Mathf.Max(0, PlayerPrefs.GetInt(PlayerXpKey, 0));
            private set
            {
                PlayerPrefs.SetInt(PlayerXpKey, Mathf.Max(0, value));
                PlayerPrefs.Save();
            }
        }

        public static int GetXpForNextPlayerLevel(int level) => 100 + (Mathf.Max(1, level) - 1) * 60;

        public static (int levelsGained, int gemsEarned) AddPlayerXp(int amount)
        {
            if (amount <= 0) return (0, 0);
            int lv = PlayerLevel;
            int xp = PlayerXp + amount;
            int gained = 0;

            while (xp >= GetXpForNextPlayerLevel(lv))
            {
                xp -= GetXpForNextPlayerLevel(lv);
                lv++;
                gained++;
            }

            PlayerLevel = lv;
            PlayerXp = xp;
            int gems = gained * GemsPerLevelUp;
            if (gems > 0)
                AddGems(gems);

            return (gained, gems);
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
            ShipTierInfo info = Tiers[idx];
            info.isUnlocked = IsShipTierUnlocked(info.tier);
            return info;
        }

        public static bool IsShipTierUnlocked(int tier)
        {
            int t = Mathf.Clamp(tier, 1, Tiers.Length);
            if (t == 1) return true;
            return PlayerPrefs.GetInt($"SS3D_ShipUnlocked_{t}", 0) == 1;
        }

        public static int GetUnlockedShipCount()
        {
            int c = 0;
            for (int i = 1; i <= Tiers.Length; i++)
                if (IsShipTierUnlocked(i)) c++;
            return c;
        }

        public static bool TryUnlockShipTier(int tier)
        {
            int t = Mathf.Clamp(tier, 1, Tiers.Length);
            if (IsShipTierUnlocked(t)) return false;
            int cost = Tiers[t - 1].gemUnlockCost;
            if (!TrySpendGems(cost)) return false;
            PlayerPrefs.SetInt($"SS3D_ShipUnlocked_{t}", 1);
            SelectedTier = t;
            PlayerPrefs.Save();
            return true;
        }

        public static void AddCoins(int amount)
        {
            if (amount <= 0) return;
            Coins += amount;
        }

        public static void AddGems(int amount)
        {
            if (amount <= 0) return;
            Gems += amount;
        }

        public static bool TrySpendGems(int amount)
        {
            if (amount <= 0 || Gems < amount) return false;
            Gems -= amount;
            return true;
        }

        public static int GetHighTierGearLevel(int index)
        {
            if (index < 0 || index >= HighTierGears.Length) return 0;
            return Mathf.Clamp(PlayerPrefs.GetInt($"SS3D_HighGear_{index}", 0), 0, HighTierGears[index].maxLevel);
        }

        public static int GetHighTierGearCost(int index)
        {
            if (index < 0 || index >= HighTierGears.Length) return 0;
            int lv = GetHighTierGearLevel(index);
            if (lv >= HighTierGears[index].maxLevel) return 0;
            return HighTierGears[index].unlockGemCost + lv * 20;
        }

        public static bool TryUpgradeHighTierGear(int index)
        {
            if (index < 0 || index >= HighTierGears.Length) return false;
            int lv = GetHighTierGearLevel(index);
            if (lv >= HighTierGears[index].maxLevel) return false;
            int cost = GetHighTierGearCost(index);
            if (!TrySpendGems(cost)) return false;

            PlayerPrefs.SetInt($"SS3D_HighGear_{index}", lv + 1);
            PlayerPrefs.Save();
            return true;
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

        public static float GetEffectiveHull() => Tiers[SelectedTier - 1].hull + GetStatLevel(ShipStatType.Hull) * 25f;
        public static float GetEffectiveShield() => Tiers[SelectedTier - 1].shield + GetHighTierGearLevel(1) * 25f;
        public static float GetEffectiveDamage() => (Tiers[SelectedTier - 1].damage + GetStatLevel(ShipStatType.Damage) * 4f) * (1f + GetHighTierGearLevel(0) * 0.12f);
        public static float GetEffectiveFireRateMultiplier() => (Tiers[SelectedTier - 1].fireRate / Tiers[0].fireRate) * (1f + GetStatLevel(ShipStatType.FireRate) * 0.10f) * (1f + GetHighTierGearLevel(2) * 0.08f);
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

        public static int GetResearchLevel(int index)
        {
            int idx = Mathf.Clamp(index, 0, ResearchTechs.Length - 1);
            return Mathf.Clamp(PlayerPrefs.GetInt($"SS3D_Research_{idx}", 0), 0, ResearchTechs[idx].maxLevel);
        }

        public static int GetResearchCost(int index)
        {
            int idx = Mathf.Clamp(index, 0, ResearchTechs.Length - 1);
            int lv = GetResearchLevel(idx);
            return ResearchTechs[idx].unlockGemCost * (lv + 1);
        }

        public static bool TryUpgradeResearch(int index)
        {
            int idx = Mathf.Clamp(index, 0, ResearchTechs.Length - 1);
            int lv = GetResearchLevel(idx);
            if (lv >= ResearchTechs[idx].maxLevel) return false;
            int cost = GetResearchCost(idx);
            if (Coins < cost) return false;
            Coins -= cost;
            PlayerPrefs.SetInt($"SS3D_Research_{idx}", lv + 1);
            PlayerPrefs.Save();
            return true;
        }

        public static float GetMagnetRangeMultiplier() => 1f + GetResearchLevel(0) * 0.25f;
        public static float GetEmpCooldownMultiplier() => Mathf.Max(0.65f, 1f - GetResearchLevel(1) * 0.06f);
        public static float GetCoinRewardMultiplier() => 1f + GetResearchLevel(2) * 0.15f;

        public static int GetSupportItemCount(int index)
        {
            int idx = Mathf.Clamp(index, 0, SupportItems.Length - 1);
            return Mathf.Clamp(PlayerPrefs.GetInt($"SS3D_SupportItem_{idx}", 0), 0, MaxSupportItemStack);
        }

        public static bool TryBuySupportItem(int index)
        {
            int idx = Mathf.Clamp(index, 0, SupportItems.Length - 1);
            int cur = GetSupportItemCount(idx);
            if (cur >= MaxSupportItemStack) return false;
            int cost = SupportItems[idx].unlockGemCost;
            if (Coins < cost) return false;
            Coins -= cost;
            PlayerPrefs.SetInt($"SS3D_SupportItem_{idx}", cur + 1);
            PlayerPrefs.Save();
            return true;
        }

        public static bool TryConsumeSupportItem(int index)
        {
            int idx = Mathf.Clamp(index, 0, SupportItems.Length - 1);
            int cur = GetSupportItemCount(idx);
            if (cur <= 0) return false;
            PlayerPrefs.SetInt($"SS3D_SupportItem_{idx}", cur - 1);
            PlayerPrefs.Save();
            return true;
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
        public static int GetStageStars(int stageIndex) => Mathf.Clamp(PlayerPrefs.GetInt($"SS3D_StageStars_{stageIndex}", 0), 0, 3);
        public static int GetStageBestScore(int stageIndex) => PlayerPrefs.GetInt($"SS3D_StageBest_{stageIndex}", 0);

        public static int GetCompletedStageCount()
        {
            int count = 0;
            for (int i = 1; i <= CampaignStages.Length; i++)
                if (IsStageCompleted(i)) count++;
            return count;
        }

        public static void MarkStageCompleted(int stageIndex, int score, int stars = 1)
        {
            PlayerPrefs.SetInt($"SS3D_StageDone_{stageIndex}", 1);
            int prevStars = GetStageStars(stageIndex);
            int clampedStars = Mathf.Clamp(stars, 0, 3);
            if (clampedStars > prevStars)
                PlayerPrefs.SetInt($"SS3D_StageStars_{stageIndex}", clampedStars);
            int prevBest = GetStageBestScore(stageIndex);
            if (score > prevBest)
                PlayerPrefs.SetInt($"SS3D_StageBest_{stageIndex}", score);
            if (stageIndex >= HighestUnlockedStage && stageIndex < CampaignStages.Length)
                HighestUnlockedStage = stageIndex + 1;
            PlayerPrefs.Save();
        }
    }
}
