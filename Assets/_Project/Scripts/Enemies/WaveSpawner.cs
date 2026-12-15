using System.Collections;
using SpaceShooter3D.Core;
using SpaceShooter3D.Progression;
using SpaceShooter3D.VFX;
using UnityEngine;

namespace SpaceShooter3D.Enemies
{
    [System.Serializable]
    public struct StageLoadout
    {
        public string stageName;
        public Material skyboxMaterial;
        public GameObject backdropPrefab;
        public float difficultyScale;
        public GameObject[] bossPrefabs; // 3 distinct bosses per stage
        public GameObject[] scoutVariants;
        public GameObject[] strikerVariants;
        public GameObject[] heavyVariants;
    }

    /// <summary>
    /// Spawns escalating enemy waves with stage-specific enemy/boss variants and space backdrops.
    /// </summary>
    public class WaveSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject scoutPrefab;
        [SerializeField] private GameObject strikerPrefab;
        [SerializeField] private GameObject heavyPrefab;
        [SerializeField] private GameObject bossPrefab;
        [SerializeField] private GameObject enemyBulletPrefab;
        [SerializeField] private GameObject xpGemPrefab;
        [SerializeField] private GameObject coinPrefab;
        [SerializeField] private StageLoadout[] stageLoadouts;

        private bool _started;
        private int _activeStageIndex = 1;
        private GameObject _activeBackdropInstance;

        public void SetPrefabs(GameObject scout, GameObject striker, GameObject heavy, GameObject boss, GameObject bullet, GameObject xp, GameObject coin = null)
        {
            scoutPrefab = scout;
            strikerPrefab = striker;
            heavyPrefab = heavy;
            bossPrefab = boss;
            enemyBulletPrefab = bullet;
            xpGemPrefab = xp;
            coinPrefab = coin;
        }

        public void SetStageLoadouts(StageLoadout[] loadouts)
        {
            stageLoadouts = loadouts;
        }

        public void ApplyStageEnvironment(int stageIndex)
        {
            _activeStageIndex = Mathf.Clamp(stageIndex, 1, 6);
            if (!TryGetStageLoadout(_activeStageIndex, out StageLoadout loadout))
                return;

            Camera mainCam = Camera.main;
            if (loadout.skyboxMaterial != null)
            {
                RenderSettings.skybox = loadout.skyboxMaterial;
                if (mainCam != null) mainCam.clearFlags = CameraClearFlags.Skybox;
            }
            else
            {
                RenderSettings.skybox = null;
                if (mainCam != null) mainCam.clearFlags = CameraClearFlags.SolidColor;
            }

            if (loadout.backdropPrefab != null)
            {
                if (_activeBackdropInstance != null)
                    Destroy(_activeBackdropInstance);

                var existingEnv = FindFirstObjectByType<SpaceEnvironment>();
                if (existingEnv != null && existingEnv.gameObject != _activeBackdropInstance)
                    Destroy(existingEnv.gameObject);

                _activeBackdropInstance = Instantiate(loadout.backdropPrefab);
            }
        }

        private bool TryGetStageLoadout(int stageIndex, out StageLoadout loadout)
        {
            if (stageLoadouts != null && stageLoadouts.Length > 0)
            {
                int idx = Mathf.Clamp(stageIndex - 1, 0, stageLoadouts.Length - 1);
                loadout = stageLoadouts[idx];
                return true;
            }
            loadout = default;
            return false;
        }

        private void Start()
        {
            if (GameLoop.Instance != null)
                GameLoop.Instance.StateChanged += OnStateChanged;
            ApplyStageEnvironment(PlayerProfile.SelectedStage);
        }

        private void OnDestroy()
        {
            if (GameLoop.Instance != null)
                GameLoop.Instance.StateChanged -= OnStateChanged;
        }

        private void OnStateChanged(RunState state)
        {
            if (state == RunState.Running && !_started)
            {
                _started = true;
                ApplyStageEnvironment(PlayerProfile.SelectedStage);
                StartCoroutine(RunWaves());
            }
        }

