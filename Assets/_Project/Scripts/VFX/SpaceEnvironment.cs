using System.Collections.Generic;
using SpaceShooter3D.Core;
using UnityEngine;

namespace SpaceShooter3D.VFX
{
    /// <summary>
    /// Animates the scrolling 3D starfield and parallax 2D Space Kit backdrop layers
    /// (planet, nebulae, dust clouds, and drifting asteroids).
    /// </summary>
    public class SpaceEnvironment : MonoBehaviour
    {
        [SerializeField] private int starCount = 130;

        private Transform[] _stars;
        private float[] _starSpeeds;
        private Transform _planetLayer;
        private readonly List<(Transform tr, float speed)> _scrollLayers = new List<(Transform, float)>();
        private readonly List<(Transform tr, float speed, float spin)> _asteroids = new List<(Transform, float, float)>();

        public void RegisterLayers(Transform planetLayer, IEnumerable<(Transform tr, float speed)> scrollLayers, IEnumerable<(Transform tr, float speed, float spin)> asteroids)
        {
            _planetLayer = planetLayer;
            _scrollLayers.Clear();
            if (scrollLayers != null) _scrollLayers.AddRange(scrollLayers);
            _asteroids.Clear();
            if (asteroids != null) _asteroids.AddRange(asteroids);
        }

        private void Start()
        {
            Shader unlitShader = Shader.Find("Universal Render Pipeline/Unlit");
            Material starMat = new Material(unlitShader != null ? unlitShader : Shader.Find("Unlit/Color"));
            starMat.SetColor("_BaseColor", Palette.UiText);

            _stars = new Transform[starCount];
            _starSpeeds = new float[starCount];

            for (int i = 0; i < starCount; i++)
            {
                GameObject s = GameObject.CreatePrimitive(PrimitiveType.Cube);
                s.name = $"Star_{i}";
                s.transform.SetParent(transform);
                Destroy(s.GetComponent<Collider>());

                float depth = Random.Range(-5.5f, -2.0f);
                float scale = Random.Range(0.03f, 0.08f);
                s.transform.position = new Vector3(Random.Range(-9.5f, 9.5f), depth, Random.Range(-12f, 14f));
                s.transform.localScale = new Vector3(scale, scale, scale * 2.8f);

                var r = s.GetComponent<Renderer>();
                r.sharedMaterial = starMat;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                r.receiveShadows = false;

                _stars[i] = s.transform;
                _starSpeeds[i] = Random.Range(2.4f, 6.2f);
            }

            // Auto-discover child layers if spawned from prefab without explicit RegisterLayers
            if (_planetLayer == null)
                _planetLayer = transform.Find("Bg_Planet");

            if (_scrollLayers.Count == 0)
            {
                TryAddLayer("Bg_Nebula_1", 0.35f);
                TryAddLayer("Bg_Nebula_2", 0.55f);
                TryAddLayer("Bg_DustCloud", 0.85f);
            }

            if (_asteroids.Count == 0)
            {
                foreach (Transform child in transform)
                {
                    if (child.name.StartsWith("Bg_Asteroid"))
                    {
                        _asteroids.Add((child, Random.Range(1.1f, 2.2f), Random.Range(-25f, 25f)));
                    }
                }
            }
        }

        private void TryAddLayer(string childName, float speed)
        {
            Transform t = transform.Find(childName);
            if (t != null) _scrollLayers.Add((t, speed));
        }

        private void Update()
        {
            if (_stars != null)
            {
                for (int i = 0; i < _stars.Length; i++)
                {
                    if (_stars[i] == null) continue;
                    Vector3 p = _stars[i].position;
                    p.z -= _starSpeeds[i] * Time.deltaTime;
                    if (p.z < -12f)
                    {
                        p.z = 14f;
                        p.x = Random.Range(-9.5f, 9.5f);
                    }
                    _stars[i].position = p;
                }
            }

            if (_planetLayer != null)
            {
                _planetLayer.Rotate(0f, 0f, 1.4f * Time.deltaTime, Space.Self);
            }

            foreach (var layer in _scrollLayers)
            {
                if (layer.tr == null) continue;
                Vector3 p = layer.tr.position;
                p.z -= layer.speed * Time.deltaTime;
                if (p.z < -16f) p.z = 18f;
                layer.tr.position = p;
            }

            foreach (var ast in _asteroids)
            {
                if (ast.tr == null) continue;
                Vector3 p = ast.tr.position;
                p.z -= ast.speed * Time.deltaTime;
                if (p.z < -13f)
                {
                    p.z = 15f;
                    p.x = Random.Range(-8f, 8f);
                }
                ast.tr.position = p;
                ast.tr.Rotate(0f, 0f, ast.spin * Time.deltaTime, Space.Self);
            }
        }
    }
}
