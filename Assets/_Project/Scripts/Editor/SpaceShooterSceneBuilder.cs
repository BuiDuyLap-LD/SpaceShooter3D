using SpaceShooter3D.Combat;
using SpaceShooter3D.Core;
using SpaceShooter3D.Enemies;
using SpaceShooter3D.Player;
using SpaceShooter3D.Progression;
using SpaceShooter3D.UI;
using SpaceShooter3D.VFX;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace SpaceShooter3D.Editor
{
    public static class SpaceShooterSceneBuilder
    {
        public static void BuildAll()
        {
            // 1. Ensure WebGL-friendly Quality tier (lowest/medium)
            string[] qNames = QualitySettings.names;
            if (qNames.Length > 0)
            {
                QualitySettings.SetQualityLevel(0, true);
            }

            // 2. Create Palette Materials
            Shader litShader = Shader.Find("Universal Render Pipeline/Lit");
            Shader unlitShader = Shader.Find("Universal Render Pipeline/Unlit");

            Material hullMat = CreateMat("Assets/_Project/Art/Materials/M_PlayerHull.mat", litShader, Palette.HullPrimary, false);
            Material trimMat = CreateMat("Assets/_Project/Art/Materials/M_HullTrim.mat", litShader, Palette.HullSecondary, false);
            Material laserMat = CreateMat("Assets/_Project/Art/Materials/M_PlayerLaser.mat", unlitShader, Palette.PlayerLaser, true, 2.5f);
            Material enemyMat = CreateMat("Assets/_Project/Art/Materials/M_EnemyHull.mat", litShader, Palette.EnemyPrimary, false);
            Material bossMat = CreateMat("Assets/_Project/Art/Materials/M_BossHull.mat", litShader, Palette.BossAccent, true, 1.2f);
            Material bulletMat = CreateMat("Assets/_Project/Art/Materials/M_EnemyBullet.mat", unlitShader, Palette.DangerBullet, true, 2.2f);
            Material xpMat = CreateMat("Assets/_Project/Art/Materials/M_XpGem.mat", unlitShader, Palette.XpGem, true, 2.0f);
            Material coinMat = CreateMat("Assets/_Project/Art/Materials/M_GoldCoin.mat", unlitShader, Palette.GoldAccent, true, 1.8f);

            // 3. Create Prefabs (Model-Swap-Ready: root = logic+collider, VisualModel = swappable 3D mesh)
            GameObject playerBulletPrefab = BuildProjectilePrefab("Assets/_Project/Prefabs/Projectiles/PF_PlayerLaser.prefab", laserMat, new Vector3(0.14f, 0.14f, 0.7f), 0.25f);
            GameObject enemyBulletPrefab = BuildProjectilePrefab("Assets/_Project/Prefabs/Projectiles/PF_EnemyBullet.prefab", bulletMat, new Vector3(0.32f, 0.32f, 0.32f), 0.22f, true);
            GameObject xpGemPrefab = BuildXpGemPrefab("Assets/_Project/Prefabs/Drops/PF_XpGem.prefab", xpMat);
            GameObject coinPrefab = BuildCoinPrefab("Assets/_Project/Prefabs/Drops/PF_GoldCoin.prefab", coinMat);
            GameObject dronePrefab = BuildDronePrefab("Assets/_Project/Prefabs/Player/PF_AttackDrone.prefab", hullMat, laserMat);

            GameObject playerPrefab = BuildPlayerPrefab("Assets/_Project/Prefabs/Player/PF_PlayerShip.prefab", hullMat, trimMat, laserMat, playerBulletPrefab, dronePrefab);
            GameObject scoutPrefab = BuildEnemyPrefab("Assets/_Project/Prefabs/Enemies/PF_EnemyScout.prefab", enemyMat, trimMat, new Vector3(0.9f, 0.45f, 1.0f));
            GameObject strikerPrefab = BuildEnemyPrefab("Assets/_Project/Prefabs/Enemies/PF_EnemyStriker.prefab", enemyMat, bossMat, new Vector3(1.25f, 0.55f, 1.2f));
            GameObject heavyPrefab = BuildEnemyPrefab("Assets/_Project/Prefabs/Enemies/PF_EnemyHeavy.prefab", trimMat, enemyMat, new Vector3(1.75f, 0.7f, 1.5f));
            GameObject bossPrefab = BuildBossPrefab("Assets/_Project/Prefabs/Bosses/PF_BossMothership.prefab", bossMat, enemyMat);

            // 4. Create MainGame Scene
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Camera (top-down angled 3D view for vertical shooter)
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            Camera cam = camObj.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Palette.VoidBg;
            cam.fieldOfView = 45f;
            camObj.transform.position = new Vector3(0f, 21f, -4.5f);
            camObj.transform.rotation = Quaternion.Euler(78f, 0f, 0f);
            var urpCam = camObj.AddComponent<UniversalAdditionalCameraData>();
            urpCam.renderPostProcessing = true;
            camObj.AddComponent<AudioListener>();

            // Key Directional Light + Gradient Ambient
            GameObject lightObj = new GameObject("Directional Light");
            Light dirLight = lightObj.AddComponent<Light>();
            dirLight.type = LightType.Directional;
            ColorUtility.TryParseHtmlString("#CFE6FF", out Color keyColor);
            dirLight.color = keyColor;
            dirLight.intensity = 1.25f;
            dirLight.shadows = LightShadows.Soft;
            lightObj.transform.rotation = Quaternion.Euler(55f, -30f, 0f);

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Palette.SpaceAmbientSky;
            RenderSettings.ambientEquatorColor = Palette.SpaceAmbientEquator;
            RenderSettings.ambientGroundColor = Palette.SpaceAmbientGround;
            RenderSettings.skybox = null;

            // Global Volume (ACES, Bloom, Vignette, Color Adjustments)
            VolumeProfile volProfile = ScriptableObject.CreateInstance<VolumeProfile>();
            var tm = volProfile.Add<Tonemapping>(true);
            tm.mode.Override(TonemappingMode.ACES);
            var bloom = volProfile.Add<Bloom>(true);
            bloom.intensity.Override(0.45f);
            bloom.threshold.Override(0.95f);
            var vig = volProfile.Add<Vignette>(true);
            vig.intensity.Override(0.25f);
            var ca = volProfile.Add<ColorAdjustments>(true);
            ca.saturation.Override(10f);
            ca.contrast.Override(8f);
            AssetDatabase.CreateAsset(volProfile, "Assets/_Project/Settings/MainGameVolumeProfile.asset");

            GameObject volObj = new GameObject("Global Volume");
            Volume vol = volObj.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = volProfile;

            // EventSystem (InputSystemUIInputModule)
            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<EventSystem>();
            esObj.AddComponent<InputSystemUIInputModule>();

            // Core Systems
            GameObject sysObj = new GameObject("GameSystems");
            sysObj.AddComponent<GameLoop>();
            sysObj.AddComponent<SpaceAudio>();
            sysObj.AddComponent<UpgradeSystem>();
            var spawner = sysObj.AddComponent<WaveSpawner>();
            spawner.SetPrefabs(scoutPrefab, strikerPrefab, heavyPrefab, bossPrefab, enemyBulletPrefab, xpGemPrefab, coinPrefab);

            // Space Environment (Starfield + Distant Planet + Background Asteroids)
            GameObject bgObj = new GameObject("SpaceEnvironment");
            bgObj.AddComponent<SpaceEnvironment>();

            // Player Instance
            PrefabUtility.InstantiatePrefab(playerPrefab);

            // HUD
            GameObject hudObj = new GameObject("GameHUD");
            hudObj.AddComponent<GameHUD>();

            string scenePath = "Assets/_Project/Scenes/MainGame.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            ContentIntegrationBuilder.BuildAllContent();
            Debug.Log("[SpaceShooter3D] BuildAll + ContentIntegrationBuilder completed successfully.");
        }

        private static Material CreateMat(string path, Shader shader, Color color, bool emissive, float emissionIntensity = 1.5f)
        {
            Material m = new Material(shader);
            m.SetColor("_BaseColor", color);
            if (emissive && m.HasProperty("_EmissionColor"))
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", color * emissionIntensity);
            }
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        private static GameObject BuildProjectilePrefab(string path, Material mat, Vector3 scale, float radius, bool sphere = false)
        {
            GameObject root = new GameObject("Projectile");
            var col = root.AddComponent<SphereCollider>();
            col.isTrigger = true;
            col.radius = radius;
            var rb = root.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.isKinematic = true;
            root.AddComponent<Projectile>();

            GameObject vis = GameObject.CreatePrimitive(sphere ? PrimitiveType.Sphere : PrimitiveType.Capsule);
            vis.name = "VisualModel";
            Object.DestroyImmediate(vis.GetComponent<Collider>());
            vis.transform.SetParent(root.transform, false);
            vis.transform.localScale = scale;
            if (!sphere) vis.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            vis.GetComponent<Renderer>().sharedMaterial = mat;

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject BuildXpGemPrefab(string path, Material mat)
        {
            GameObject root = new GameObject("XpGem");
            root.AddComponent<XpGem>();

            GameObject vis = GameObject.CreatePrimitive(PrimitiveType.Cube);
            vis.name = "VisualModel";
            Object.DestroyImmediate(vis.GetComponent<Collider>());
            vis.transform.SetParent(root.transform, false);
            vis.transform.localScale = new Vector3(0.32f, 0.45f, 0.32f);
            vis.transform.localRotation = Quaternion.Euler(45f, 45f, 0f);
            vis.GetComponent<Renderer>().sharedMaterial = mat;

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject BuildCoinPrefab(string path, Material mat)
        {
            GameObject root = new GameObject("GoldCoin");
            root.AddComponent<CoinPickup>();

            GameObject vis = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            vis.name = "VisualModel";
            Object.DestroyImmediate(vis.GetComponent<Collider>());
            vis.transform.SetParent(root.transform, false);
            vis.transform.localScale = new Vector3(0.38f, 0.06f, 0.38f);
            vis.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            vis.GetComponent<Renderer>().sharedMaterial = mat;

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject BuildDronePrefab(string path, Material hullMat, Material glowMat)
        {
            GameObject root = new GameObject("AttackDrone");
            GameObject vis = new GameObject("VisualModel");
            vis.transform.SetParent(root.transform, false);

            var body = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.DestroyImmediate(body.GetComponent<Collider>());
            body.transform.SetParent(vis.transform, false);
            body.transform.localScale = new Vector3(0.45f, 0.25f, 0.55f);
            body.GetComponent<Renderer>().sharedMaterial = hullMat;

            var core = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.DestroyImmediate(core.GetComponent<Collider>());
            core.transform.SetParent(vis.transform, false);
            core.transform.localScale = new Vector3(0.22f, 0.22f, 0.22f);
            core.transform.localPosition = new Vector3(0f, 0.1f, 0.15f);
            core.GetComponent<Renderer>().sharedMaterial = glowMat;

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject BuildPlayerPrefab(string path, Material hullMat, Material trimMat, Material glowMat, GameObject bulletPrefab, GameObject dronePrefab)
        {
            GameObject root = new GameObject("PlayerShip");
            root.tag = "Player";
            root.transform.position = new Vector3(0f, 0f, -5f);

            var col = root.AddComponent<CapsuleCollider>();
            col.isTrigger = true;
            col.radius = 0.55f;
            col.height = 1.4f;
            col.direction = 2;
            var rb = root.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.isKinematic = true;

            root.AddComponent<HealthComponent>();
            var ctrl = root.AddComponent<PlayerShipController>();
            ctrl.SetPrefabs(bulletPrefab, dronePrefab);

            // Model-swap-ready VisualModel
            GameObject vis = new GameObject("VisualModel");
            vis.transform.SetParent(root.transform, false);

            var fuselage = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(fuselage.GetComponent<Collider>());
            fuselage.transform.SetParent(vis.transform, false);
            fuselage.transform.localScale = new Vector3(0.55f, 0.3f, 1.5f);
            fuselage.GetComponent<Renderer>().sharedMaterial = hullMat;

            var wings = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(wings.GetComponent<Collider>());
            wings.transform.SetParent(vis.transform, false);
            wings.transform.localPosition = new Vector3(0f, -0.02f, -0.25f);
            wings.transform.localScale = new Vector3(1.65f, 0.12f, 0.65f);
            wings.GetComponent<Renderer>().sharedMaterial = trimMat;

            var cockpit = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.DestroyImmediate(cockpit.GetComponent<Collider>());
            cockpit.transform.SetParent(vis.transform, false);
            cockpit.transform.localPosition = new Vector3(0f, 0.16f, 0.2f);
            cockpit.transform.localScale = new Vector3(0.3f, 0.2f, 0.55f);
            cockpit.GetComponent<Renderer>().sharedMaterial = glowMat;

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject BuildEnemyPrefab(string path, Material primaryMat, Material accentMat, Vector3 scale)
        {
            GameObject root = new GameObject("EnemyShip");
            var col = root.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = scale;
            var rb = root.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.isKinematic = true;

            root.AddComponent<HealthComponent>();
            root.AddComponent<EnemyController>();

            GameObject vis = new GameObject("VisualModel");
            vis.transform.SetParent(root.transform, false);

            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(body.GetComponent<Collider>());
            body.transform.SetParent(vis.transform, false);
            body.transform.localScale = scale;
            body.GetComponent<Renderer>().sharedMaterial = primaryMat;

            var wing = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(wing.GetComponent<Collider>());
            wing.transform.SetParent(vis.transform, false);
            wing.transform.localScale = new Vector3(scale.x * 1.45f, scale.y * 0.45f, scale.z * 0.45f);
            wing.GetComponent<Renderer>().sharedMaterial = accentMat;

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject BuildBossPrefab(string path, Material bossMat, Material coreMat)
        {
            GameObject root = new GameObject("BossMothership");
            var col = root.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = new Vector3(4.2f, 1.2f, 2.8f);
            var rb = root.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.isKinematic = true;

            root.AddComponent<HealthComponent>();
            root.AddComponent<BossController>();

            GameObject vis = new GameObject("VisualModel");
            vis.transform.SetParent(root.transform, false);

            var hull = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(hull.GetComponent<Collider>());
            hull.transform.SetParent(vis.transform, false);
            hull.transform.localScale = new Vector3(4.0f, 0.9f, 2.2f);
            hull.GetComponent<Renderer>().sharedMaterial = bossMat;

            var core = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.DestroyImmediate(core.GetComponent<Collider>());
            core.transform.SetParent(vis.transform, false);
            core.transform.localPosition = new Vector3(0f, 0.25f, -0.35f);
            core.transform.localScale = new Vector3(1.25f, 0.8f, 1.25f);
            core.GetComponent<Renderer>().sharedMaterial = coreMat;

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }
    }
}