        private IEnumerator RunWaves()
        {
            float balanceScale = GameLoop.Instance != null ? GameLoop.Instance.GetBalancedEnemyScale() : 1f;
            if (TryGetStageLoadout(_activeStageIndex, out StageLoadout loadout) && loadout.difficultyScale > 0f)
                balanceScale *= loadout.difficultyScale;
            const float boss1BaseHp = 2200f;
            const float boss2BaseHp = 4500f;
            const float boss3BaseHp = 9000f;

            // === PHASE 1 (0:00 - ~1:15): Resource & XP farming -> Boss 1 ===
            GameLoop.Instance?.SetWave(1, 3, false);
            float[] vOffsets = { 0f, -1.8f, 1.8f, -3.4f, 3.4f };
            for (int r = 0; r < 2; r++)
            {
                for (int i = 0; i < vOffsets.Length; i++)
                {
                    yield return WaitWhilePaused();
                    SpawnEnemy(scoutPrefab, EnemyArchetype.Scout, vOffsets[i], 1f * balanceScale);
                    yield return new WaitForSeconds(0.65f);
                }
                yield return new WaitForSeconds(4.0f);
            }

            SpawnEnemy(strikerPrefab, EnemyArchetype.Striker, -2.5f, 1.05f * balanceScale);
            SpawnEnemy(strikerPrefab, EnemyArchetype.Striker, 2.5f, 1.05f * balanceScale);
            yield return new WaitForSeconds(4.5f);

            for (int i = 0; i < 6; i++)
            {
                yield return WaitWhilePaused();
                SpawnEnemy(scoutPrefab, EnemyArchetype.Scout, Random.Range(-4.0f, 4.0f), 1.05f * balanceScale);
                yield return new WaitForSeconds(1.5f);
            }
            yield return new WaitForSeconds(4.0f);

            // Boss 1 (2200 * balanceScale HP)
            yield return SpawnBossAndWait(1, boss1BaseHp * balanceScale, 0.85f, 45f);
            yield return new WaitForSeconds(3.5f); // Resource pickup breathing window

            // === PHASE 2 (~1:15 - ~2:35): Escalating waves -> Boss 2 (2x Boss 1 HP) ===
            GameLoop.Instance?.SetWave(2, 3, false);
            for (int r = 0; r < 2; r++)
            {
                SpawnEnemy(strikerPrefab, EnemyArchetype.Striker, -3.0f, 1.15f * balanceScale);
                SpawnEnemy(strikerPrefab, EnemyArchetype.Striker, 3.0f, 1.15f * balanceScale);
                yield return new WaitForSeconds(2.5f);
                for (int i = 0; i < 4; i++)
                {
                    yield return WaitWhilePaused();
                    SpawnEnemy(scoutPrefab, EnemyArchetype.Scout, Random.Range(-4.2f, 4.2f), 1.15f * balanceScale);
                    yield return new WaitForSeconds(1.2f);
                }
                yield return new WaitForSeconds(4.0f);
            }

            SpawnEnemy(heavyPrefab, EnemyArchetype.Heavy, 0f, 1.15f * balanceScale);
            yield return new WaitForSeconds(5.5f);

            // Boss 2 (4500 * balanceScale HP)
            yield return SpawnBossAndWait(2, boss2BaseHp * balanceScale, 0.98f, 55f);
            yield return new WaitForSeconds(3.5f); // Resource pickup breathing window

            // === PHASE 3 (~2:35 - ~4:00): Heavy waves -> Final Boss 3 (2x Boss 2 HP) ===
            GameLoop.Instance?.SetWave(3, 3, false);
            for (int r = 0; r < 2; r++)
            {
                SpawnEnemy(heavyPrefab, EnemyArchetype.Heavy, -2.6f, 1.25f * balanceScale);
                SpawnEnemy(heavyPrefab, EnemyArchetype.Heavy, 2.6f, 1.25f * balanceScale);
                yield return new WaitForSeconds(2.5f);
                for (int i = 0; i < 4; i++)
                {
                    yield return WaitWhilePaused();
                    SpawnEnemy(strikerPrefab, EnemyArchetype.Striker, Random.Range(-4.0f, 4.0f), 1.25f * balanceScale);
                    yield return new WaitForSeconds(1.4f);
                }
                yield return new WaitForSeconds(4.5f);
            }

            // Boss 3 Final Strongest (9000 * balanceScale HP)
            yield return SpawnBossAndWait(3, boss3BaseHp * balanceScale, 1.15f, 75f);
        }

