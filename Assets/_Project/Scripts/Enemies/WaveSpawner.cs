using System.Collections;
using SpaceShooter3D.Core;
using UnityEngine;

namespace SpaceShooter3D.Enemies
{
    /// <summary>
    /// Spawns escalating enemy waves and finishes with the Invasion Mothership boss.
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

        private bool _started;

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

        private void Start()
        {
            if (GameLoop.Instance != null)
                GameLoop.Instance.StateChanged += OnStateChanged;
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
                StartCoroutine(RunWaves());
            }
        }

        private IEnumerator RunWaves()
        {
            // Wave 1: V-formation & line Scouts
            GameLoop.Instance?.SetWave(1, 3, false);
            float[] vOffsets = { 0f, -1.6f, 1.6f, -3.2f, 3.2f };
            for (int i = 0; i < vOffsets.Length; i++)
            {
                yield return WaitWhilePaused();
                SpawnEnemy(scoutPrefab, EnemyArchetype.Scout, vOffsets[i], 1f);
                yield return new WaitForSeconds(0.45f);
            }
            yield return new WaitForSeconds(2.5f);

            // Wave 2: Twin Strikers + Scout flankers
            GameLoop.Instance?.SetWave(2, 3, false);
            SpawnEnemy(strikerPrefab, EnemyArchetype.Striker, -2.8f, 1.1f);
            SpawnEnemy(strikerPrefab, EnemyArchetype.Striker, 2.8f, 1.1f);
            yield return new WaitForSeconds(1.2f);
            for (int i = 0; i < 4; i++)
            {
                yield return WaitWhilePaused();
                SpawnEnemy(scoutPrefab, EnemyArchetype.Scout, Random.Range(-4.2f, 4.2f), 1.15f);
                yield return new WaitForSeconds(0.85f);
            }
            yield return new WaitForSeconds(2.4f);

            // Wave 3: Heavy Cruisers + Striker Escort
            GameLoop.Instance?.SetWave(3, 3, false);
            SpawnEnemy(heavyPrefab, EnemyArchetype.Heavy, -2.5f, 1.2f);
            SpawnEnemy(heavyPrefab, EnemyArchetype.Heavy, 2.5f, 1.2f);
            yield return new WaitForSeconds(1.4f);
            for (int i = 0; i < 4; i++)
            {
                yield return WaitWhilePaused();
                SpawnEnemy(strikerPrefab, EnemyArchetype.Striker, Random.Range(-4.0f, 4.0f), 1.25f);
                yield return new WaitForSeconds(1.0f);
            }
            yield return new WaitForSeconds(2.8f);

            // Boss Warning & Spawn
            yield return WaitWhilePaused();
            SpaceAudio.Instance?.PlayWarning();
            GameLoop.Instance?.SetWave(3, 3, true);
            if (bossPrefab != null)
            {
                GameObject bossObj = Instantiate(bossPrefab, new Vector3(0f, 0f, 11.5f), Quaternion.identity);
                var boss = bossObj.GetComponent<BossController>();
                if (boss != null)
                    boss.Initialize(enemyBulletPrefab);
            }
        }

        private IEnumerator WaitWhilePaused()
        {
            while (GameLoop.Instance != null && GameLoop.Instance.State == RunState.LevelUp)
                yield return null;
        }

        private void SpawnEnemy(GameObject prefab, EnemyArchetype type, float x, float hpScale)
        {
            if (prefab == null || GameLoop.Instance == null || GameLoop.Instance.State != RunState.Running)
                return;

            GameObject go = Instantiate(prefab, new Vector3(x, 0f, 10.5f), Quaternion.identity);
            var ctrl = go.GetComponent<EnemyController>();
            if (ctrl != null)
                ctrl.Configure(type, enemyBulletPrefab, xpGemPrefab, coinPrefab, hpScale);
        }
    }
}
