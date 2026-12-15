using System.Collections;
using SpaceShooter3D.Core;
using UnityEngine;

namespace SpaceShooter3D.VFX
{
    /// <summary>
    /// Spawns 4-layer 3D URP particle explosions (core flash, fireball plume,
    /// stretched plasma sparks, shockwave ring, debris shards + subtle camera shake).
    /// </summary>
    public static class CombatVfx
    {
        private static Texture2D _softCircleTex;
        private static Texture2D _hollowRingTex;
        private static Material _additiveParticleMat;
        private static Material _ringParticleMat;
        private static Material _opaqueDebrisMat;

        private static Texture2D GetSoftCircleTexture()
        {
            if (_softCircleTex != null) return _softCircleTex;
            const int size = 64;
            _softCircleTex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            float half = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - half) / half;
                    float dy = (y - half) / half;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1f - d);
                    a = a * a * (3f - 2f * a); // smooth radial falloff
                    _softCircleTex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            _softCircleTex.Apply();
            return _softCircleTex;
        }

        private static Texture2D GetHollowRingTexture()
        {
            if (_hollowRingTex != null) return _hollowRingTex;
            const int size = 64;
            _hollowRingTex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            float half = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - half) / half;
                    float dy = (y - half) / half;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float diff = d - 0.80f;
                    float a = Mathf.Exp(-(diff * diff) / 0.012f) * (d < 1f ? 1f : 0f);
                    _hollowRingTex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            _hollowRingTex.Apply();
            return _hollowRingTex;
        }

        private static Material CreateAdditiveParticleMat(Texture2D tex)
        {
            Shader s = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (s == null) s = Shader.Find("Particles/Standard Unlit");
            if (s == null) s = Shader.Find("Universal Render Pipeline/Unlit");

            var mat = new Material(s);
            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
            if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", tex);
            if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1f);
            if (mat.HasProperty("_Blend")) mat.SetFloat("_Blend", 1f);
            if (mat.HasProperty("_SrcBlend")) mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            if (mat.HasProperty("_DstBlend")) mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.One);
            if (mat.HasProperty("_ZWrite")) mat.SetFloat("_ZWrite", 0f);
            if (mat.HasProperty("_Cull")) mat.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Off);
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.renderQueue = 3000;
            return mat;
        }

        private static Material GetAdditiveParticleMat()
        {
            if (_additiveParticleMat != null) return _additiveParticleMat;
            _additiveParticleMat = Resources.Load<Material>("VFX/M_Vfx_SoftCircle");
            if (_additiveParticleMat == null)
                _additiveParticleMat = CreateAdditiveParticleMat(GetSoftCircleTexture());
            return _additiveParticleMat;
        }

        private static Material GetRingParticleMat()
        {
            if (_ringParticleMat != null) return _ringParticleMat;
            _ringParticleMat = Resources.Load<Material>("VFX/M_Vfx_HollowRing");
            if (_ringParticleMat == null)
                _ringParticleMat = CreateAdditiveParticleMat(GetHollowRingTexture());
            return _ringParticleMat;
        }

        private static Material GetDebrisMat()
        {
            if (_opaqueDebrisMat != null) return _opaqueDebrisMat;
            _opaqueDebrisMat = Resources.Load<Material>("VFX/M_Vfx_Debris");
            if (_opaqueDebrisMat != null) return _opaqueDebrisMat;
            Shader s = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (s == null) s = Shader.Find("Universal Render Pipeline/Unlit");
            _opaqueDebrisMat = new Material(s);
            if (_opaqueDebrisMat.HasProperty("_BaseColor"))
                _opaqueDebrisMat.SetColor("_BaseColor", Palette.HullSecondary);
            return _opaqueDebrisMat;
        }

        public static void SpawnExplosion(Vector3 pos, Color color, float scale = 1f)
        {
            GameObject root = new GameObject("VFX_Explosion");
            root.transform.position = pos;

            // Layer 1 & 2: Core Flash + Fireball Plume
            CreateFireballLayer(root.transform, color, scale);

            // Layer 3: High-velocity Stretched Plasma Sparks
            CreateSparksLayer(root.transform, color, scale);

            // Layer 4a: Expanding Shockwave Ring (for ship/boss kills)
            if (scale >= 0.9f)
                CreateShockwaveRing(pos, color, scale);

            // Layer 4b: 3D Debris Shards (for Heavy & Boss)
            if (scale >= 1.4f)
                CreateDebrisLayer(root.transform, color, scale);

            // Subtle Camera Shake for Heavy & Boss explosions
            if (scale >= 1.4f)
                TriggerCameraShake(scale >= 2.2f ? 0.20f : 0.09f, scale >= 2.2f ? 0.18f : 0.07f);

            Object.Destroy(root, 1.5f);
        }

        private static void CreateFireballLayer(Transform parent, Color color, float scale)
        {
            GameObject go = new GameObject("Fireball");
            go.transform.SetParent(parent, false);

            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.duration = 0.5f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.22f, 0.45f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.8f * scale, 3.2f * scale);
            main.startSize = new ParticleSystem.MinMaxCurve(0.65f * scale, 1.35f * scale);
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            int count = Mathf.Clamp(Mathf.RoundToInt(8 * scale), 5, 22);
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.22f * scale;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[]
                {
                    new GradientColorKey(Color.white, 0f),
                    new GradientColorKey(Palette.GoldAccent, 0.22f),
                    new GradientColorKey(color, 0.55f),
                    new GradientColorKey(color * 0.4f, 1f)
                },
                new[]
                {
                    new GradientAlphaKey(1f, 0f),
                    new GradientAlphaKey(0.95f, 0.25f),
                    new GradientAlphaKey(0f, 1f)
                });
            col.color = grad;

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            AnimationCurve curve = new AnimationCurve(
                new Keyframe(0f, 0.35f),
                new Keyframe(0.22f, 1.15f),
                new Keyframe(1f, 0.05f));
            sol.size = new ParticleSystem.MinMaxCurve(1f, curve);

            var rend = go.GetComponent<ParticleSystemRenderer>();
            rend.sharedMaterial = GetAdditiveParticleMat();
            rend.renderMode = ParticleSystemRenderMode.Billboard;

            ps.Play();
        }

        private static void CreateSparksLayer(Transform parent, Color color, float scale)
        {
            GameObject go = new GameObject("Sparks");
            go.transform.SetParent(parent, false);

            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.duration = 0.4f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.18f, 0.38f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(8f * scale, 16f * scale);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f * scale, 0.11f * scale);
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            int count = Mathf.Clamp(Mathf.RoundToInt(14 * scale), 8, 32);
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.12f * scale;

            var limit = ps.limitVelocityOverLifetime;
            limit.enabled = true;
            limit.dampen = 0.14f;
            limit.limit = 1.5f;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[]
                {
                    new GradientColorKey(Color.white, 0f),
                    new GradientColorKey(Palette.GoldAccent, 0.35f),
                    new GradientColorKey(color, 1f)
                },
                new[]
                {
                    new GradientAlphaKey(1f, 0f),
                    new GradientAlphaKey(0f, 1f)
                });
            col.color = grad;

            var rend = go.GetComponent<ParticleSystemRenderer>();
            rend.sharedMaterial = GetAdditiveParticleMat();
            rend.renderMode = ParticleSystemRenderMode.Stretch;
            rend.lengthScale = 2.6f;
            rend.velocityScale = 0.08f;

            ps.Play();
        }

        private static void CreateDebrisLayer(Transform parent, Color color, float scale)
        {
            GameObject go = new GameObject("Debris");
            go.transform.SetParent(parent, false);

            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.duration = 0.6f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.65f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(4f * scale, 9f * scale);
            main.startSize = new ParticleSystem.MinMaxCurve(0.14f * scale, 0.26f * scale);
            main.startRotation3D = true;
            main.startColor = Color.Lerp(Palette.HullPrimary, color, 0.35f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var rot = ps.rotationOverLifetime;
            rot.enabled = true;
            rot.separateAxes = true;
            rot.x = new ParticleSystem.MinMaxCurve(-6f, 6f);
            rot.y = new ParticleSystem.MinMaxCurve(-6f, 6f);
            rot.z = new ParticleSystem.MinMaxCurve(-6f, 6f);

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            int count = Mathf.Clamp(Mathf.RoundToInt(5 * scale), 5, 14);
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.25f * scale;

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

            var rend = go.GetComponent<ParticleSystemRenderer>();
            rend.sharedMaterial = GetDebrisMat();
            rend.renderMode = ParticleSystemRenderMode.Mesh;
            rend.mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");

            ps.Play();
        }

        private static void CreateShockwaveRing(Vector3 pos, Color color, float scale)
        {
            SpawnRingParticle(pos, color, 0.30f, 0.5f * scale, 3.8f * scale);
        }

        private static void SpawnRingParticle(Vector3 pos, Color color, float duration, float startSize, float endSize)
        {
            GameObject go = new GameObject("VFX_ShockwaveRing");
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.duration = duration;
            main.loop = false;
            main.startLifetime = duration;
            main.startSpeed = 0f;
            main.startSize = endSize;
            main.startColor = color;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 1) });

            var shape = ps.shape;
            shape.enabled = false;

            float ratio = Mathf.Clamp01(startSize / Mathf.Max(0.01f, endSize));
            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
                new Keyframe(0f, ratio),
                new Keyframe(0.55f, 0.88f),
                new Keyframe(1f, 1f)));

            var col = ps.colorOverLifetime;
            col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(color, 0.35f), new GradientColorKey(color, 1f) },
                new[] { new GradientAlphaKey(0.95f, 0f), new GradientAlphaKey(0.55f, 0.45f), new GradientAlphaKey(0f, 1f) });
            col.color = grad;

            var rend = go.GetComponent<ParticleSystemRenderer>();
            rend.sharedMaterial = GetRingParticleMat();
            rend.renderMode = ParticleSystemRenderMode.Billboard;

            ps.Play();
            Object.Destroy(go, duration + 0.25f);
        }

        private static void TriggerCameraShake(float duration, float magnitude)
        {
            Camera cam = Camera.main;
            if (cam == null) return;
            var shaker = cam.GetComponent<CameraShakeHost>();
            if (shaker == null) shaker = cam.gameObject.AddComponent<CameraShakeHost>();
            shaker.Shake(duration, magnitude);
        }

        public static void SpawnEmpRing(Vector3 center, MonoBehaviour runner)
        {
            SpawnRingParticle(center, Palette.PlayerLaser, 0.42f, 0.8f, 18f);
        }

        private sealed class CameraShakeHost : MonoBehaviour
        {
            private Vector3 _baseLocalPos;
            private bool _hasBase;
            private float _timer;
            private float _duration;
            private float _magnitude;

            public void Shake(float duration, float magnitude)
            {
                if (!_hasBase)
                {
                    _baseLocalPos = transform.localPosition;
                    _hasBase = true;
                }
                _duration = Mathf.Max(_duration, duration);
                _timer = Mathf.Max(_timer, duration);
                _magnitude = Mathf.Max(_magnitude, magnitude);
            }

            private void LateUpdate()
            {
                if (_timer <= 0f) return;
                _timer -= Time.deltaTime;
                if (_timer <= 0f)
                {
                    transform.localPosition = _baseLocalPos;
                    _magnitude = 0f;
                    _duration = 0f;
                    return;
                }

                float damper = _timer / Mathf.Max(0.01f, _duration);
                Vector2 offset = Random.insideUnitCircle * (_magnitude * damper);
                transform.localPosition = _baseLocalPos + new Vector3(offset.x, 0f, offset.y);
            }
        }
    }
}
