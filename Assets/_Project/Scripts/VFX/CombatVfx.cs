using System.Collections;
using SpaceShooter3D.Core;
using UnityEngine;

namespace SpaceShooter3D.VFX
{
    /// <summary>
    /// Spawns lightweight 3D particle explosions and expanding EMP shockwaves.
    /// </summary>
    public static class CombatVfx
    {
        private static Material _sharedGlowMat;

        private static Material GetGlowMat()
        {
            if (_sharedGlowMat != null) return _sharedGlowMat;
            Shader s = Shader.Find("Universal Render Pipeline/Unlit");
            _sharedGlowMat = new Material(s != null ? s : Shader.Find("Unlit/Color"));
            return _sharedGlowMat;
        }

        public static void SpawnExplosion(Vector3 pos, Color color, float scale = 1f)
        {
            GameObject go = new GameObject("VFX_Explosion");
            go.transform.position = pos;

            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.duration = 0.45f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.22f, 0.48f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(3f * scale, 9f * scale);
            main.startSize = new ParticleSystem.MinMaxCurve(0.18f * scale, 0.45f * scale);
            main.startColor = color;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)(14 * Mathf.Clamp(scale, 1f, 3f))) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.2f * scale;

            var rend = go.GetComponent<ParticleSystemRenderer>();
            rend.sharedMaterial = GetGlowMat();
            rend.material.SetColor("_BaseColor", color);

            ps.Play();
            Object.Destroy(go, 1.2f);
        }

        public static void SpawnEmpRing(Vector3 center, MonoBehaviour runner)
        {
            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ring.name = "VFX_EmpRing";
            Object.Destroy(ring.GetComponent<Collider>());
            ring.transform.position = center;
            ring.transform.localScale = new Vector3(0.5f, 0.04f, 0.5f);

            var r = ring.GetComponent<Renderer>();
            Shader s = Shader.Find("Universal Render Pipeline/Unlit");
            Material mat = new Material(s != null ? s : Shader.Find("Unlit/Color"));
            mat.SetColor("_BaseColor", Palette.PlayerLaser);
            r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            if (runner != null)
                runner.StartCoroutine(AnimateRing(ring.transform, mat));
            else
                Object.Destroy(ring, 0.4f);
        }

        private static IEnumerator AnimateRing(Transform tr, Material mat)
        {
            float t = 0f;
            const float dur = 0.42f;
            while (t < dur && tr != null)
            {
                t += Time.deltaTime;
                float p = t / dur;
                float size = Mathf.Lerp(0.8f, 18f, p);
                tr.localScale = new Vector3(size, 0.03f, size);
                Color c = Palette.PlayerLaser;
                c.a = 1f - p;
                mat.SetColor("_BaseColor", c);
                yield return null;
            }
            if (tr != null) Object.Destroy(tr.gameObject);
        }
    }
}