        private IEnumerator SpawnBossAndWait(int bossTier, float hp, float scale, float maxWaitSeconds)
        {
            yield return WaitWhilePaused();
            SpaceAudio.Instance?.PlayWarning();
            GameLoop.Instance?.SetWave(bossTier, 3, true, bossTier);

            GameObject selectedBossPrefab = bossPrefab;
            if (TryGetStageLoadout(_activeStageIndex, out StageLoadout loadout) && loadout.bossPrefabs != null)
            {
                int bIdx = Mathf.Clamp(bossTier - 1, 0, loadout.bossPrefabs.Length - 1);
                if (loadout.bossPrefabs.Length > 0 && loadout.bossPrefabs[bIdx] != null)
                    selectedBossPrefab = loadout.bossPrefabs[bIdx];
            }

            BossController spawned = null;
            if (selectedBossPrefab != null)
            {
                GameObject bossObj = Instantiate(selectedBossPrefab, new Vector3(0f, 0f, 11.5f), Quaternion.identity);
                spawned = bossObj.GetComponent<BossController>();
                if (spawned != null)
                    spawned.Initialize(enemyBulletPrefab, bossTier, hp, scale);
            }

            float elapsed = 0f;
            while (spawned != null && elapsed < maxWaitSeconds)
            {
                if (GameLoop.Instance == null || (GameLoop.Instance.State != RunState.Running && GameLoop.Instance.State != RunState.LevelUp))
                    yield break;
                if (GameLoop.Instance.State == RunState.Running)
                    elapsed += Time.deltaTime;
                yield return null;
            }

            if (spawned != null && bossTier < 3)
            {
                Destroy(spawned.gameObject);
                GameLoop.Instance?.ClearActiveBoss();
            }
        }

        private IEnumerator WaitWhilePaused()
        {
            while (GameLoop.Instance != null && GameLoop.Instance.State == RunState.LevelUp)
                yield return null;
        }

        private void SpawnEnemy(GameObject prefab, EnemyArchetype type, float x, float hpScale)
        {
            if (GameLoop.Instance == null || GameLoop.Instance.State != RunState.Running)
                return;

            float spawnX = x * GetWidescreenScale();

            GameObject chosenPrefab = prefab;
            if (TryGetStageLoadout(_activeStageIndex, out StageLoadout loadout))
            {
                GameObject[] pool = type switch
                {
                    EnemyArchetype.Scout => loadout.scoutVariants,
                    EnemyArchetype.Striker => loadout.strikerVariants,
                    EnemyArchetype.Heavy => loadout.heavyVariants,
                    _ => null
                };
                if (pool != null && pool.Length > 0)
                {
                    GameObject pick = pool[UnityEngine.Random.Range(0, pool.Length)];
                    if (pick != null) chosenPrefab = pick;
                }
            }

            if (chosenPrefab == null) return;

            GameObject go = Instantiate(chosenPrefab, new Vector3(spawnX, 0f, 10.5f), Quaternion.identity);
            var ctrl = go.GetComponent<EnemyController>();
            if (ctrl != null)
                ctrl.Configure(type, enemyBulletPrefab, xpGemPrefab, coinPrefab, hpScale);
        }

        private static float GetWidescreenScale()
        {
            Camera cam = Camera.main;
            if (cam == null) return 1f;
            Ray r = cam.ViewportPointToRay(new Vector3(0.92f, 0.78f, 0f));
            Plane p = new Plane(Vector3.up, Vector3.zero);
            if (p.Raycast(r, out float d))
            {
                float halfW = Mathf.Abs(r.GetPoint(d).x);
                return Mathf.Clamp(halfW / 4.5f, 1f, 2.5f);
            }
            return 1f;
        }
    }
}
