using SpaceShooter3D.Combat;
using SpaceShooter3D.Core;
using SpaceShooter3D.VFX;
using UnityEngine;

namespace SpaceShooter3D.Enemies
{
    public enum EnemyArchetype
    {
        Scout,
        Striker,
        Heavy
    }

    /// <summary>
    /// Standard enemy ship behavior: moves down/sine-weaves, fires enemy projectiles, drops XP on death.
    /// </summary>
    [RequireComponent(typeof(HealthComponent))]
    public class EnemyController : MonoBehaviour
    {
        [SerializeField] private EnemyArchetype archetype = EnemyArchetype.Scout;
        [SerializeField] private float moveSpeed = 3.2f;
        [SerializeField] private float fireInterval = 1.9f;
        [SerializeField] private float bulletSpeed = 8.5f;
        [SerializeField] private float bulletDamage = 15f;
        [SerializeField] private int scoreReward = 100;
        [SerializeField] private int xpDropCount = 1;

        private GameObject _enemyBulletPrefab;
        private GameObject _xpGemPrefab;
        private GameObject _coinPrefab;
        private HealthComponent _health;
        private Transform _player;
        private float _fireTimer;
        private float _spawnX;
        private float _phase;

        public void Configure(EnemyArchetype type, GameObject bulletPrefab, GameObject xpPrefab, GameObject coinPrefab = null, float hpScale = 1f)
        {
            archetype = type;
            _enemyBulletPrefab = bulletPrefab;
            _xpGemPrefab = xpPrefab;
            _coinPrefab = coinPrefab;

            _health = GetComponent<HealthComponent>();
            switch (type)
            {
                case EnemyArchetype.Scout:
                    _health.Configure(36f * hpScale);
                    moveSpeed = 3.6f;
                    fireInterval = 2.1f;
                    scoreReward = 100;
                    xpDropCount = 1;
                    break;
                case EnemyArchetype.Striker:
                    _health.Configure(65f * hpScale);
                    moveSpeed = 2.6f;
                    fireInterval = 1.55f;
                    scoreReward = 180;
                    xpDropCount = 2;
                    break;
                case EnemyArchetype.Heavy:
                    _health.Configure(120f * hpScale);
                    moveSpeed = 1.7f;
                    fireInterval = 1.8f;
                    scoreReward = 320;
                    xpDropCount = 3;
                    break;
            }
        }

        private void Awake()
        {
            _health = GetComponent<HealthComponent>();
            _health.Died += OnEnemyDied;
            if (GetComponent<HitFeedback>() == null) gameObject.AddComponent<HitFeedback>();
            _spawnX = transform.position.x;
            _phase = Random.Range(0f, Mathf.PI * 2f);
            _fireTimer = Random.Range(0.5f, fireInterval);
        }

        private void Start()
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) _player = p.transform;
        }

        private void OnDestroy()
        {
            if (_health != null)
                _health.Died -= OnEnemyDied;
        }

        private void Update()
        {
            if (GameLoop.Instance == null || GameLoop.Instance.State != RunState.Running)
                return;

            Vector3 pos = transform.position;
            pos.z -= moveSpeed * Time.deltaTime;
            if (archetype == EnemyArchetype.Scout)
            {
                pos.x = _spawnX + Mathf.Sin(Time.time * 2.4f + _phase) * 1.4f;
            }
            transform.position = pos;

            if (pos.z < -10.5f)
            {
                Destroy(gameObject);
                return;
            }

            _fireTimer -= Time.deltaTime;
            if (_fireTimer <= 0f && pos.z < 8.5f && pos.z > -4f)
            {
                _fireTimer = fireInterval;
                FirePattern();
            }
        }

        private void FirePattern()
        {
            if (_enemyBulletPrefab == null) return;

            if (archetype == EnemyArchetype.Heavy)
            {
                for (int i = -1; i <= 1; i++)
                {
                    Vector3 dir = Quaternion.Euler(0f, i * 18f, 0f) * Vector3.back;
                    SpawnEnemyBullet(dir);
                }
            }
            else if (archetype == EnemyArchetype.Striker && _player != null)
            {
                Vector3 dir = (_player.position - transform.position).normalized;
                dir.y = 0f;
                if (dir.sqrMagnitude < 0.01f) dir = Vector3.back;
                SpawnEnemyBullet(dir.normalized);
            }
            else
            {
                SpawnEnemyBullet(Vector3.back);
            }
        }

        private void SpawnEnemyBullet(Vector3 dir)
        {
            GameObject go = Instantiate(_enemyBulletPrefab, transform.position + Vector3.back * 0.6f, Quaternion.identity);
            var proj = go.GetComponent<SpaceShooter3D.Combat.Projectile>();
            if (proj != null)
                proj.Initialize(dir.normalized * bulletSpeed, bulletDamage, false, 6f);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            var playerHp = other.GetComponentInParent<HealthComponent>();
            if (playerHp != null && !playerHp.IsDead)
            {
                playerHp.TakeDamage(25f);
                _health.TakeDamage(9999f);
            }
        }

        private void OnEnemyDied()
        {
            GameLoop.Instance?.AddScore(scoreReward);
            CombatVfx.SpawnExplosion(transform.position, Palette.EnemyPrimary, archetype == EnemyArchetype.Heavy ? 1.6f : 1.0f);
            SpaceAudio.Instance?.PlayExplosion();

            bool dropXp = GameLoop.Instance == null || GameLoop.Instance.IsRogueliteEnabled;
            if (dropXp && _xpGemPrefab != null)
            {
                for (int i = 0; i < xpDropCount; i++)
                {
                    Vector3 offset = new Vector3(Random.Range(-0.5f, 0.5f), 0f, Random.Range(-0.4f, 0.4f));
                    Instantiate(_xpGemPrefab, transform.position + offset, Quaternion.identity);
                }
            }
            if (_coinPrefab != null && Random.value < 0.7f)
            {
                Vector3 offset = new Vector3(Random.Range(-0.4f, 0.4f), 0f, Random.Range(-0.3f, 0.3f));
                Instantiate(_coinPrefab, transform.position + offset, Quaternion.identity);
            }
            Destroy(gameObject);
        }
    }
}
