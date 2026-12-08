using SpaceShooter3D.Core;
using UnityEngine;

namespace SpaceShooter3D.VFX
{
    /// <summary>
    /// Renders a scrolling 3D starfield and slowly rotating distant planet backdrop.
    /// </summary>
    public class SpaceBackdrop : MonoBehaviour
    {
        [SerializeField] private int starCount = 120;
        [SerializeField] private float scrollSpeed = 4.5f;

        private Transform[] _stars;
        private float[] _speeds;

        private void Start()
        {
            _stars = new Transform[starCount];
            _speeds = new float[starCount];

            Shader unlitShader = Shader.Find("Universal Render Pipeline/Unlit");
            Material starMat = new Material(unlitShader != null ? unlitShader : Shader.Find("Unlit/Color"));
            starMat.color = Palette.UiText;

            for (int i = 0; i < starCount; i++)
            {
                GameObject s = GameObject.CreatePrimitive(PrimitiveType.Cube);
                s.name = $"Star_{i}";
                s.transform.SetParent(transform);
                Destroy(s.GetComponent<Collider>());

                float depth = Random.Range(-3.5f, -1.2f);
                float scale = Random.Range(0.03f, 0.09f);
                s.transform.position = new Vector3(Random.Range(-8.5f, 8.5f), depth, Random.Range(-11f, 13f));
                s.transform.localScale = new Vector3(scale, scale, scale * 2.5f);

                var r = s.GetComponent<Renderer>();
                r.sharedMaterial = starMat;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                r.receiveShadows = false;

                _stars[i] = s.transform;
                _speeds[i] = scrollSpeed * Random.Range(0.45f, 1.35f);
            }
        }

        private void Update()
        {
            for (int i = 0; i < _stars.Length; i++)
            {
                if (_stars[i] == null) continue;
                Vector3 p = _stars[i].position;
                p.z -= _speeds[i] * Time.deltaTime;
                if (p.z < -11f)
                {
                    p.z = 13f;
                    p.x = Random.Range(-8.5f, 8.5f);
                }
                _stars[i].position = p;
            }
        }
    }
}
