using SpaceShooter3D.Core;
using SpaceShooter3D.VFX;
using UnityEngine;

namespace SpaceShooter3D.Progression
{
    /// <summary>
    /// Spinning gold coin dropped by enemies: pops outward on spawn,
    /// magnetizes smoothly to the player, and bursts with gold sparkles on pickup.
    /// </summary>
    public class CoinPickup : MonoBehaviour
    {
        [SerializeField] private int coinValue = 25;
        [SerializeField] private float driftSpeed = 2.0f;
        [SerializeField] private float magnetRadius = 4.2f;
        [SerializeField] private float magnetMaxSpeed = 16f;

        private Transform _player;
        private Vector3 _popVelocity;
        private float _popTimer = 0.35f;
        private float _currentPullSpeed = 6f;

        private void Start()
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) _player = p.transform;

            _popVelocity = new Vector3(Random.Range(-2.6f, 2.6f), 0f, Random.Range(0.5f, 2.4f));
        }

        private void Update()
        {
            transform.Rotate(0f, 240f * Time.deltaTime, 0f, Space.World);
            float bob = Mathf.Sin(Time.time * 6f) * 0.08f;

            if (_popTimer > 0f)
            {
                _popTimer -= Time.deltaTime;
                transform.position += _popVelocity * Time.deltaTime;
                _popVelocity = Vector3.Lerp(_popVelocity, Vector3.zero, 6f * Time.deltaTime);
            }

            if (_player != null)
            {
                float effectiveMagnet = magnetRadius * PlayerProfile.GetMagnetRangeMultiplier();
                float dist = Vector3.Distance(transform.position, _player.position);
                if (dist <= effectiveMagnet)
                {
                    _currentPullSpeed = Mathf.MoveTowards(_currentPullSpeed, magnetMaxSpeed, 28f * Time.deltaTime);
                    Vector3 next = Vector3.MoveTowards(transform.position, _player.position, _currentPullSpeed * Time.deltaTime);
                    next.y = bob;
                    transform.position = next;

                    if (dist < 0.7f)
                    {
                        GameLoop.Instance?.AddScore(coinValue);
                        GameLoop.Instance?.AddMatchCoins(coinValue);
                        SpaceAudio.Instance?.PlayPickup();
                        CombatVfx.SpawnExplosion(transform.position, Palette.GoldAccent, 0.55f);
                        FloatingTextVfx.Spawn(transform.position, $"+{coinValue}", Palette.GoldAccent, 4.8f, 0.55f);
                        Destroy(gameObject);
                    }
                    return;
                }
            }

            Vector3 pos = transform.position + Vector3.back * (driftSpeed * Time.deltaTime);
            pos.y = bob;
            transform.position = pos;

            if (transform.position.z < -12f)
                Destroy(gameObject);
        }
    }
}
