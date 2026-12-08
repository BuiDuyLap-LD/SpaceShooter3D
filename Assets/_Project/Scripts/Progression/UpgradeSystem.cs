using System;
using System.Collections.Generic;
using SpaceShooter3D.Core;
using SpaceShooter3D.Player;
using UnityEngine;

namespace SpaceShooter3D.Progression
{
    [Serializable]
    public struct UpgradeOption
    {
        public string id;
        public string title;
        public string rarity;
        public string description;
        public int maxStacks;
        public int currentStacks;
    }

    /// <summary>
    /// Rolls 1-of-3 balanced, session-only roguelite upgrades with strict stack caps
    /// so stats never inflate out of control and reset cleanly after the match.
    /// </summary>
    public class UpgradeSystem : MonoBehaviour
    {
        private static readonly UpgradeOption[] Pool =
        {
            new UpgradeOption { id = "cannon_dmg", title = "Basic Cannon", rarity = "COMMON", description = "+15% sát thương đạn chính", maxStacks = 2 },
            new UpgradeOption { id = "fire_rate", title = "Rapid Fire", rarity = "COMMON", description = "+12% tốc độ bắn", maxStacks = 2 },
            new UpgradeOption { id = "attack_drone", title = "Attack Drone", rarity = "RARE", description = "Triển khai 1 Drone tự động bắn", maxStacks = 2 },
            new UpgradeOption { id = "spread_shot", title = "Twin Spread", rarity = "RARE", description = "Thêm 2 tia đạn chéo 11°", maxStacks = 1 },
            new UpgradeOption { id = "hull_repair", title = "Nano Repair", rarity = "COMMON", description = "Hồi +35 Máu & +25 Khiên", maxStacks = 2 },
            new UpgradeOption { id = "emp_haste", title = "EMP Capacitor", rarity = "RARE", description = "-15% thời gian hồi chiêu EMP", maxStacks = 1 }
        };

        private readonly Dictionary<string, int> _stacks = new Dictionary<string, int>();
        public List<UpgradeOption> CurrentChoices { get; } = new List<UpgradeOption>(3);

        public void ResetRunUpgrades()
        {
            _stacks.Clear();
            CurrentChoices.Clear();
        }

        public void RollChoices()
        {
            CurrentChoices.Clear();
            var available = new List<UpgradeOption>();

            foreach (var opt in Pool)
            {
                int cur = _stacks.TryGetValue(opt.id, out int s) ? s : 0;
                if (cur < opt.maxStacks)
                {
                    var copy = opt;
                    copy.currentStacks = cur;
                    available.Add(copy);
                }
            }

            for (int i = 0; i < 3 && available.Count > 0; i++)
            {
                int pick = UnityEngine.Random.Range(0, available.Count);
                CurrentChoices.Add(available[pick]);
                available.RemoveAt(pick);
            }
        }

        public void Choose(int index)
        {
            if (index < 0 || index >= CurrentChoices.Count) return;
            var chosen = CurrentChoices[index];
            _stacks[chosen.id] = (_stacks.TryGetValue(chosen.id, out int s) ? s : 0) + 1;

            var player = FindFirstObjectByType<PlayerShipController>();
            if (player != null)
            {
                player.ApplyUpgrade(chosen.id);
            }
            GameLoop.Instance?.ResumeAfterLevelUp();
        }
    }
}
