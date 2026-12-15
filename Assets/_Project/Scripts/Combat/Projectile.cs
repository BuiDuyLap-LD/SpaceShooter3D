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
        private Vector3 _baseScale;
        private bool _hasBaseScale;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        public bool IsPlayerOwned => _isPlayerOwned;

        private void Awake()
        {
            _baseScale = transform.localScale;
            _hasBaseScale = true;
        }

        public void Initialize(Vector3 velocity, float damage, bool isPlayerOwned, float lifetime = 4f)
        {
            _velocity = velocity;
            _damage = damage;
            _isPlayerOwned = isPlayerOwned;
            _lifeTimer = lifetime;
        }

        public void SetVisualStyle(Color hdrColor, float scaleMultiplier)
        {
            if (!_hasBaseScale)
            {
                _baseScale = transform.localScale;
                _hasBaseScale = true;
            }

            float s = Mathf.Clamp(scaleMultiplier, 0.5f, 2.5f);
            transform.localScale = new Vector3(_baseScale.x * s, _baseScale.y * s, _baseScale.z * Mathf.Lerp(1f, s, 0.7f));

            var mpb = new MaterialPropertyBlock();
            var renderers = GetComponentsInChildren<Renderer>(true);
            foreach (var r in renderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(mpb);
                mpb.SetColor(BaseColorId, hdrColor);
                mpb.SetColor(ColorId, hdrColor);
                mpb.SetColor(EmissionColorId, hdrColor);
                r.SetPropertyBlock(mpb);
            }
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
