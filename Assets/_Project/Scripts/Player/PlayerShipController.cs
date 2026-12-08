using System.Collections.Generic;
using SpaceShooter3D.Combat;
using SpaceShooter3D.Core;
using SpaceShooter3D.Progression;
using SpaceShooter3D.VFX;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SpaceShooter3D.Player
{
    /// <summary>
    /// Controls player spaceship movement (drag-to-fly + WASD), auto-fire weapons,
    /// attack drones, and active EMP Pulse skill.
    /// </summary>
    [RequireComponent(typeof(HealthComponent))]
    public class PlayerShipController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 12f;
        [SerializeField] private float dragFollowSpeed = 20f;
        [SerializeField] private Vector2 xBounds = new Vector2(-5.4f, 5.4f);
        [SerializeField] private Vector2 zBounds = new Vector2(-7.2f, 5.0f);
        [SerializeField] private float maxBankAngle = 24f;

        [Header("Weapons")]
        [SerializeField] private GameObject playerBulletPrefab;
        [SerializeField] private GameObject dronePrefab;
        [SerializeField] private float baseFireInterval = 0.18f;
        [SerializeField] private float baseDamage = 18f;
        [SerializeField] private float bulletSpeed = 24f;

        [Header("EMP Active Skill")]
        [SerializeField] private float empCooldown = 8f;
        [SerializeField] private float empDamage = 65f;

        public float DamageMultiplier { get; private set; } = 1f;
        public float FireRateMultiplier { get; private set; } = 1f;
        public int ExtraSpreadStreams { get; private set; }
        public int DroneCount => _drones.Count;
        public float EmpCooldownRemaining => Mathf.Max(0f, _nextEmpTime - Time.time);
        public float EmpCooldownTotal => empCooldown;
        public bool IsEmpReady => Time.time >= _nextEmpTime;

        private HealthComponent _health;
        private EngineThrusterVfx _thrusterVfx;
        private Camera _mainCam;
        private float _fireTimer;
        private float _droneFireTimer;
        private float _nextEmpTime;
        private Vector3 _lastPos;
        private bool _isDragging;
        private Vector3 _dragOffset;
        private bool _enteredCombat;
        private readonly List<Transform> _drones = new List<Transform>();

        public void SetPrefabs(GameObject bulletPrefab, GameObject droneObjPrefab)
        {
            playerBulletPrefab = bulletPrefab;
            dronePrefab = droneObjPrefab;
        }

        private void Awake()
        {
            _health = GetComponent<HealthComponent>();
            ApplyProfileStats();
            _health.Died += OnPlayerDied;
            if (GetComponent<HitFeedback>() == null) gameObject.AddComponent<HitFeedback>();
            _thrusterVfx = GetComponent<EngineThrusterVfx>();
            if (_thrusterVfx == null) _thrusterVfx = gameObject.AddComponent<EngineThrusterVfx>();
            _mainCam = Camera.main;
            _lastPos = transform.position;
        }

        public void ApplyProfileStats()
        {
            if (_health != null)
                _health.Configure(PlayerProfile.GetEffectiveHull(), PlayerProfile.GetTierInfo(1).shield);
            baseDamage = PlayerProfile.GetEffectiveDamage();
            FireRateMultiplier = PlayerProfile.GetEffectiveFireRateMultiplier();
        }

        private void OnDestroy()
        {
            if (_health != null)
                _health.Died -= OnPlayerDied;
        }

        private void OnPlayerDied()
        {
            GameLoop.Instance?.Lose();
        }

        private void Update()
        {
            if (GameLoop.Instance == null) return;

            if (GameLoop.Instance.State == RunState.Ready)
            {
                // Live 3D Hangar / Home showcase hover
                float bob = Mathf.Sin(Time.time * 2.0f) * 0.22f;
                float roll = Mathf.Sin(Time.time * 1.1f) * 14f;
                transform.position = Vector3.Lerp(transform.position, new Vector3(0f, 0.8f, 1.2f + bob), 6f * Time.deltaTime);
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(-8f, 0f, roll), 6f * Time.deltaTime);
                _thrusterVfx?.SetMoveIntensity(0.45f);
                return;
            }

            if (GameLoop.Instance.State != RunState.Running)
                return;

            if (!_enteredCombat)
            {
                _enteredCombat = true;
                ApplyProfileStats();
                transform.position = new Vector3(0f, 0f, -5f);
                transform.rotation = Quaternion.identity;
                _lastPos = transform.position;
            }

            HandleMovement();
            HandleAutoFire();
            HandleDrones();

            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                TriggerEmpPulse();
            }
        }

        private void HandleMovement()
        {
            Vector3 targetPos = transform.position;
            bool usedPointer = false;

            if (Pointer.current != null)
            {
                bool pressed = Pointer.current.press.isPressed;
                Vector2 screenPos = Pointer.current.position.ReadValue();

                if (pressed && _mainCam != null)
                {
                    Ray ray = _mainCam.ScreenPointToRay(screenPos);
                    Plane playPlane = new Plane(Vector3.up, Vector3.zero);
                    if (playPlane.Raycast(ray, out float enter))
                    {
                        Vector3 hit = ray.GetPoint(enter);
                        if (!_isDragging)
                        {
                            _isDragging = true;
                            _dragOffset = transform.position - hit;
                        }
                        targetPos = Vector3.Lerp(transform.position, hit + _dragOffset, dragFollowSpeed * Time.deltaTime);
                        usedPointer = true;
                    }
                }
                else
                {
                    _isDragging = false;
                }
            }

            if (!usedPointer && Keyboard.current != null)
            {
                float h = 0f;
                float v = 0f;
                if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) h -= 1f;
                if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) h += 1f;
                if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) v += 1f;
                if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) v -= 1f;

                Vector3 dir = new Vector3(h, 0f, v).normalized;
                targetPos += dir * (moveSpeed * Time.deltaTime);
            }

            targetPos.x = Mathf.Clamp(targetPos.x, xBounds.x, xBounds.y);
            targetPos.z = Mathf.Clamp(targetPos.z, zBounds.x, zBounds.y);
            targetPos.y = 0f;

            Vector3 delta = targetPos - _lastPos;
            float dt = Mathf.Max(Time.deltaTime, 0.0001f);
            float vx = delta.x / dt;
            float speedMag = delta.magnitude / dt;
            _thrusterVfx?.SetMoveIntensity(speedMag / Mathf.Max(1f, moveSpeed));
            float targetBank = Mathf.Clamp(-vx * 1.8f, -maxBankAngle, maxBankAngle);
            Quaternion desiredRot = Quaternion.Euler(0f, 0f, targetBank);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, 12f * Time.deltaTime);

            transform.position = targetPos;
            _lastPos = targetPos;
        }

        private void HandleAutoFire()
        {
            if (playerBulletPrefab == null) return;
            _fireTimer -= Time.deltaTime;
            if (_fireTimer > 0f) return;

            _fireTimer = baseFireInterval / Mathf.Max(0.2f, FireRateMultiplier);
            float dmg = baseDamage * DamageMultiplier;

            // Twin center cannons
            SpawnBullet(transform.position + new Vector3(-0.28f, 0f, 0.7f), Vector3.forward * bulletSpeed, dmg);
            SpawnBullet(transform.position + new Vector3(0.28f, 0f, 0.7f), Vector3.forward * bulletSpeed, dmg);
            SpaceAudio.Instance?.PlayLaser();

            // Optional angled spread streams from upgrades
            for (int i = 1; i <= ExtraSpreadStreams; i++)
            {
                float angle = i * 11f;
                Vector3 rightDir = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
                Vector3 leftDir = Quaternion.Euler(0f, -angle, 0f) * Vector3.forward;
                SpawnBullet(transform.position + new Vector3(0.4f, 0f, 0.5f), rightDir * bulletSpeed, dmg * 0.8f);
                SpawnBullet(transform.position + new Vector3(-0.4f, 0f, 0.5f), leftDir * bulletSpeed, dmg * 0.8f);
            }
        }

        private void HandleDrones()
        {
            if (_drones.Count == 0 || playerBulletPrefab == null) return;

            for (int i = 0; i < _drones.Count; i++)
            {
                float angle = (Time.time * 2.2f) + (i * Mathf.PI * 2f / _drones.Count);
                Vector3 offset = new Vector3(Mathf.Cos(angle) * 1.45f, 0.15f, Mathf.Sin(angle) * 0.9f);
                _drones[i].position = Vector3.Lerp(_drones[i].position, transform.position + offset, 12f * Time.deltaTime);
            }

            _droneFireTimer -= Time.deltaTime;
            if (_droneFireTimer > 0f) return;
            _droneFireTimer = 0.42f / Mathf.Max(0.5f, FireRateMultiplier);

            Transform target = FindNearestEnemy();
            foreach (Transform d in _drones)
            {
                Vector3 dir = target != null ? (target.position - d.position).normalized : Vector3.forward;
                dir.y = 0f;
                if (dir.sqrMagnitude < 0.01f) dir = Vector3.forward;
                SpawnBullet(d.position, dir.normalized * (bulletSpeed * 0.95f), baseDamage * 0.65f * DamageMultiplier);
            }
        }

        private Transform FindNearestEnemy()
        {
            var enemies = FindObjectsByType<HealthComponent>(FindObjectsSortMode.None);
            Transform best = null;
            float bestDist = float.MaxValue;
            foreach (var h in enemies)
            {
                if (h == _health || h.IsDead) continue;
                float d = (h.transform.position - transform.position).sqrMagnitude;
                if (d < bestDist)
                {
                    bestDist = d;
                    best = h.transform;
                }
            }
            return best;
        }

        private void SpawnBullet(Vector3 pos, Vector3 vel, float dmg)
        {
            GameObject go = Instantiate(playerBulletPrefab, pos, Quaternion.LookRotation(vel, Vector3.up));
            var proj = go.GetComponent<SpaceShooter3D.Combat.Projectile>();
            if (proj != null)
                proj.Initialize(vel, dmg, true);
        }

        public bool TriggerEmpPulse()
        {
            if (!IsEmpReady) return false;
            if (GameLoop.Instance == null || GameLoop.Instance.State != RunState.Running) return false;

            _nextEmpTime = Time.time + empCooldown;
            CombatVfx.SpawnEmpRing(transform.position, this);
            SpaceAudio.Instance?.PlayEmp();

            // Clear enemy projectiles
            var bullets = FindObjectsByType<SpaceShooter3D.Combat.Projectile>(FindObjectsSortMode.None);
            foreach (var b in bullets)
            {
                if (!b.IsPlayerOwned)
                    Destroy(b.gameObject);
            }

            // Damage all active enemies
            var healths = FindObjectsByType<HealthComponent>(FindObjectsSortMode.None);
            foreach (var h in healths)
            {
                if (h != _health && !h.IsDead)
                    h.TakeDamage(empDamage * DamageMultiplier);
            }

            return true;
        }

        public void ApplyUpgrade(string upgradeId)
        {
            switch (upgradeId)
            {
                case "cannon_dmg":
                    DamageMultiplier += 0.15f;
                    break;
                case "fire_rate":
                    FireRateMultiplier += 0.12f;
                    break;
                case "spread_shot":
                    ExtraSpreadStreams = Mathf.Min(1, ExtraSpreadStreams + 1);
                    break;
                case "attack_drone":
                    AddDrone();
                    break;
                case "hull_repair":
                    _health.Heal(35f, 25f);
                    break;
                case "emp_haste":
                    empCooldown = Mathf.Max(4.0f, empCooldown * 0.85f);
                    break;
            }
        }

        private void AddDrone()
        {
            if (_drones.Count >= 4 || dronePrefab == null) return;
            GameObject d = Instantiate(dronePrefab, transform.position + Vector3.right * 1.4f, Quaternion.identity);
            _drones.Add(d.transform);
        }
    }
}
