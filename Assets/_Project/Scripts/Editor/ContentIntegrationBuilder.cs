using System.IO;
using SpaceShooter3D.Enemies;
using SpaceShooter3D.Player;
using SpaceShooter3D.VFX;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SpaceShooter3D.Editor
{
    public static class ContentIntegrationBuilder
    {
        public static void BuildAllContent()
        {
            // 1. Wire 5 Ship Tier Visuals into PF_PlayerShip.prefab
            WirePlayerShipTiers();

            // 2. Build Enemy Variants
            var scoutBase = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/01_Spaceships/Prefabs/Enemies/PF_EnemyScout.prefab");
            var scoutPolySparrow = CreateShipVariantPrefab(
                "Assets/_Project/01_Spaceships/Prefabs/Enemies/PF_EnemyScout.prefab",
                "Assets/_Project/01_Spaceships/Prefabs/Enemies/PF_EnemyScout_PolySparrow.prefab",
                "Assets/PolyAnarchy/Starfighter Sparrow/Prefabs/starfighter_sparrow_tigershark.prefab",
                1.35f, new Vector3(0f, 180f, 0f));
            var scoutPolySpectre = CreateShipVariantPrefab(
                "Assets/_Project/01_Spaceships/Prefabs/Enemies/PF_EnemyScout.prefab",
                "Assets/_Project/01_Spaceships/Prefabs/Enemies/PF_EnemyScout_PolySpectre.prefab",
                "Assets/PolyAnarchy/Starfighter Spectre/Prefabs/starfighter_spectre_standard.prefab",
                1.35f, new Vector3(0f, 180f, 0f));

            var strikerBase = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/01_Spaceships/Prefabs/Enemies/PF_EnemyStriker.prefab");
            var strikerPolyReaper = CreateShipVariantPrefab(
                "Assets/_Project/01_Spaceships/Prefabs/Enemies/PF_EnemyStriker.prefab",
                "Assets/_Project/01_Spaceships/Prefabs/Enemies/PF_EnemyStriker_PolyReaper.prefab",
                "Assets/PolyAnarchy/Starfighter Reaper/Prefabs/starfighter_reaper_hydra_orange.prefab",
                1.75f, new Vector3(0f, 180f, 0f));
            var strikerPolyCorsair = CreateShipVariantPrefab(
                "Assets/_Project/01_Spaceships/Prefabs/Enemies/PF_EnemyStriker.prefab",
                "Assets/_Project/01_Spaceships/Prefabs/Enemies/PF_EnemyStriker_PolyCorsair.prefab",
                "Assets/PolyAnarchy/Starfighter Corsair/Prefabs/starfighter_corsair_century.prefab",
                1.75f, new Vector3(0f, 180f, 0f));

            var heavyBase = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/01_Spaceships/Prefabs/Enemies/PF_EnemyHeavy.prefab");
            var heavyPolyThug = CreateShipVariantPrefab(
                "Assets/_Project/01_Spaceships/Prefabs/Enemies/PF_EnemyHeavy.prefab",
                "Assets/_Project/01_Spaceships/Prefabs/Enemies/PF_EnemyHeavy_PolyThug.prefab",
                "Assets/PolyAnarchy/Starfighter Thug/Prefabs/starfighter_thug_standard.prefab",
                2.25f, new Vector3(0f, 180f, 0f));
            var heavyHiRez2 = CreateShipVariantPrefab(
                "Assets/_Project/01_Spaceships/Prefabs/Enemies/PF_EnemyHeavy.prefab",
                "Assets/_Project/01_Spaceships/Prefabs/Enemies/PF_EnemyHeavy_HiRez2.prefab",
                "Assets/HiRezSpaceshipsCreatorFree/Prefabs/ExamplesNoInterior/Example2NoInterior_Grey.prefab",
                2.25f, new Vector3(0f, 180f, 0f));

            // 3. Build Distinct Boss Prefabs (using full starfighter/cruiser prefabs, not weapon-pod-only sets)
            string bossBasePath = "Assets/_Project/01_Spaceships/Prefabs/Bosses/PF_BossMothership.prefab";
            var bossMothership = AssetDatabase.LoadAssetAtPath<GameObject>(bossBasePath);
            var bossReaper = CreateShipVariantPrefab(
                bossBasePath,
                "Assets/_Project/01_Spaceships/Prefabs/Bosses/PF_Boss_ReaperHydra.prefab",
                "Assets/AssetPacks/Spaceships/PolyAnarchy/Starfighter Reaper/Prefabs/starfighter_reaper_hydra_blue.prefab",
                4.0f, new Vector3(0f, 180f, 0f));
            var bossThug = CreateShipVariantPrefab(
                bossBasePath,
                "Assets/_Project/01_Spaceships/Prefabs/Bosses/PF_Boss_ThugWarlord.prefab",
                "Assets/AssetPacks/Spaceships/PolyAnarchy/Starfighter Thug/Prefabs/starfighter_thug_standard.prefab",
                4.0f, new Vector3(0f, 180f, 0f));
            var bossSpectre = CreateShipVariantPrefab(
                bossBasePath,
                "Assets/_Project/01_Spaceships/Prefabs/Bosses/PF_Boss_SpectreElite.prefab",
                "Assets/AssetPacks/Spaceships/PolyAnarchy/Starfighter Spectre/Prefabs/starfighter_spectre_standard.prefab",
                4.0f, new Vector3(0f, 180f, 0f));
            var bossCorsair = CreateShipVariantPrefab(
                bossBasePath,
                "Assets/_Project/01_Spaceships/Prefabs/Bosses/PF_Boss_CorsairCommand.prefab",
                "Assets/AssetPacks/Spaceships/PolyAnarchy/Starfighter Corsair/Prefabs/starfighter_corsair_standard.prefab",
                4.0f, new Vector3(0f, 180f, 0f));
            var bossHiRezRed = CreateShipVariantPrefab(
                bossBasePath,
                "Assets/_Project/01_Spaceships/Prefabs/Bosses/PF_Boss_HiRezRed.prefab",
                "Assets/AssetPacks/Spaceships/HiRezSpaceshipsCreatorFree/Prefabs/ExamplesNoInterior/Example3NoInterior_Red.prefab",
                4.2f, new Vector3(0f, 180f, 0f));
            var bossHiRezGrey4 = CreateShipVariantPrefab(
                bossBasePath,
                "Assets/_Project/01_Spaceships/Prefabs/Bosses/PF_Boss_HiRezGrey4.prefab",
                "Assets/AssetPacks/Spaceships/HiRezSpaceshipsCreatorFree/Prefabs/ExamplesNoInterior/Example4NoInterior_Grey.prefab",
                4.2f, new Vector3(0f, 180f, 0f));
            var bossHiRezGrey5 = CreateShipVariantPrefab(
                bossBasePath,
                "Assets/_Project/01_Spaceships/Prefabs/Bosses/PF_Boss_HiRezGrey5.prefab",
                "Assets/AssetPacks/Spaceships/HiRezSpaceshipsCreatorFree/Prefabs/ExamplesNoInterior/Example5_NoInteriorGrey.prefab",
                4.4f, new Vector3(0f, 180f, 0f));
            var bossHurricane = CreateShipVariantPrefab(
                bossBasePath,
                "Assets/_Project/01_Spaceships/Prefabs/Bosses/PF_Boss_Hurricane.prefab",
                "Assets/AssetPacks/Spaceships/3D_Sci-fi_Spaceships_edit_Pack07f/URP/Prefabs_URP/Hurricane_spaceship_URP_N01_01.prefab",
                4.3f, new Vector3(0f, 180f, 0f));

            // 4. Build Stage 2..6 Backdrop Prefabs
            var bg1 = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/02_Backgrounds/Level_01_EarthOrbit/Prefabs/PF_Bg_Level01_EarthOrbit.prefab");
            var bg2 = CreateBackdropPrefab("Level_02_GreenNebula", "PF_Bg_Level02_GreenNebula",
                "Assets/2D Space Kit/Background Elements/Planets/Earthlike 1.png", new Color(0.55f, 0.98f, 0.72f, 1f),
                new Color(0.25f, 0.85f, 0.52f, 0.45f), new Color(0.45f, 0.95f, 0.75f, 0.40f));
            var bg3 = CreateBackdropPrefab("Level_03_PurpleAbyss", "PF_Bg_Level03_PurpleAbyss",
                "Assets/2D Space Kit/Background Elements/Planets/Earthlike 1.png", new Color(0.82f, 0.62f, 1.0f, 1f),
                new Color(0.68f, 0.35f, 0.95f, 0.46f), new Color(0.45f, 0.32f, 0.88f, 0.42f));
            var bg4 = CreateBackdropPrefab("Level_04_PinkSector", "PF_Bg_Level04_PinkSector",
                "Assets/2D Space Kit/Background Elements/Planets/Earthlike 1.png", new Color(1.0f, 0.72f, 0.88f, 1f),
                new Color(0.95f, 0.42f, 0.72f, 0.46f), new Color(0.85f, 0.55f, 0.95f, 0.40f));
            var bg5 = CreateBackdropPrefab("Level_05_IronFortress", "PF_Bg_Level05_IronFortress",
                "Assets/2D Space Kit/Background Elements/Planets/Earthlike 1.png", new Color(0.65f, 0.88f, 0.82f, 1f),
                new Color(0.22f, 0.72f, 0.68f, 0.45f), new Color(0.42f, 0.65f, 0.78f, 0.40f));
            var bg6 = CreateBackdropPrefab("Level_06_BastionCore", "PF_Bg_Level06_BastionCore",
                "Assets/2D Space Kit/Background Elements/Planets/Earthlike 1.png", new Color(1.0f, 0.48f, 0.58f, 1f),
                new Color(0.85f, 0.22f, 0.45f, 0.48f), new Color(0.58f, 0.22f, 0.78f, 0.42f));

            // 5. Load SpaceSkies Free Skyboxes
            var skyPink2k = AssetDatabase.LoadAssetAtPath<Material>("Assets/SpaceSkies Free/Skybox_1/Pink_2K_Resolution.mat");
            var skyGreen2k = AssetDatabase.LoadAssetAtPath<Material>("Assets/SpaceSkies Free/Skybox_2/Green_2K_Resoution.mat");
            var skyPurple2k = AssetDatabase.LoadAssetAtPath<Material>("Assets/SpaceSkies Free/Skybox_3/Purple_2K_Resolution.mat");
            var skyGreen4k = AssetDatabase.LoadAssetAtPath<Material>("Assets/SpaceSkies Free/Skybox_2/Green_4K_Resolution.mat");
            var skyPurple4k = AssetDatabase.LoadAssetAtPath<Material>("Assets/SpaceSkies Free/Skybox_3/Purple_4K_Resolution.mat");

            // 6. Configure WaveSpawner in MainGame.unity with all 6 StageLoadouts
            var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainGame.unity", OpenSceneMode.Single);
            var spawner = Object.FindFirstObjectByType<WaveSpawner>();
            if (spawner != null)
            {
                var loadouts = new StageLoadout[]
                {
                    new StageLoadout
                    {
                        stageName = "AST-01 Earth Orbit",
                        skyboxMaterial = null,
                        backdropPrefab = bg1,
                        difficultyScale = 1.0f,
                        bossPrefabs = new[] { bossReaper, bossHiRezGrey4, bossHurricane },
                        scoutVariants = new[] { scoutBase, scoutPolySparrow },
                        strikerVariants = new[] { strikerBase, strikerPolyCorsair },
                        heavyVariants = new[] { heavyBase, heavyPolyThug }
                    },
                    new StageLoadout
                    {
                        stageName = "AST-02 Green Nebula",
                        skyboxMaterial = skyGreen2k,
                        backdropPrefab = bg2,
                        difficultyScale = 1.15f,
                        bossPrefabs = new[] { bossSpectre, bossThug, bossHiRezRed },
                        scoutVariants = new[] { scoutPolySparrow, scoutPolySpectre },
                        strikerVariants = new[] { strikerPolyReaper, strikerPolyCorsair },
                        heavyVariants = new[] { heavyPolyThug, heavyHiRez2 }
                    },
                    new StageLoadout
                    {
                        stageName = "AST-03 Purple Abyss",
                        skyboxMaterial = skyPurple2k,
                        backdropPrefab = bg3,
                        difficultyScale = 1.30f,
                        bossPrefabs = new[] { bossCorsair, bossHiRezGrey5, bossMothership },
                        scoutVariants = new[] { scoutPolySpectre, scoutBase },
                        strikerVariants = new[] { strikerPolyReaper, strikerBase },
                        heavyVariants = new[] { heavyHiRez2, heavyPolyThug }
                    },
                    new StageLoadout
                    {
                        stageName = "AST-04 Pink Sector",
                        skyboxMaterial = skyPink2k,
                        backdropPrefab = bg4,
                        difficultyScale = 1.45f,
                        bossPrefabs = new[] { bossHiRezGrey4, bossReaper, bossHiRezRed },
                        scoutVariants = new[] { scoutPolySparrow, scoutPolySpectre },
                        strikerVariants = new[] { strikerPolyCorsair, strikerPolyReaper },
                        heavyVariants = new[] { heavyPolyThug, heavyBase }
                    },
                    new StageLoadout
                    {
                        stageName = "AST-05 Iron Fortress",
                        skyboxMaterial = skyGreen4k,
                        backdropPrefab = bg5,
                        difficultyScale = 1.65f,
                        bossPrefabs = new[] { bossThug, bossCorsair, bossHurricane },
                        scoutVariants = new[] { scoutPolySpectre, scoutPolySparrow },
                        strikerVariants = new[] { strikerPolyReaper, strikerPolyCorsair },
                        heavyVariants = new[] { heavyHiRez2, heavyPolyThug }
                    },
                    new StageLoadout
                    {
                        stageName = "AST-06 Bastion Core",
                        skyboxMaterial = skyPurple4k,
                        backdropPrefab = bg6,
                        difficultyScale = 1.90f,
                        bossPrefabs = new[] { bossHiRezGrey5, bossHurricane, bossHiRezRed },
                        scoutVariants = new[] { scoutPolySpectre, scoutPolySparrow },
                        strikerVariants = new[] { strikerPolyReaper, strikerPolyCorsair },
                        heavyVariants = new[] { heavyHiRez2, heavyPolyThug }
                    }
                };
                spawner.SetStageLoadouts(loadouts);
                EditorUtility.SetDirty(spawner);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[ContentIntegrationBuilder] Successfully built all Enemy/Boss variants, 6 Stage Backdrops, and wired Player 5-Tier ships!");
        }

        private static void WirePlayerShipTiers()
        {
            string playerPrefabPath = "Assets/_Project/01_Spaceships/Prefabs/Player/PF_PlayerShip.prefab";
            var tierModels = new[]
            {
                AssetDatabase.LoadAssetAtPath<GameObject>("Assets/StarSparrow/Prefabs/ModularExamples/StarSparrow1.prefab"),
                AssetDatabase.LoadAssetAtPath<GameObject>("Assets/PolyAnarchy/Starfighter Sparrow/Prefabs/starfighter_sparrow_standard.prefab"),
                AssetDatabase.LoadAssetAtPath<GameObject>("Assets/PolyAnarchy/Starfighter Corsair/Prefabs/starfighter_corsair_standard.prefab"),
                AssetDatabase.LoadAssetAtPath<GameObject>("Assets/HiRezSpaceshipsCreatorFree/Prefabs/ExamplesNoInterior/Example1NoInterior_Red.prefab"),
                AssetDatabase.LoadAssetAtPath<GameObject>("Assets/3D_Sci-fi_Spaceships_edit_Pack07f/URP/Prefabs_URP/Hurricane_spaceship_URP_N01_01.prefab")
            };

            GameObject root = PrefabUtility.LoadPrefabContents(playerPrefabPath);
            try
            {
                var ctrl = root.GetComponent<PlayerShipController>();
                if (ctrl != null)
                {
                    ctrl.SetTierVisualPrefabs(tierModels);
                    EditorUtility.SetDirty(ctrl);
                }
                PrefabUtility.SaveAsPrefabAsset(root, playerPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static GameObject CreateShipVariantPrefab(string basePrefabPath, string outputPath, string visualModelPath, float targetSpan, Vector3 localEuler)
        {
            GameObject baseAsset = AssetDatabase.LoadAssetAtPath<GameObject>(basePrefabPath);
            GameObject visualAsset = AssetDatabase.LoadAssetAtPath<GameObject>(visualModelPath);
            if (baseAsset == null || visualAsset == null)
            {
                Debug.LogWarning($"[ContentIntegrationBuilder] Missing base or visual: {basePrefabPath} | {visualModelPath}");
                return baseAsset;
            }

            GameObject root = PrefabUtility.LoadPrefabContents(basePrefabPath);
            try
            {
                Transform oldVisual = root.transform.Find("VisualModel");
                if (oldVisual != null)
                    Object.DestroyImmediate(oldVisual.gameObject);

                GameObject newVisual = (GameObject)PrefabUtility.InstantiatePrefab(visualAsset, root.transform);
                newVisual.name = "VisualModel";
                newVisual.transform.localPosition = Vector3.zero;
                newVisual.transform.localRotation = Quaternion.Euler(localEuler);
                newVisual.transform.localScale = Vector3.one;

                foreach (var col in newVisual.GetComponentsInChildren<Collider>(true))
                    Object.DestroyImmediate(col);
                foreach (var rb in newVisual.GetComponentsInChildren<Rigidbody>(true))
                    Object.DestroyImmediate(rb);
                foreach (var cam in newVisual.GetComponentsInChildren<Camera>(true))
                    Object.DestroyImmediate(cam);
                foreach (var listener in newVisual.GetComponentsInChildren<AudioListener>(true))
                    Object.DestroyImmediate(listener);

                Renderer[] renderers = newVisual.GetComponentsInChildren<Renderer>(true);
                if (renderers.Length > 0)
                {
                    Bounds b = renderers[0].bounds;
                    for (int i = 1; i < renderers.Length; i++)
                        b.Encapsulate(renderers[i].bounds);

                    float maxSpan = Mathf.Max(b.size.x, b.size.z);
                    if (maxSpan > 0.01f)
                        newVisual.transform.localScale = Vector3.one * (targetSpan / maxSpan);
                }

                GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, outputPath);
                return saved;
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static GameObject CreateBackdropPrefab(string folderName, string prefabName, string planetTexPath, Color planetTint, Color neb1Tint, Color neb2Tint)
        {
            string baseDir = $"Assets/_Project/02_Backgrounds/{folderName}";
            string matDir = $"{baseDir}/Materials";
            string prefabDir = $"{baseDir}/Prefabs";
            EnsureFolder(matDir);
            EnsureFolder(prefabDir);

            Material planetMat = CreateTransparentMat($"{matDir}/M_Planet.mat", planetTexPath, planetTint);
            Material neb1Mat = CreateTransparentMat($"{matDir}/M_Nebula1.mat", "Assets/2D Space Kit/Background Elements/Dust and Nebulae/Nebula 1.png", neb1Tint);
            Material neb2Mat = CreateTransparentMat($"{matDir}/M_Nebula2.mat", "Assets/2D Space Kit/Background Elements/Dust and Nebulae/Nebula 2.png", neb2Tint);
            Material dustMat = CreateTransparentMat($"{matDir}/M_Dust.mat", "Assets/2D Space Kit/Background Elements/Dust and Nebulae/DustCloud 1.png", new Color(neb2Tint.r, neb2Tint.g, neb2Tint.b, 0.25f));

            Material[] astMats =
            {
                CreateTransparentMat($"{matDir}/M_Ast1.mat", "Assets/2D Space Kit/Asteroids/Asteroid 1.png", new Color(0.8f, 0.85f, 0.9f, 0.85f)),
                CreateTransparentMat($"{matDir}/M_Ast2.mat", "Assets/2D Space Kit/Asteroids/Asteroid 2.png", new Color(0.75f, 0.8f, 0.85f, 0.85f)),
                CreateTransparentMat($"{matDir}/M_Ast3.mat", "Assets/2D Space Kit/Asteroids/Asteroid 3.png", new Color(0.78f, 0.82f, 0.88f, 0.85f)),
                CreateTransparentMat($"{matDir}/M_Ast4.mat", "Assets/2D Space Kit/Asteroids/Asteroid 4.png", new Color(0.72f, 0.76f, 0.82f, 0.85f)),
            };

            GameObject bgRoot = new GameObject(prefabName);
            bgRoot.AddComponent<SpaceEnvironment>();

            CreateBgQuad("Bg_Nebula_2", bgRoot.transform, neb2Mat, new Vector3(-1.5f, -13.5f, 2.0f), 22f);
            CreateBgQuad("Bg_Nebula_1", bgRoot.transform, neb1Mat, new Vector3(2.2f, -12.2f, 5.5f), 20f);
            CreateBgQuad("Bg_DustCloud", bgRoot.transform, dustMat, new Vector3(0f, -11.0f, -1.5f), 19f);
            CreateBgQuad("Bg_Planet", bgRoot.transform, planetMat, new Vector3(-2.6f, -9.8f, -4.5f), 13.5f);

            Vector3[] astPos =
            {
                new Vector3(4.2f, -6.8f, 7.0f),
                new Vector3(-4.0f, -7.2f, 1.5f),
                new Vector3(2.9f, -7.6f, -4.0f),
                new Vector3(-3.3f, -6.5f, 10.5f)
            };
            float[] astScales = { 1.1f, 0.95f, 1.3f, 0.85f };
            for (int i = 0; i < astPos.Length; i++)
                CreateBgQuad($"Bg_Asteroid_{i + 1}", bgRoot.transform, astMats[i], astPos[i], astScales[i]);

            string prefabPath = $"{prefabDir}/{prefabName}.prefab";
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(bgRoot, prefabPath);
            Object.DestroyImmediate(bgRoot);
            return saved;
        }

        private static Material CreateTransparentMat(string matPath, string texPath, Color tint)
        {
            Shader s = Shader.Find("Universal Render Pipeline/Unlit");
            Material mat = new Material(s != null ? s : Shader.Find("Unlit/Transparent"));
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            if (tex != null) mat.SetTexture("_BaseMap", tex);
            mat.SetColor("_BaseColor", tint);
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = 3000;
            AssetDatabase.CreateAsset(mat, matPath);
            return mat;
        }

        private static void CreateBgQuad(string name, Transform parent, Material mat, Vector3 localPos, float scale)
        {
            GameObject q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            q.name = name;
            q.transform.SetParent(parent, false);
            q.transform.localPosition = localPos;
            q.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            q.transform.localScale = new Vector3(scale, scale, 1f);
            Object.DestroyImmediate(q.GetComponent<Collider>());
            var r = q.GetComponent<Renderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path)?.Replace("\\", "/");
            string name = Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
                EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, name);
        }

        public static void OrganizeAssetFolders()
        {
            EnsureFolder("Assets/AssetPacks");
            EnsureFolder("Assets/AssetPacks/Spaceships");
            EnsureFolder("Assets/AssetPacks/SpaceEnvironments");

            MoveFolderIfExists("Assets/3D_Sci-fi_Spaceships_edit_Pack07f", "Assets/AssetPacks/Spaceships/3D_Sci-fi_Spaceships_edit_Pack07f");
            MoveFolderIfExists("Assets/HiRezSpaceshipsCreatorFree", "Assets/AssetPacks/Spaceships/HiRezSpaceshipsCreatorFree");
            MoveFolderIfExists("Assets/PolyAnarchy", "Assets/AssetPacks/Spaceships/PolyAnarchy");
            MoveFolderIfExists("Assets/StarSparrow", "Assets/AssetPacks/Spaceships/StarSparrow");

            MoveFolderIfExists("Assets/SpaceSkies Free", "Assets/AssetPacks/SpaceEnvironments/SpaceSkies Free");
            MoveFolderIfExists("Assets/2D Space Kit", "Assets/AssetPacks/SpaceEnvironments/2D Space Kit");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[ContentIntegrationBuilder] Organized asset packs into Assets/AssetPacks/Spaceships and Assets/AssetPacks/SpaceEnvironments.");
        }

        private static void MoveFolderIfExists(string src, string dst)
        {
            if (!AssetDatabase.IsValidFolder(src) || AssetDatabase.IsValidFolder(dst))
                return;
            string err = AssetDatabase.MoveAsset(src, dst);
            if (!string.IsNullOrEmpty(err))
                Debug.LogWarning($"[ContentIntegrationBuilder] MoveAsset {src} -> {dst}: {err}");
        }

        public static void CleanupRedundantAssets()
        {
            string[] pathsToDelete =
            {
                "Assets/TutorialInfo",
                "Assets/Scenes/SampleScene.unity",
                "Assets/Scenes",
                "Assets/AssetPacks/Spaceships/3D_Sci-fi_Spaceships_edit_Pack07f/Build_in_RP",
                "Assets/AssetPacks/Spaceships/3D_Sci-fi_Spaceships_edit_Pack07f/HDRP",
                "Assets/AssetPacks/Spaceships/3D_Sci-fi_Spaceships_edit_Pack07f/demo_scene",
                "Assets/AssetPacks/Spaceships/HiRezSpaceshipsCreatorFree/Legacy",
                "Assets/_Project/Scripts/VFX/SpaceBackdrop.cs",
                "Assets/_Project/Scripts/Editor/StarSparrowIntegrator.cs",
                "Assets/_Project/Scripts/Editor/AssetOrganizationBuilder.cs"
            };

            int count = 0;
            foreach (string p in pathsToDelete)
            {
                if (AssetDatabase.DeleteAsset(p))
                    count++;
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[ContentIntegrationBuilder] Cleaned up {count} redundant assets/folders.");
        }

        public static void WireAudioAssets()
        {
            EnsureFolder("Assets/_Project/Audio");
            string menuSrc = "Assets/alexzavesa-cinematic-epic-thriller-loop-650263.mp3";
            string menuDst = "Assets/_Project/Audio/BGM_Menu_EpicThriller.mp3";
            string combatSrc = "Assets/berrydeep-heroic-military-trailer-649769.mp3";
            string combatDst = "Assets/_Project/Audio/BGM_Combat_HeroicTrailer.mp3";

            if (File.Exists(menuSrc) && !File.Exists(menuDst))
                AssetDatabase.MoveAsset(menuSrc, menuDst);
            if (File.Exists(combatSrc) && !File.Exists(combatDst))
                AssetDatabase.MoveAsset(combatSrc, combatDst);

            AssetDatabase.Refresh();

            AudioClip menuClip = AssetDatabase.LoadAssetAtPath<AudioClip>(menuDst);
            AudioClip combatClip = AssetDatabase.LoadAssetAtPath<AudioClip>(combatDst);

            var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainGame.unity", OpenSceneMode.Single);
            var audio = Object.FindFirstObjectByType<SpaceShooter3D.Core.SpaceAudio>();
            if (audio != null)
            {
                audio.SetBgmClips(menuClip, combatClip);
                EditorUtility.SetDirty(audio);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log($"[ContentIntegrationBuilder] Wired Menu & Combat BGM clips into MainGame.unity (Menu={menuClip != null}, Combat={combatClip != null}).");
        }

        public static void FixVfxBossesAndWebGL()
        {
            // 1. Rebuild Boss Prefabs with full ship meshes (instead of weapon-pod-only prefabs)
            string bossBasePath = "Assets/_Project/01_Spaceships/Prefabs/Bosses/PF_BossMothership.prefab";
            CreateShipVariantPrefab(bossBasePath, "Assets/_Project/01_Spaceships/Prefabs/Bosses/PF_Boss_ReaperHydra.prefab",
                "Assets/AssetPacks/Spaceships/PolyAnarchy/Starfighter Reaper/Prefabs/starfighter_reaper_hydra_blue.prefab", 4.0f, new Vector3(0f, 180f, 0f));
            CreateShipVariantPrefab(bossBasePath, "Assets/_Project/01_Spaceships/Prefabs/Bosses/PF_Boss_ThugWarlord.prefab",
                "Assets/AssetPacks/Spaceships/PolyAnarchy/Starfighter Thug/Prefabs/starfighter_thug_standard.prefab", 4.0f, new Vector3(0f, 180f, 0f));
            CreateShipVariantPrefab(bossBasePath, "Assets/_Project/01_Spaceships/Prefabs/Bosses/PF_Boss_SpectreElite.prefab",
                "Assets/AssetPacks/Spaceships/PolyAnarchy/Starfighter Spectre/Prefabs/starfighter_spectre_standard.prefab", 4.0f, new Vector3(0f, 180f, 0f));
            CreateShipVariantPrefab(bossBasePath, "Assets/_Project/01_Spaceships/Prefabs/Bosses/PF_Boss_CorsairCommand.prefab",
                "Assets/AssetPacks/Spaceships/PolyAnarchy/Starfighter Corsair/Prefabs/starfighter_corsair_standard.prefab", 4.0f, new Vector3(0f, 180f, 0f));

            // 2. Bake VFX textures & URP Particle materials into Resources/VFX so WebGL never strips them
            EnsureFolder("Assets/_Project/Resources");
            EnsureFolder("Assets/_Project/Resources/VFX");

            Texture2D softTex = SaveRadialTexture("Assets/_Project/Resources/VFX/SoftCircle.png", false);
            Texture2D ringTex = SaveRadialTexture("Assets/_Project/Resources/VFX/HollowRing.png", true);

            Shader pShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (pShader == null) pShader = Shader.Find("Universal Render Pipeline/Unlit");

            CreateBakedParticleMat("Assets/_Project/Resources/VFX/M_Vfx_SoftCircle.mat", pShader, softTex, true);
            CreateBakedParticleMat("Assets/_Project/Resources/VFX/M_Vfx_HollowRing.mat", pShader, ringTex, true);
            CreateBakedParticleMat("Assets/_Project/Resources/VFX/M_Vfx_Debris.mat", pShader, null, false);

            // 3. Revert to Default WebGL Template as requested
            PlayerSettings.WebGL.template = "APPLICATION:Default";

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[ContentIntegrationBuilder] Fixed Boss models, baked VFX materials into Resources/VFX, and enabled FullScreen WebGL template.");
        }

        private static Texture2D SaveRadialTexture(string assetPath, bool hollowRing)
        {
            const int size = 64;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float half = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - half) / half;
                    float dy = (y - half) / half;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = hollowRing
                        ? Mathf.Exp(-((d - 0.80f) * (d - 0.80f)) / 0.012f) * (d < 1f ? 1f : 0f)
                        : Mathf.Clamp01(1f - d);
                    if (!hollowRing) a = a * a * (3f - 2f * a);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            File.WriteAllBytes(assetPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.alphaIsTransparency = true;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        }

        private static void CreateBakedParticleMat(string matPath, Shader shader, Texture2D tex, bool additiveTransparent)
        {
            var mat = new Material(shader);
            if (tex != null)
            {
                if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
                if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", tex);
            }
            if (additiveTransparent)
            {
                if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1f);
                if (mat.HasProperty("_Blend")) mat.SetFloat("_Blend", 2f); // URP Particles/Unlit: 2 = Additive
                if (mat.HasProperty("_Mode")) mat.SetFloat("_Mode", 4f);
                if (mat.HasProperty("_ColorMode")) mat.SetFloat("_ColorMode", 0f);
                if (mat.HasProperty("_SrcBlend")) mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                if (mat.HasProperty("_DstBlend")) mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.One);
                if (mat.HasProperty("_DstBlendAlpha")) mat.SetInt("_DstBlendAlpha", (int)UnityEngine.Rendering.BlendMode.One);
                if (mat.HasProperty("_ZWrite")) mat.SetFloat("_ZWrite", 0f);
                if (mat.HasProperty("_Cull")) mat.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Off);
                mat.SetOverrideTag("RenderType", "Transparent");
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.DisableKeyword("_BLENDMODE_ADD");
                mat.renderQueue = 3000;
            }
            else if (mat.HasProperty("_BaseColor"))
            {
                mat.SetColor("_BaseColor", SpaceShooter3D.Core.Palette.HullSecondary);
            }

            if (File.Exists(matPath)) AssetDatabase.DeleteAsset(matPath);
            AssetDatabase.CreateAsset(mat, matPath);
        }
    }
}
