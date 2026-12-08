using System;
using SpaceShooter3D.Combat;
using SpaceShooter3D.Core;
using SpaceShooter3D.VFX;
using UnityEngine;

namespace SpaceShooter3D.Enemies
{
    /// <summary>
    /// Multi-phase Invasion Mothership boss: sweeps across the top arena, fires radial/spiral
    /// bullet-hell patterns, and exposes its core at 50% HP.
    /// </summary>
    [RequireComponent(typeof(HealthComponent))]
    public class BossController : MonoBehaviour
    {
        [SerializeField] private float maxHp = 1600f;
        [SerializeField] private float hoverZ = 5.4f;
        [SerializeField] private float sweepWidth = 3.6f;

        public HealthComponent Health => _health;
        public bool IsPhaseTwo { get; private set; }
        public event Action<bool> PhaseChanged;

        private GameObject _enemyBulletPrefab;
        private HealthComponent _health;
        private float _attackTimer = 1.2f;
        private float _spiralAngle;
        private bool _arrived;

        public void Initialize(GameObject enemyBulletPrefab)
        {
            _enemyBulletPrefab = enemyBulletPrefab;
            _health = GetComponent<HealthComponent>();
            _health.Configure(maxHp);
        }

        private void Awake()
        {
            _health = GetComponent<HealthComponent>();
            _health.Died += OnBossDied;
            _health.Damaged += OnBossDamaged;
            if (GetComponent<HitFeedback>() == null) gameObject.AddComponent<HitFeedback>();
        }

        private void OnDestroy()
        {
            if (_health != null)
            {
                _health.Died -= OnBossDied;
                _health.Damaged -= OnBossDamaged;
            }
        }

        private void OnBossDamaged()
        {
            if (!IsPhaseTwo && _health.CurrentHull <= _health.MaxHull * 0.5f)
            {
                IsPhaseTwo = true;
                CombatVfx.SpawnExplosion(transform.position, Palette.BossAccent, 2.0f);
                SpaceAudio.Instance?.PlayWarning();
                PhaseChanged?.Invoke(true);
            }
        }

        private void OnBossDied()
        {
            CombatVfx.SpawnExplosion(transform.position, Palette.GoldAccent, 3.0f);
            SpaceAudio.Instance?.PlayExplosion();
            GameLoop.Instance?.AddScore(2500);
            GameLoop.Instance?.Win();
            Destroy(gameObject);
        }

        private void Update()
        {
            if (GameLoop.Instance == null || GameLoop.Instance.State != RunState.Running)
                return;

            if (!_arrived)
            {
                Vector3 p = transform.position;
                p.z = Mathf.MoveTowards(p.z, hoverZ, 3.5f * Time.deltaTime);
                transform.position = p;
                if (Mathf.Abs(p.z - hoverZ) < 0.05f) _arrived = true;
                return;
            }

            float speed = IsPhaseTwo ? 1.55f : 1.0f;
            float x = Mathf.Sin(Time.time * speed) * sweepWidth;
            transform.position = new Vector3(x, 0f, hoverZ);

            _attackTimer -= Time.deltaTime;
            if (_attackTimer <= 0f)
            {
                if (IsPhaseTwo)
                {
                    FireSpiralBurst(8, 8.5f);
                    _attackTimer = 0.55f;
                }
                else
                {
                    FireFanBurst(5, 7.5f);
                    _attackTimer = 1.25f;
                }
            }
        }

        private void FireFanBurst(int count, float speed)
        {
            if (_enemyBulletPrefab == null) return;
            float spread = 60f;
            for (int i = 0; i < count; i++)
            {
                float t = count == 1 ? 0.5f : (float)i / (count - 1);
                float angle = Mathf.Lerp(-spread * 0.5f, spread * 0.5f, t);
                Vector3 dir = Quaternion.Euler(0f, angle, 0f) * Vector3.back;
                SpawnBullet(dir, speed);
            }
        }

        private void FireSpiralBurst(int count, float speed)
        {
            if (_enemyBulletPrefab == null) return;
            _spiralAngle += 22f;
            for (int i = 0; i < count; i++)
            {
                float angle = _spiralAngle + (360f / count) * i;
                Vector3 dir = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
                SpawnBullet(dir, speed);
            }
        }

        private void SpawnBullet(Vector3 dir, float speed)
        {
            GameObject go = Instantiate(_enemyBulletPrefab, transform.position + Vector3.back * 1.1f, Quaternion.identity);
            var proj = go.GetComponent<SpaceShooter3D.Combat.Projectile>();
            if (proj != null)
                proj.Initialize(dir.normalized * speed, 18f, false, 6f);
        }
    }
}
