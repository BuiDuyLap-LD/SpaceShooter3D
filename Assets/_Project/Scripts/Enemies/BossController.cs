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
        [SerializeField] private float hoverZ = 3.4f;
        [SerializeField] private float sweepWidth = 3.6f;

        public HealthComponent Health => _health;
        public int BossTier { get; private set; } = 3;
        public string BossDisplayName { get; private set; } = "MOTHERSHIP";
        public bool IsPhaseTwo { get; private set; }
        public event Action<bool> PhaseChanged;

        private GameObject _enemyBulletPrefab;
        private HealthComponent _health;
        private float _attackTimer = 1.2f;
        private float _spiralAngle;
        private bool _arrived;
        private float _telegraphCooldown = 4.5f;
        private float _telegraphCharge;
        private bool _isChargingLaser;
        private LineRenderer _warningLine;

        public void Initialize(GameObject enemyBulletPrefab)
        {
            Initialize(enemyBulletPrefab, 3, maxHp, 1f);
        }

        public void Initialize(GameObject enemyBulletPrefab, int bossTier, float customHp, float scaleMultiplier)
        {
            _enemyBulletPrefab = enemyBulletPrefab;
            BossTier = Mathf.Clamp(bossTier, 1, 3);
            BossDisplayName = ResolveBossDisplayName(gameObject.name);
            transform.localScale = Vector3.one * Mathf.Max(0.45f, scaleMultiplier);
            _health = GetComponent<HealthComponent>();
            _health.Configure(customHp);
        }

        private static string ResolveBossDisplayName(string rawName)
        {
            string clean = rawName.Replace("(Clone)", "").Replace("PF_Boss_", "").Replace("PF_Boss", "").Trim();
            if (clean.Contains("ReaperHydra")) return "REAPER HYDRA";
            if (clean.Contains("ThugWarlord")) return "THUG WARLORD";
            if (clean.Contains("SpectreElite")) return "SPECTRE ELITE";
            if (clean.Contains("CorsairCommand")) return "CORSAIR COMMAND";
            if (clean.Contains("HiRezRed")) return "CRIMSON TITAN";
            if (clean.Contains("HiRezGrey4")) return "DREADNOUGHT IV";
            if (clean.Contains("HiRezGrey5")) return "BASTION OVERLORD";
            if (clean.Contains("Hurricane")) return "HURRICANE MK-X";
            return string.IsNullOrEmpty(clean) ? "MOTHERSHIP" : clean.ToUpperInvariant();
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
            CombatVfx.SpawnExplosion(transform.position, Palette.GoldAccent, 2.4f + BossTier * 0.4f);
            SpaceAudio.Instance?.PlayExplosion();
            int scoreReward = BossTier == 1 ? 600 : (BossTier == 2 ? 1200 : 2500);
            GameLoop.Instance?.AddScore(scoreReward);
            GameLoop.Instance?.RegisterBossDefeated(BossTier);
            if (BossTier >= 3)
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
            float effectiveSweep = GetEffectiveSweepWidth();
            float x = Mathf.Sin(Time.time * speed) * effectiveSweep;
            transform.position = new Vector3(x, 0f, hoverZ);

            // Boss 3 Phase 2 Telegraph Laser Attack
            if (BossTier >= 3 && IsPhaseTwo)
            {
                if (!_isChargingLaser)
                {
                    _telegraphCooldown -= Time.deltaTime;
                    if (_telegraphCooldown <= 0f)
                    {
                        _isChargingLaser = true;
                        _telegraphCharge = 0.8f;
                        EnsureWarningLine();
                        _warningLine.enabled = true;
                        SpaceAudio.Instance?.PlayWarning();
                    }
                }
                else
                {
                    _telegraphCharge -= Time.deltaTime;
                    if (_warningLine != null)
                    {
                        _warningLine.SetPosition(0, transform.position + Vector3.back * 1.1f);
                        _warningLine.SetPosition(1, transform.position + Vector3.back * 22f);
                        float pulse = 0.12f + 0.08f * Mathf.PingPong(Time.time * 18f, 1f);
                        _warningLine.startWidth = pulse;
                        _warningLine.endWidth = pulse;
                    }

                    if (_telegraphCharge <= 0f)
                    {
                        _isChargingLaser = false;
                        _telegraphCooldown = 5.5f;
                        if (_warningLine != null) _warningLine.enabled = false;
                        FireTelegraphBurst();
                    }
                }
            }

            _attackTimer -= Time.deltaTime;
            if (_attackTimer <= 0f)
            {
                float tierIntervalScale = BossTier == 1 ? 1.15f : (BossTier == 2 ? 1.0f : 0.90f);
                if (IsPhaseTwo)
                {
                    FireSpiralBurst(BossTier == 1 ? 6 : 8, 8.2f);
                    _attackTimer = Mathf.Max(0.52f, 0.60f * tierIntervalScale);
                }
                else
                {
                    FireFanBurst(BossTier == 1 ? 4 : 5, 7.2f);
                    _attackTimer = Mathf.Max(0.95f, 1.25f * tierIntervalScale);
                }
            }
        }

        private float GetEffectiveSweepWidth()
        {
            Camera cam = Camera.main;
            if (cam == null) return sweepWidth;
            Ray r = cam.ViewportPointToRay(new Vector3(0.84f, 0.70f, 0f));
            Plane p = new Plane(Vector3.up, Vector3.zero);
            if (p.Raycast(r, out float d))
                return Mathf.Max(sweepWidth, Mathf.Abs(r.GetPoint(d).x));
            return sweepWidth;
        }

        private void EnsureWarningLine()
        {
            if (_warningLine != null) return;
            var lineGo = new GameObject("BossTelegraphLine");
            lineGo.transform.SetParent(transform, false);
            _warningLine = lineGo.AddComponent<LineRenderer>();
            _warningLine.positionCount = 2;
            _warningLine.useWorldSpace = true;
            _warningLine.startWidth = 0.16f;
            _warningLine.endWidth = 0.16f;
            Shader s = Shader.Find("Universal Render Pipeline/Unlit");
            var mat = new Material(s != null ? s : Shader.Find("Unlit/Color"));
            mat.SetColor("_BaseColor", new Color(1f, 0.18f, 0.24f, 0.85f));
            _warningLine.sharedMaterial = mat;
            _warningLine.enabled = false;
        }

        private void FireTelegraphBurst()
        {
            if (_enemyBulletPrefab == null) return;
            float[] angles = { -8f, -4f, 0f, 4f, 8f };
            foreach (float a in angles)
            {
                Vector3 dir = Quaternion.Euler(0f, a, 0f) * Vector3.back;
                SpawnBullet(dir, 13.5f);
            }
            SpaceAudio.Instance?.PlayLaser();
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
            {
                float dmg = Mathf.Clamp(11f + BossTier * 3f, 12f, 20f);
                proj.Initialize(dir.normalized * speed, dmg, false, 6f);
            }
        }
    }
}
