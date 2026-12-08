using UnityEngine;

namespace SpaceShooter3D.Combat
{
    /// <summary>
    /// Moves a projectile on the XZ playfield and applies damage on trigger hit.
    /// </summary>
    public class Projectile : MonoBehaviour
    {
        private Vector3 _velocity;
        private float _damage;
        private bool _isPlayerOwned;
        private float _lifeTimer;

        public bool IsPlayerOwned => _isPlayerOwned;

        public void Initialize(Vector3 velocity, float damage, bool isPlayerOwned, float lifetime = 4f)
        {
            _velocity = velocity;
            _damage = damage;
            _isPlayerOwned = isPlayerOwned;
            _lifeTimer = lifetime;
        }

        private void Update()
        {
            transform.position += _velocity * Time.deltaTime;
            _lifeTimer -= Time.deltaTime;

            if (_lifeTimer <= 0f || Mathf.Abs(transform.position.x) > 10f || Mathf.Abs(transform.position.z) > 14f)
            {
                Destroy(gameObject);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_isPlayerOwned)
            {
                if (other.CompareTag("Player")) return;
                var hp = other.GetComponentInParent<HealthComponent>();
                if (hp != null && !hp.IsDead)
                {
                    hp.TakeDamage(_damage);
                    Destroy(gameObject);
                }
            }
            else
            {
                if (!other.CompareTag("Player")) return;
                var hp = other.GetComponentInParent<HealthComponent>();
                if (hp != null && !hp.IsDead)
                {
                    hp.TakeDamage(_damage);
                    Destroy(gameObject);
                }
            }
        }
    }
}
