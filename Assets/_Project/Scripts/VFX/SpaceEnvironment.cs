using System.Collections.Generic;
using SpaceShooter3D.Core;
using UnityEngine;

namespace SpaceShooter3D.VFX
{
    /// <summary>
    /// Renders a complete 3D space stage backdrop: scrolling starfield,
    /// rotating distant planet, and drifting background asteroid silhouettes.
    /// </summary>
    public class SpaceEnvironment : MonoBehaviour
    {
        [SerializeField] private int starCount = 130;
        [SerializeField] private int asteroidCount = 10;

        private Transform[] _stars;
        private float[] _starSpeeds;
        private Transform _planet;
        private readonly List<(Transform tr, float speed, Vector3 rotAxis)> _asteroids = new List<(Transform, float, Vector3)>();

        private void Start()
        {
            Shader unlitShader = Shader.Find("Universal Render Pipeline/Unlit");
            Shader litShader = Shader.Find("Universal Render Pipeline/Lit");

            // 1. Scrolling starfield
            _stars = new Transform[starCount];
            _starSpeeds = new float[starCount];
            Material starMat = new Material(unlitShader != null ? unlitShader : Shader.Find("Unlit/Color"));
            starMat.SetColor("_BaseColor", Palette.UiText);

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

            // 2. Distant rotating planet at bottom-horizon
            GameObject planetObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            planetObj.name = "DistantPlanet";
            planetObj.transform.SetParent(transform);
            Destroy(planetObj.GetComponent<Collider>());
            planetObj.transform.position = new Vector3(3.8f, -9.5f, -6.5f);
            planetObj.transform.localScale = Vector3.one * 11.5f;
            Material planetMat = new Material(litShader != null ? litShader : Shader.Find("Standard"));
            planetMat.SetColor("_BaseColor", new Color(0.11f, 0.22f, 0.38f, 1f));
            planetMat.SetFloat("_Smoothness", 0.35f);
            planetObj.GetComponent<Renderer>().sharedMaterial = planetMat;
            _planet = planetObj.transform;

            // 3. Deep-background drifting asteroids (non-colliding atmosphere)
            Material rockMat = new Material(litShader != null ? litShader : Shader.Find("Standard"));
            rockMat.SetColor("_BaseColor", Palette.HullSecondary);
            for (int i = 0; i < asteroidCount; i++)
            {
                GameObject ast = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                ast.name = $"BgAsteroid_{i}";
                ast.transform.SetParent(transform);
                Destroy(ast.GetComponent<Collider>());
                ast.transform.position = new Vector3(Random.Range(-8f, 8f), Random.Range(-5.5f, -3.0f), Random.Range(-11f, 14f));
                ast.transform.localScale = new Vector3(Random.Range(0.35f, 0.85f), Random.Range(0.3f, 0.7f), Random.Range(0.35f, 0.85f));
                ast.GetComponent<Renderer>().sharedMaterial = rockMat;
                _asteroids.Add((ast.transform, Random.Range(1.2f, 2.8f), Random.onUnitSphere * 35f));
            }
        }

        private void Update()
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

            if (_planet != null)
            {
                _planet.Rotate(0f, 3.5f * Time.deltaTime, 0f, Space.World);
            }

            foreach (var item in _asteroids)
            {
                if (item.tr == null) continue;
                Vector3 p = item.tr.position;
                p.z -= item.speed * Time.deltaTime;
                if (p.z < -12f)
                {
                    p.z = 14f;
                    p.x = Random.Range(-8f, 8f);
                }
                item.tr.position = p;
                item.tr.Rotate(item.rotAxis * Time.deltaTime);
            }
        }
    }
}
