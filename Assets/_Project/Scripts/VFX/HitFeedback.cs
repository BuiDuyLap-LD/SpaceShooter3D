using System.Collections;
using SpaceShooter3D.Combat;
using SpaceShooter3D.Core;
using UnityEngine;

namespace SpaceShooter3D.VFX
{
    /// <summary>
    /// Visual & audio feedback when a HealthComponent takes damage:
    /// MaterialPropertyBlock hit flash, floating damage numbers, and camera shake for player hits.
    /// </summary>
    [RequireComponent(typeof(HealthComponent))]
    public class HitFeedback : MonoBehaviour
    {
        [SerializeField] private bool isPlayer;
        [SerializeField] private bool isBoss;

        private HealthComponent _health;
        private Renderer[] _renderers;
        private MaterialPropertyBlock _mpb;
        private Coroutine _flashRoutine;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
        private static Vector3 _camOriginPos;
        private static bool _hasCamOrigin;
        private static float _shakeRemaining;

        public void RefreshRenderers()
        {
            _renderers = GetComponentsInChildren<Renderer>(true);
        }

        private void Awake()
        {
            _health = GetComponent<HealthComponent>();
            isPlayer = isPlayer || CompareTag("Player");
            _renderers = GetComponentsInChildren<Renderer>(true);
            _mpb = new MaterialPropertyBlock();

            _health.DamagedAmount += OnDamagedAmount;
        }

        private void OnDestroy()
        {
            if (_health != null)
                _health.DamagedAmount -= OnDamagedAmount;
        }

        private void OnDamagedAmount(float amount)
        {
            if (isPlayer)
            {
                FloatingTextVfx.Spawn(transform.position, $"-{Mathf.CeilToInt(amount)}", Palette.EnemyPrimary, 6.2f, 0.7f);
                SpaceAudio.Instance?.PlayHit();
                TriggerCameraShake(0.14f);
            }
            else
            {
                Color dmgColor = isBoss ? Palette.GoldAccent : Palette.UiText;
                FloatingTextVfx.Spawn(transform.position, $"{Mathf.CeilToInt(amount)}", dmgColor, isBoss ? 6.0f : 4.8f, 0.52f);
            }

            if (_flashRoutine != null) StopCoroutine(_flashRoutine);
            _flashRoutine = StartCoroutine(FlashRoutine());
        }

        private IEnumerator FlashRoutine()
        {
            Color flashColor = isPlayer ? Palette.EnemyPrimary : Color.white;
            ApplyFlash(flashColor, true);
            yield return new WaitForSeconds(0.075f);
            ApplyFlash(Color.white, false);
            _flashRoutine = null;
        }

        private void ApplyFlash(Color color, bool active)
        {
            if (_renderers == null) return;
            foreach (var r in _renderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(_mpb);
                if (active)
                {
                    _mpb.SetColor(BaseColorId, color);
                    _mpb.SetColor(EmissionColorId, color * 1.4f);
                }
                else
                {
                    _mpb.Clear();
                }
                r.SetPropertyBlock(_mpb);
            }
        }

        private static void TriggerCameraShake(float duration)
        {
            if (Camera.main == null) return;
            if (!_hasCamOrigin)
            {
                _camOriginPos = Camera.main.transform.position;
                _hasCamOrigin = true;
            }
            _shakeRemaining = Mathf.Max(_shakeRemaining, duration);
        }

        private void LateUpdate()
        {
            if (!isPlayer || Camera.main == null || !_hasCamOrigin) return;
            if (_shakeRemaining > 0f)
            {
                _shakeRemaining -= Time.deltaTime;
                Vector3 offset = Random.insideUnitSphere * 0.18f;
                offset.y = 0f;
                Camera.main.transform.position = _camOriginPos + offset;
            }
            else if (Camera.main.transform.position != _camOriginPos)
            {
                Camera.main.transform.position = _camOriginPos;
            }
        }
    }
}
