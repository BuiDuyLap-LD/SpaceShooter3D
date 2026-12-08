using SpaceShooter3D.Core;
using UnityEngine;

namespace SpaceShooter3D.Progression
{
    /// <summary>
    /// Spinning gold coin dropped by enemies; magnetizes to player and awards score/gold.
    /// </summary>
    public class CoinPickup : MonoBehaviour
    {
        [SerializeField] private int coinValue = 25;
        [SerializeField] private float driftSpeed = 2.0f;
        [SerializeField] private float magnetRadius = 3.5f;
        [SerializeField] private float magnetSpeed = 12f;

        private Transform _player;

        private void Start()
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) _player = p.transform;
        }

        private void Update()
        {
            transform.Rotate(0f, 180f * Time.deltaTime, 0f, Space.World);

            if (_player != null)
            {
                float dist = Vector3.Distance(transform.position, _player.position);
                if (dist <= magnetRadius)
                {
                    transform.position = Vector3.MoveTowards(transform.position, _player.position, magnetSpeed * Time.deltaTime);
                    if (dist < 0.65f)
                    {
                        GameLoop.Instance?.AddScore(coinValue);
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
