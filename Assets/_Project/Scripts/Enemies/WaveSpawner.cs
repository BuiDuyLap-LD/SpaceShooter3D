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

        private bool _started;

        public void SetPrefabs(GameObject scout, GameObject striker, GameObject heavy, GameObject boss, GameObject bullet, GameObject xp)
        {
            scoutPrefab = scout;
            strikerPrefab = striker;
            heavyPrefab = heavy;
            bossPrefab = boss;
            enemyBulletPrefab = bullet;
            xpGemPrefab = xp;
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
            // Wave 1: Scouts
            GameLoop.Instance?.SetWave(1, 3, false);
            for (int i = 0; i < 6; i++)
            {
                yield return WaitWhilePaused();
                SpawnEnemy(scoutPrefab, EnemyArchetype.Scout, Random.Range(-4.5f, 4.5f), 1f);
                yield return new WaitForSeconds(1.1f);
            }
            yield return new WaitForSeconds(2.0f);

            // Wave 2: Scouts + Strikers
            GameLoop.Instance?.SetWave(2, 3, false);
            for (int i = 0; i < 7; i++)
            {
                yield return WaitWhilePaused();
                bool isStriker = i % 2 == 1;
                SpawnEnemy(isStriker ? strikerPrefab : scoutPrefab,
                    isStriker ? EnemyArchetype.Striker : EnemyArchetype.Scout,
                    Random.Range(-4.5f, 4.5f), 1.15f);
                yield return new WaitForSeconds(1.0f);
            }
            yield return new WaitForSeconds(2.2f);

            // Wave 3: Heavy + Strikers
            GameLoop.Instance?.SetWave(3, 3, false);
            SpawnEnemy(heavyPrefab, EnemyArchetype.Heavy, -2.5f, 1.2f);
            SpawnEnemy(heavyPrefab, EnemyArchetype.Heavy, 2.5f, 1.2f);
            for (int i = 0; i < 5; i++)
            {
                yield return WaitWhilePaused();
                SpawnEnemy(strikerPrefab, EnemyArchetype.Striker, Random.Range(-4.5f, 4.5f), 1.25f);
                yield return new WaitForSeconds(1.1f);
            }
            yield return new WaitForSeconds(2.5f);

            // Boss Wave
            yield return WaitWhilePaused();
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
                ctrl.Configure(type, enemyBulletPrefab, xpGemPrefab, hpScale);
        }
    }
}
