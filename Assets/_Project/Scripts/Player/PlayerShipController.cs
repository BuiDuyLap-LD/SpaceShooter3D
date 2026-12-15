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

        [Header("Ship Tier Visuals")]
        [SerializeField] private GameObject[] tierVisualPrefabs = new GameObject[5];
        [SerializeField] private float targetVisualSpan = 2.25f;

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
        public bool IsOverdriveActive => Time.time < _overdriveUntil;
        public bool IsAegisActive => _health != null && _health.IsInvulnerable;

        private readonly float[] _itemReadyTimes = new float[3];
        private float _overdriveUntil = -99f;
        private GameObject _aegisBubble;
        private GameObject _overdriveAura;

        public float GetItemCooldownRemaining(int index)
        {
            int idx = Mathf.Clamp(index, 0, 2);
            return Mathf.Max(0f, _itemReadyTimes[idx] - Time.time);
        }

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
        private int _currentVisualTier = -1;
        private int _cannonDamageStacks;
        private int _fireRateStacks;
        private readonly List<Transform> _drones = new List<Transform>();

        public void SetPrefabs(GameObject bulletPrefab, GameObject droneObjPrefab)
        {
            playerBulletPrefab = bulletPrefab;
            dronePrefab = droneObjPrefab;
        }

        public void SetTierVisualPrefabs(GameObject[] prefabs)
        {
            tierVisualPrefabs = prefabs;
            _currentVisualTier = -1;
            if (Application.isPlaying)
                RefreshVisualModel();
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

        private const float MaxMatchDamageMultiplier = 2.6f;
        private const float MaxMatchFireRateMultiplier = 2.2f;
        private const int MaxDrones = 2;

        public void ApplyProfileStats()
        {
            if (_health != null)
                _health.Configure(PlayerProfile.GetEffectiveHull(), PlayerProfile.GetEffectiveShield());
            baseDamage = Mathf.Min(PlayerProfile.GetEffectiveDamage(), 75f);
            FireRateMultiplier = Mathf.Clamp(PlayerProfile.GetEffectiveFireRateMultiplier(), 0.8f, MaxMatchFireRateMultiplier);
            RefreshVisualModel();
        }

        public void RefreshVisualModel(int previewTierOverride = -1)
        {
            int targetTier = previewTierOverride > 0
                ? Mathf.Clamp(previewTierOverride, 1, 5)
                : PlayerProfile.SelectedTier;

            if (targetTier == _currentVisualTier) return;
            if (tierVisualPrefabs == null || targetTier - 1 >= tierVisualPrefabs.Length) return;

            GameObject modelPrefab = tierVisualPrefabs[targetTier - 1];
            if (modelPrefab == null) return;

            _currentVisualTier = targetTier;

            Transform oldVisual = transform.Find("VisualModel");
            if (oldVisual != null)
            {
                if (Application.isPlaying) Destroy(oldVisual.gameObject);
                else DestroyImmediate(oldVisual.gameObject);
            }

            GameObject newVisual = Instantiate(modelPrefab, transform);
            newVisual.name = "VisualModel";
            newVisual.transform.localPosition = Vector3.zero;
            newVisual.transform.localRotation = Quaternion.identity;
            newVisual.transform.localScale = Vector3.one;

            foreach (var col in newVisual.GetComponentsInChildren<Collider>(true))
                Destroy(col);
            foreach (var rb in newVisual.GetComponentsInChildren<Rigidbody>(true))
                Destroy(rb);
            foreach (var cam in newVisual.GetComponentsInChildren<Camera>(true))
                Destroy(cam);
            foreach (var listener in newVisual.GetComponentsInChildren<AudioListener>(true))
                Destroy(listener);

            // Auto-normalize scale to targetVisualSpan
            Renderer[] renderers = newVisual.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length > 0)
            {
                Bounds bounds = renderers[0].bounds;
                for (int i = 1; i < renderers.Length; i++)
                    bounds.Encapsulate(renderers[i].bounds);

                float maxSpan = Mathf.Max(bounds.size.x, bounds.size.z);
                if (maxSpan > 0.01f)
                {
                    float scaleFactor = targetVisualSpan / maxSpan;
                    newVisual.transform.localScale = Vector3.one * scaleFactor;
                }
            }

            GetComponent<HitFeedback>()?.RefreshRenderers();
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
                // Live 3D Hangar / Home showcase hover in upper-center clear zone
                float bob = Mathf.Sin(Time.time * 2.0f) * 0.16f;
                float roll = Mathf.Sin(Time.time * 1.1f) * 14f;
                transform.position = Vector3.Lerp(transform.position, new Vector3(0f, 1.2f, 2.55f + bob), 6f * Time.deltaTime);
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(-16f, 0f, roll), 6f * Time.deltaTime);
                _thrusterVfx?.SetMoveIntensity(0.45f);
                return;
            }

            if (GameLoop.Instance.State != RunState.Running)
                return;

            if (!_enteredCombat)
            {
                _enteredCombat = true;
                _cannonDamageStacks = 0;
                _fireRateStacks = 0;
                ExtraSpreadStreams = 0;
                ApplyProfileStats();
                empCooldown = 8f * PlayerProfile.GetEmpCooldownMultiplier();

                int tier = PlayerProfile.SelectedTier;
                if (tier == 3 || tier == 5)
                    AddDrone();
                if (tier >= 4)
                    ExtraSpreadStreams = 1;

                transform.position = new Vector3(0f, 0f, -5f);
                transform.rotation = Quaternion.identity;
                _lastPos = transform.position;
            }

            HandleMovement();
            HandleAutoFire();
            HandleDrones();
            UpdateSupportVisuals();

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

            targetPos.x = Mathf.Clamp(targetPos.x, GetMinXBound(), GetMaxXBound());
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

        private float GetMinXBound()
        {
            if (_mainCam == null) return xBounds.x;
            Ray r = _mainCam.ViewportPointToRay(new Vector3(0.05f, 0.22f, 0f));
            Plane p = new Plane(Vector3.up, Vector3.zero);
            return p.Raycast(r, out float d) ? Mathf.Min(xBounds.x, r.GetPoint(d).x) : xBounds.x;
        }

        private float GetMaxXBound()
        {
            if (_mainCam == null) return xBounds.y;
            Ray r = _mainCam.ViewportPointToRay(new Vector3(0.95f, 0.22f, 0f));
            Plane p = new Plane(Vector3.up, Vector3.zero);
            return p.Raycast(r, out float d) ? Mathf.Max(xBounds.y, r.GetPoint(d).x) : xBounds.y;
        }

        private void HandleAutoFire()
        {
            if (playerBulletPrefab == null) return;
            _fireTimer -= Time.deltaTime;
            if (_fireTimer > 0f) return;

            float overdriveRate = IsOverdriveActive ? 1.4f : 1f;
            float overdriveDmg = IsOverdriveActive ? 1.6f : 1f;
            _fireTimer = baseFireInterval / Mathf.Max(0.2f, FireRateMultiplier * overdriveRate);
            float dmg = baseDamage * DamageMultiplier * overdriveDmg;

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
                SpawnBullet(transform.position + new Vector3(0.4f, 0f, 0.5f), rightDir * bulletSpeed, dmg * 0.8f, 0.88f);
                SpawnBullet(transform.position + new Vector3(-0.4f, 0f, 0.5f), leftDir * bulletSpeed, dmg * 0.8f, 0.88f);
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
                SpawnBullet(d.position, dir.normalized * (bulletSpeed * 0.95f), baseDamage * 0.65f * DamageMultiplier, 0.78f);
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

        private void SpawnBullet(Vector3 pos, Vector3 vel, float dmg, float localScaleFactor = 1f)
        {
            GameObject go = Instantiate(playerBulletPrefab, pos, Quaternion.LookRotation(vel, Vector3.up));
            var proj = go.GetComponent<SpaceShooter3D.Combat.Projectile>();
            if (proj != null)
            {
                proj.Initialize(vel, dmg, true);
                GetBulletEvolutionStyle(out Color bulletColor, out float scaleMult);
                proj.SetVisualStyle(bulletColor, scaleMult * localScaleFactor);
            }
        }

        private void GetBulletEvolutionStyle(out Color hdrColor, out float scaleMult)
        {
            float baseScale = 1f + _cannonDamageStacks * 0.28f + _fireRateStacks * 0.08f + ExtraSpreadStreams * 0.10f;
            if (IsOverdriveActive) baseScale *= 1.22f;
            scaleMult = Mathf.Min(baseScale, 2.0f);

            if (IsOverdriveActive)
            {
                hdrColor = new Color(1.0f, 0.45f, 0.12f, 1f) * 2.8f;
                return;
            }

            // Evolve bullet color with HDR intensity for URP Bloom
            if (_cannonDamageStacks >= 2 && _fireRateStacks >= 1)
            {
                // Max synergy: Hyper Magenta Plasma
                hdrColor = new Color(1.0f, 0.25f, 0.75f, 1f) * 2.5f;
            }
            else if (_cannonDamageStacks >= 2)
            {
                // Heavy Cannon Lv2: Hyperion Crimson-Orange
                hdrColor = new Color(1.0f, 0.34f, 0.14f, 1f) * 2.4f;
            }
            else if (_cannonDamageStacks == 1 && _fireRateStacks >= 1)
            {
                // Damage + Rapid Fire: Neon Emerald-Gold
                hdrColor = new Color(0.28f, 1.0f, 0.55f, 1f) * 2.3f;
            }
            else if (_cannonDamageStacks == 1)
            {
                // Heavy Cannon Lv1: Solar Gold
                hdrColor = new Color(1.0f, 0.82f, 0.22f, 1f) * 2.3f;
            }
            else if (_fireRateStacks >= 1)
            {
                // Rapid Fire: Electric Violet
                hdrColor = new Color(0.72f, 0.38f, 1.0f, 1f) * 2.3f;
            }
            else if (ExtraSpreadStreams >= 1)
            {
                // Spread Shot: Bright Aqua-Mint
                hdrColor = new Color(0.18f, 1.0f, 0.82f, 1f) * 2.2f;
            }
            else
            {
                // Default: Standard Cyan Laser
                hdrColor = new Color(0.22f, 0.85f, 1.0f, 1f) * 2.0f;
            }
        }

        private void UpdateSupportVisuals()
        {
            if (_aegisBubble != null)
            {
                bool active = IsAegisActive;
                if (_aegisBubble.activeSelf != active) _aegisBubble.SetActive(active);
                if (active)
                {
                    float s = 2.75f + Mathf.Sin(Time.time * 8f) * 0.10f;
                    _aegisBubble.transform.localScale = new Vector3(s, s * 0.72f, s);
                    _aegisBubble.transform.Rotate(0f, 65f * Time.deltaTime, 0f, Space.Self);
                }
            }

            if (_overdriveAura != null)
            {
                bool active = IsOverdriveActive;
                if (_overdriveAura.activeSelf != active) _overdriveAura.SetActive(active);
                if (active)
                {
                    float s = 2.5f + Mathf.Sin(Time.time * 12f) * 0.14f;
                    _overdriveAura.transform.localScale = new Vector3(s, 0.25f, s);
                    _overdriveAura.transform.Rotate(0f, -140f * Time.deltaTime, 0f, Space.Self);
                }
            }
        }

        private GameObject CreateAuraMesh(string objName, Color color, Vector3 scale)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = objName;
            go.transform.SetParent(transform, false);
            go.transform.localPosition = Vector3.zero;
            go.transform.localScale = scale;
            Destroy(go.GetComponent<Collider>());

            Shader s = Shader.Find("Universal Render Pipeline/Unlit");
            Material mat = new Material(s != null ? s : Shader.Find("Unlit/Transparent"));
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = 3000;

            var r = go.GetComponent<Renderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            return go;
        }

        public bool TryUseSupportItem(int index)
        {
            if (GameLoop.Instance == null || GameLoop.Instance.State != RunState.Running) return false;
            int idx = Mathf.Clamp(index, 0, 2);
            if (Time.time < _itemReadyTimes[idx]) return false;
            if (!PlayerProfile.TryConsumeSupportItem(idx)) return false;

            _itemReadyTimes[idx] = Time.time + 8f;
            switch (idx)
            {
                case 0: // Nano Repair
                    _health?.Heal(_health.MaxHull * 0.5f, _health.MaxShield * 0.5f);
                    FloatingTextVfx.Spawn(transform.position, "REPAIR +50%", Palette.XpGem, 5.5f, 0.9f);
                    SpaceAudio.Instance?.PlayLevelUp();
                    break;
                case 1: // Aegis Shield
                    _health?.GrantInvulnerability(5f);
                    if (_aegisBubble == null)
                        _aegisBubble = CreateAuraMesh("AegisShieldBubble", new Color(0.22f, 0.88f, 1.0f, 0.28f), new Vector3(2.8f, 2.0f, 2.8f));
                    _aegisBubble.SetActive(true);
                    CombatVfx.SpawnEmpRing(transform.position, this);
                    FloatingTextVfx.Spawn(transform.position, "AEGIS 5s", Palette.PlayerLaser, 5.5f, 0.9f);
                    SpaceAudio.Instance?.PlayEmp();
                    break;
                case 2: // Overdrive
                    _overdriveUntil = Time.time + 8f;
                    if (_overdriveAura == null)
                        _overdriveAura = CreateAuraMesh("OverdriveAura", new Color(1.0f, 0.55f, 0.15f, 0.32f), new Vector3(2.5f, 0.25f, 2.5f));
                    _overdriveAura.SetActive(true);
                    FloatingTextVfx.Spawn(transform.position, "OVERDRIVE!", Palette.GoldAccent, 5.8f, 0.9f);
                    SpaceAudio.Instance?.PlayLevelUp();
                    break;
            }
            return true;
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
            float tierEmpMult = PlayerProfile.SelectedTier >= 5 ? 1.35f : 1f;
            var healths = FindObjectsByType<HealthComponent>(FindObjectsSortMode.None);
            foreach (var h in healths)
            {
                if (h != _health && !h.IsDead)
                    h.TakeDamage(empDamage * DamageMultiplier * tierEmpMult);
            }

            return true;
        }

        public void ApplyUpgrade(string upgradeId)
        {
            switch (upgradeId)
            {
                case "cannon_dmg":
                    _cannonDamageStacks++;
                    DamageMultiplier = Mathf.Min(MaxMatchDamageMultiplier, DamageMultiplier + 0.15f);
                    break;
                case "fire_rate":
                    _fireRateStacks++;
                    FireRateMultiplier = Mathf.Min(MaxMatchFireRateMultiplier, FireRateMultiplier + 0.12f);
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
            if (_drones.Count >= MaxDrones || dronePrefab == null) return;
            GameObject d = Instantiate(dronePrefab, transform.position + Vector3.right * 1.4f, Quaternion.identity);
            _drones.Add(d.transform);
        }
    }
}
