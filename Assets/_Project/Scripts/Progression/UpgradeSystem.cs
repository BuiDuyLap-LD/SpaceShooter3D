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
    }

    /// <summary>
    /// Rolls 1-of-3 roguelite upgrade choices on level up and applies them to the player ship.
    /// </summary>
    public class UpgradeSystem : MonoBehaviour
    {
        private static readonly UpgradeOption[] Pool =
        {
            new UpgradeOption { id = "cannon_dmg", title = "Basic Cannon", rarity = "COMMON", description = "+25% primary weapon damage" },
            new UpgradeOption { id = "fire_rate", title = "Overclocked Barrel", rarity = "COMMON", description = "+22% fire rate" },
            new UpgradeOption { id = "attack_drone", title = "Attack Drone", rarity = "RARE", description = "Deploys an autonomous wingman drone" },
            new UpgradeOption { id = "spread_shot", title = "Twin Spread", rarity = "RARE", description = "Adds angled side laser streams" },
            new UpgradeOption { id = "hull_repair", title = "Nano Repair", rarity = "COMMON", description = "Restores +45 Hull & +40 Shield" },
            new UpgradeOption { id = "emp_haste", title = "EMP Capacitor", rarity = "RARE", description = "-20% EMP Pulse cooldown" }
        };

        public List<UpgradeOption> CurrentChoices { get; } = new List<UpgradeOption>(3);

        public void RollChoices()
        {
            CurrentChoices.Clear();
            var indices = new List<int>();
            for (int i = 0; i < Pool.Length; i++) indices.Add(i);

            for (int i = 0; i < 3 && indices.Count > 0; i++)
            {
                int pick = UnityEngine.Random.Range(0, indices.Count);
                CurrentChoices.Add(Pool[indices[pick]]);
                indices.RemoveAt(pick);
            }
        }

        public void Choose(int index)
        {
            if (index < 0 || index >= CurrentChoices.Count) return;
            var player = FindFirstObjectByType<PlayerShipController>();
            if (player != null)
            {
                player.ApplyUpgrade(CurrentChoices[index].id);
            }
            GameLoop.Instance?.ResumeAfterLevelUp();
        }
    }
}
