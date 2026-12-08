using SpaceShooter3D.Core;
using UnityEngine;

namespace SpaceShooter3D.Progression
{
    /// <summary>
    /// Emerald XP crystal dropped by enemies; drifts down and magnetizes to the player.
    /// </summary>
    public class XpGem : MonoBehaviour
    {
        [SerializeField] private int xpValue = 1;
        [SerializeField] private float driftSpeed = 2.2f;
        [SerializeField] private float magnetRadius = 3.8f;
        [SerializeField] private float magnetSpeed = 12f;

        private Transform _player;

        public void SetValue(int value) => xpValue = value;

        private void Start()
        {
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) _player = playerObj.transform;
        }

        private void Update()
        {
            transform.Rotate(0f, 120f * Time.deltaTime, 0f, Space.World);

            if (_player != null)
            {
                float dist = Vector3.Distance(transform.position, _player.position);
                if (dist <= magnetRadius)
                {
                    transform.position = Vector3.MoveTowards(transform.position, _player.position, magnetSpeed * Time.deltaTime);
                    if (dist < 0.65f)
                    {
                        GameLoop.Instance?.AddXp(xpValue);
                        GameLoop.Instance?.AddScore(10);
                        SpaceAudio.Instance?.PlayPickup();
                        Destroy(gameObject);
                    }
                    return;
                }
            }

            transform.position += Vector3.back * (driftSpeed * Time.deltaTime);
            if (transform.position.z < -12f)
                Destroy(gameObject);
        }
    }
}
