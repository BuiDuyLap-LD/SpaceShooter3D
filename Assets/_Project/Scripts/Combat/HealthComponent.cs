using System;
using UnityEngine;

namespace SpaceShooter3D.Combat
{
    /// <summary>
    /// Reusable Hull + Shield health component for player, enemies, and bosses.
    /// </summary>
    public class HealthComponent : MonoBehaviour
    {
        [SerializeField] private float maxHull = 100f;
        [SerializeField] private float maxShield = 0f;
        [SerializeField] private float shieldRegenDelay = 3f;
        [SerializeField] private float shieldRegenRate = 8f;

        public float MaxHull => maxHull;
        public float CurrentHull { get; private set; }
        public float MaxShield => maxShield;
        public float CurrentShield { get; private set; }
        public bool IsDead { get; private set; }

        public event Action<float, float, float, float> HealthChanged; // hull, maxHull, shield, maxShield
        public event Action Damaged;
        public event Action<float> DamagedAmount;
        public event Action Died;

        private float _lastDamageTime = -99f;
        private float _invulnerableUntil = -99f;

        public bool IsInvulnerable => Time.time < _invulnerableUntil;

        public void GrantInvulnerability(float seconds)
        {
            _invulnerableUntil = Mathf.Max(_invulnerableUntil, Time.time + Mathf.Max(0f, seconds));
        }

        public void Configure(float hull, float shield = 0f)
        {
            maxHull = hull;
            maxShield = shield;
            CurrentHull = maxHull;
            CurrentShield = maxShield;
            IsDead = false;
            HealthChanged?.Invoke(CurrentHull, maxHull, CurrentShield, maxShield);
        }

        private void Awake()
        {
            CurrentHull = maxHull;
            CurrentShield = maxShield;
        }

        private void Update()
        {
            if (IsDead || maxShield <= 0f || CurrentShield >= maxShield) return;
            if (Time.time - _lastDamageTime >= shieldRegenDelay)
            {
                CurrentShield = Mathf.Min(maxShield, CurrentShield + shieldRegenRate * Time.deltaTime);
                HealthChanged?.Invoke(CurrentHull, maxHull, CurrentShield, maxShield);
            }
        }

        public void TakeDamage(float amount)
        {
            if (IsDead || amount <= 0f || IsInvulnerable) return;

            _lastDamageTime = Time.time;
            float remaining = amount;

            if (CurrentShield > 0f)
            {
                float absorbed = Mathf.Min(CurrentShield, remaining);
                CurrentShield -= absorbed;
                remaining -= absorbed;
            }

            if (remaining > 0f)
            {
                CurrentHull = Mathf.Max(0f, CurrentHull - remaining);
            }

            HealthChanged?.Invoke(CurrentHull, maxHull, CurrentShield, maxShield);
            Damaged?.Invoke();
            DamagedAmount?.Invoke(amount);

            if (CurrentHull <= 0f)
            {
                IsDead = true;
                Died?.Invoke();
            }
        }

        public void Heal(float hullAmount, float shieldAmount)
        {
            if (IsDead) return;
            CurrentHull = Mathf.Min(maxHull, CurrentHull + hullAmount);
            CurrentShield = Mathf.Min(maxShield, CurrentShield + shieldAmount);
            HealthChanged?.Invoke(CurrentHull, maxHull, CurrentShield, maxShield);
        }
    }
}
