using SpaceShooter3D.Core;
using TMPro;
using UnityEngine;

namespace SpaceShooter3D.VFX
{
    /// <summary>
    /// Lightweight world-space floating combat text (damage numbers, coin pickups, player hits).
    /// </summary>
    public class FloatingTextVfx : MonoBehaviour
    {
        private TextMeshPro _tmp;
        private Vector3 _velocity;
        private float _age;
        private float _lifetime;
        private Color _baseColor;

        public static void Spawn(Vector3 worldPos, string text, Color color, float fontSize = 5.5f, float lifetime = 0.65f)
        {
            GameObject go = new GameObject("VFX_FloatingText");
            Vector3 jitter = new Vector3(Random.Range(-0.35f, 0.35f), 0.6f, Random.Range(-0.2f, 0.2f));
            go.transform.position = worldPos + jitter;

            if (Camera.main != null)
                go.transform.rotation = Camera.main.transform.rotation;

            var comp = go.AddComponent<FloatingTextVfx>();
            comp.Init(text, color, fontSize, lifetime);
        }

        private void Init(string text, Color color, float fontSize, float lifetime)
        {
            _baseColor = color;
            _lifetime = lifetime;
            _velocity = new Vector3(Random.Range(-0.4f, 0.4f), 0.5f, 1.8f);

            _tmp = gameObject.AddComponent<TextMeshPro>();
            _tmp.text = text;
            _tmp.fontSize = fontSize;
            _tmp.color = color;
            _tmp.alignment = TextAlignmentOptions.Center;
            _tmp.fontStyle = FontStyles.Bold;
            _tmp.textWrappingMode = TextWrappingModes.NoWrap;
            _tmp.sortingOrder = 50;
        }

        private void Update()
        {
            _age += Time.unscaledDeltaTime;
            float t = _age / Mathf.Max(0.01f, _lifetime);
            if (t >= 1f)
            {
                Destroy(gameObject);
                return;
            }

            transform.position += _velocity * Time.unscaledDeltaTime;
            _velocity *= 0.96f;

            // Punch scale at start, then settle
            float scale = t < 0.18f ? Mathf.Lerp(0.6f, 1.25f, t / 0.18f) : Mathf.Lerp(1.25f, 0.95f, (t - 0.18f) / 0.82f);
            transform.localScale = Vector3.one * scale;

            Color c = _baseColor;
            c.a = t > 0.55f ? Mathf.Lerp(1f, 0f, (t - 0.55f) / 0.45f) : 1f;
            _tmp.color = c;
        }
    }
}
