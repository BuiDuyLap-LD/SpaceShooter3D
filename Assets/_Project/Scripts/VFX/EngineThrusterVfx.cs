using System.Collections.Generic;
using SpaceShooter3D.Core;
using UnityEngine;

namespace SpaceShooter3D.VFX
{
    /// <summary>
    /// Attaches reactive plasma thruster flames to all thruster nozzles on the ship's VisualModel.
    /// Scales flame length and emission rate dynamically as the ship maneuvers.
    /// </summary>
    public class EngineThrusterVfx : MonoBehaviour
    {
        [SerializeField] private Color flameColor = default;
        [SerializeField] private float baseSpeed = 3.6f;
        [SerializeField] private float boostSpeed = 7.2f;

        private readonly List<ParticleSystem> _thrusters = new List<ParticleSystem>();
        private Material _flameMat;
        private float _currentIntensity;

        private void Awake()
        {
            if (flameColor == default)
                flameColor = Palette.PlayerLaser;
        }

        private void Start()
        {
            BuildThrusters();
        }

        public void SetMoveIntensity(float normalizedSpeed)
        {
            _currentIntensity = Mathf.Clamp01(normalizedSpeed);
            foreach (var ps in _thrusters)
            {
                if (ps == null) continue;
                var main = ps.main;
                main.startSpeed = Mathf.Lerp(baseSpeed, boostSpeed, _currentIntensity);
                main.startSize = Mathf.Lerp(0.14f, 0.24f, _currentIntensity);

                var em = ps.emission;
                em.rateOverTime = Mathf.Lerp(28f, 65f, _currentIntensity);
            }
        }

        private void BuildThrusters()
        {
            Shader s = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (s == null) s = Shader.Find("Universal Render Pipeline/Unlit");
            _flameMat = new Material(s);
            _flameMat.SetColor("_BaseColor", flameColor * 1.8f);

            var nozzles = new List<Transform>();
            Transform vis = transform.Find("VisualModel");
            if (vis != null)
            {
                foreach (var tr in vis.GetComponentsInChildren<Transform>(true))
                {
                    if (tr.name.Contains("Thruster"))
                        nozzles.Add(tr);
                }
            }

            if (nozzles.Count > 0)
            {
                foreach (var nozzle in nozzles)
                {
                    // Place emitter slightly behind the nozzle in ship space
                    GameObject fx = CreateFlameObject(nozzle);
                    fx.transform.localPosition = new Vector3(0f, 0f, -0.45f);
                    fx.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                }
            }
            else
            {
                GameObject fx = CreateFlameObject(transform);
                fx.transform.localPosition = new Vector3(0f, -0.04f, -0.55f);
                fx.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            }
        }

        private GameObject CreateFlameObject(Transform parent)
        {
            GameObject go = new GameObject("VFX_ThrusterFlame");
            go.transform.SetParent(parent, false);

            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.14f, 0.24f);
            main.startSpeed = baseSpeed;
            main.startSize = 0.16f;
            main.startColor = new ParticleSystem.MinMaxGradient(Color.white, flameColor);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 80;

            var em = ps.emission;
            em.enabled = true;
            em.rateOverTime = 30f;

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 8f;
            shape.radius = 0.04f;

            var sizeOverLife = ps.sizeOverLifetime;
            sizeOverLife.enabled = true;
            AnimationCurve curve = new AnimationCurve(
                new Keyframe(0f, 1f),
                new Keyframe(1f, 0.05f)
            );
            sizeOverLife.size = new ParticleSystem.MinMaxCurve(1f, curve);

            var rend = go.GetComponent<ParticleSystemRenderer>();
            rend.sharedMaterial = _flameMat;
            rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            ps.Play();
            _thrusters.Add(ps);
            return go;
        }
    }
}
