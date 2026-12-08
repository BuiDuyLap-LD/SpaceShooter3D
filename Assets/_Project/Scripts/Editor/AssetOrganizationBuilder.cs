using System.IO;
using SpaceShooter3D.VFX;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SpaceShooter3D.Editor
{
    public static class AssetOrganizationBuilder
    {
        public static void OrganizeAndBuildLevel1Backdrop()
        {
            // 1. Ensure two separate top-level folders: 01_Spaceships & 02_Backgrounds
            EnsureFolder("Assets/_Project/01_Spaceships/Prefabs/Player");
            EnsureFolder("Assets/_Project/01_Spaceships/Prefabs/Enemies");
            EnsureFolder("Assets/_Project/01_Spaceships/Prefabs/Bosses");
            EnsureFolder("Assets/_Project/01_Spaceships/Materials");

            EnsureFolder("Assets/_Project/02_Backgrounds/Level_01_EarthOrbit/Materials");
            EnsureFolder("Assets/_Project/02_Backgrounds/Level_01_EarthOrbit/Prefabs");

            // 2. Move ship prefabs into 01_Spaceships (preserving GUIDs)
            MoveIfExists("Assets/_Project/Prefabs/Player/PF_PlayerShip.prefab", "Assets/_Project/01_Spaceships/Prefabs/Player/PF_PlayerShip.prefab");
            MoveIfExists("Assets/_Project/Prefabs/Player/PF_AttackDrone.prefab", "Assets/_Project/01_Spaceships/Prefabs/Player/PF_AttackDrone.prefab");
            MoveIfExists("Assets/_Project/Prefabs/Enemies/PF_EnemyScout.prefab", "Assets/_Project/01_Spaceships/Prefabs/Enemies/PF_EnemyScout.prefab");
            MoveIfExists("Assets/_Project/Prefabs/Enemies/PF_EnemyStriker.prefab", "Assets/_Project/01_Spaceships/Prefabs/Enemies/PF_EnemyStriker.prefab");
            MoveIfExists("Assets/_Project/Prefabs/Enemies/PF_EnemyHeavy.prefab", "Assets/_Project/01_Spaceships/Prefabs/Enemies/PF_EnemyHeavy.prefab");
            MoveIfExists("Assets/_Project/Prefabs/Bosses/PF_BossMothership.prefab", "Assets/_Project/01_Spaceships/Prefabs/Bosses/PF_BossMothership.prefab");

            // 3. Create URP Transparent Unlit materials from 2D Space Kit textures
            string matDir = "Assets/_Project/02_Backgrounds/Level_01_EarthOrbit/Materials";
            Material earthMat = CreateTransparentBgMat($"{matDir}/M_Bg_Earthlike1.mat", "Assets/2D Space Kit/Background Elements/Planets/Earthlike 1.png", new Color(0.95f, 0.98f, 1f, 1f));
            Material neb1Mat = CreateTransparentBgMat($"{matDir}/M_Bg_Nebula1.mat", "Assets/2D Space Kit/Background Elements/Dust and Nebulae/Nebula 1.png", new Color(0.72f, 0.45f, 0.85f, 0.42f));
            Material neb2Mat = CreateTransparentBgMat($"{matDir}/M_Bg_Nebula2.mat", "Assets/2D Space Kit/Background Elements/Dust and Nebulae/Nebula 2.png", new Color(0.38f, 0.65f, 1f, 0.48f));
            Material dustMat = CreateTransparentBgMat($"{matDir}/M_Bg_DustCloud1.mat", "Assets/2D Space Kit/Background Elements/Dust and Nebulae/DustCloud 1.png", new Color(0.55f, 0.72f, 0.95f, 0.28f));

            Material[] astMats =
            {
                CreateTransparentBgMat($"{matDir}/M_Bg_Asteroid1.mat", "Assets/2D Space Kit/Asteroids/Asteroid 1.png", new Color(0.75f, 0.78f, 0.85f, 0.85f)),
                CreateTransparentBgMat($"{matDir}/M_Bg_Asteroid2.mat", "Assets/2D Space Kit/Asteroids/Asteroid 2.png", new Color(0.70f, 0.74f, 0.82f, 0.85f)),
                CreateTransparentBgMat($"{matDir}/M_Bg_Asteroid3.mat", "Assets/2D Space Kit/Asteroids/Asteroid 3.png", new Color(0.72f, 0.76f, 0.84f, 0.85f)),
                CreateTransparentBgMat($"{matDir}/M_Bg_Asteroid4.mat", "Assets/2D Space Kit/Asteroids/Asteroid 4.png", new Color(0.68f, 0.72f, 0.80f, 0.85f)),
            };

            // 4. Build Level 1 Space Backdrop Prefab
            GameObject bgRoot = new GameObject("PF_Bg_Level01_EarthOrbit");
            bgRoot.AddComponent<SpaceEnvironment>();

            CreateBgQuad("Bg_Nebula_2", bgRoot.transform, neb2Mat, new Vector3(1.8f, -13.5f, 1.5f), 22f);
            CreateBgQuad("Bg_Nebula_1", bgRoot.transform, neb1Mat, new Vector3(-2.4f, -12.2f, 6.5f), 20f);
            CreateBgQuad("Bg_DustCloud", bgRoot.transform, dustMat, new Vector3(0f, -11.0f, -2.0f), 19f);
            CreateBgQuad("Bg_Planet", bgRoot.transform, earthMat, new Vector3(2.8f, -9.8f, -5.2f), 14.5f);

            Vector3[] astPos =
            {
                new Vector3(-4.5f, -6.8f, 7.5f),
                new Vector3(4.2f, -7.2f, 2.0f),
                new Vector3(-2.8f, -7.6f, -4.5f),
                new Vector3(3.1f, -6.5f, 11.0f)
            };
            float[] astScales = { 1.15f, 0.9f, 1.35f, 0.8f };
            for (int i = 0; i < astPos.Length; i++)
            {
                CreateBgQuad($"Bg_Asteroid_{i + 1}", bgRoot.transform, astMats[i], astPos[i], astScales[i]);
            }

            string bgPrefabPath = "Assets/_Project/02_Backgrounds/Level_01_EarthOrbit/Prefabs/PF_Bg_Level01_EarthOrbit.prefab";
            GameObject bgPrefab = PrefabUtility.SaveAsPrefabAsset(bgRoot, bgPrefabPath);
            Object.DestroyImmediate(bgRoot);

            // 5. Replace old SpaceEnvironment in MainGame.unity with PF_Bg_Level01_EarthOrbit
            var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainGame.unity", OpenSceneMode.Single);
            var oldEnv = Object.FindFirstObjectByType<SpaceEnvironment>();
            if (oldEnv != null)
            {
                Object.DestroyImmediate(oldEnv.gameObject);
            }
            PrefabUtility.InstantiatePrefab(bgPrefab);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[SpaceShooter3D] Organized 01_Spaceships & 02_Backgrounds and built Level 1 backdrop.");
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

        private static void MoveIfExists(string src, string dst)
        {
            if (File.Exists(src) && !File.Exists(dst))
            {
                string err = AssetDatabase.MoveAsset(src, dst);
                if (!string.IsNullOrEmpty(err))
                    Debug.LogWarning($"[AssetOrganizationBuilder] MoveAsset {src} -> {dst}: {err}");
            }
        }

        private static Material CreateTransparentBgMat(string matPath, string texPath, Color tint)
        {
            Shader s = Shader.Find("Universal Render Pipeline/Unlit");
            Material mat = new Material(s != null ? s : Shader.Find("Unlit/Transparent"));
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            if (tex != null) mat.SetTexture("_BaseMap", tex);
            mat.SetColor("_BaseColor", tint);

            // Configure URP Transparent surface
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;

            AssetDatabase.CreateAsset(mat, matPath);
            return mat;
        }

        private static void CreateBgQuad(string name, Transform parent, Material mat, Vector3 localPos, float scale)
        {
            GameObject q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            q.name = name;
            Object.DestroyImmediate(q.GetComponent<Collider>());
            q.transform.SetParent(parent, false);
            q.transform.localPosition = localPos;
            q.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            q.transform.localScale = new Vector3(scale, scale, 1f);

            var r = q.GetComponent<Renderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
        }
    }
}
