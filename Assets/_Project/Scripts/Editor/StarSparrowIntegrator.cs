using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SpaceShooter3D.Editor
{
    public static class StarSparrowIntegrator
    {
        public static void Integrate()
        {
            var cyanMat = LoadMat("Assets/StarSparrow/Materials/StarSparrow_Cyan.mat");
            var redMat = LoadMat("Assets/StarSparrow/Materials/StarSparrow_Red.mat");
            var orangeMat = LoadMat("Assets/StarSparrow/Materials/StarSparrow_Orange.mat");
            var blackMat = LoadMat("Assets/StarSparrow/Materials/StarSparrow_Black.mat");
            var purpleMat = LoadMat("Assets/StarSparrow/Materials/StarSparrow_Purple.mat");

            SwapVisual(
                "Assets/_Project/01_Spaceships/Prefabs/Player/PF_PlayerShip.prefab",
                "Assets/StarSparrow/Prefabs/ModularExamples/StarSparrow1.prefab",
                cyanMat,
                0.14f,
                Vector3.zero);

            SwapVisual(
                "Assets/_Project/01_Spaceships/Prefabs/Player/PF_AttackDrone.prefab",
                "Assets/StarSparrow/Prefabs/Modules/StarSparrow_Plasma.prefab",
                cyanMat,
                0.18f,
                Vector3.zero);

            SwapVisual(
                "Assets/_Project/01_Spaceships/Prefabs/Enemies/PF_EnemyScout.prefab",
                "Assets/StarSparrow/Prefabs/ModularExamples/StarSparrow5.prefab",
                redMat,
                0.11f,
                new Vector3(0f, 180f, 0f));

            SwapVisual(
                "Assets/_Project/01_Spaceships/Prefabs/Enemies/PF_EnemyStriker.prefab",
                "Assets/StarSparrow/Prefabs/ModularExamples/StarSparrow12.prefab",
                orangeMat,
                0.13f,
                new Vector3(0f, 180f, 0f));

            SwapVisual(
                "Assets/_Project/01_Spaceships/Prefabs/Enemies/PF_EnemyHeavy.prefab",
                "Assets/StarSparrow/Prefabs/ModularExamples/StarSparrow20.prefab",
                blackMat,
                0.16f,
                new Vector3(0f, 180f, 0f));

            SwapVisual(
                "Assets/_Project/01_Spaceships/Prefabs/Bosses/PF_BossMothership.prefab",
                "Assets/StarSparrow/Prefabs/ModularExamples/StarSparrow38.prefab",
                purpleMat,
                0.34f,
                new Vector3(0f, 180f, 0f));

            // Save open MainGame scene so prefab instance updates cleanly
            var activeScene = EditorSceneManager.GetActiveScene();
            if (activeScene.IsValid())
            {
                EditorSceneManager.MarkSceneDirty(activeScene);
                EditorSceneManager.SaveScene(activeScene);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[SpaceShooter3D] StarSparrow models integrated into all ship prefabs.");
        }

        private static Material LoadMat(string path)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
                Debug.LogWarning($"[StarSparrowIntegrator] Missing material: {path}");
            return mat;
        }

        private static void SwapVisual(string targetPrefabPath, string modelPrefabPath, Material overrideMat, float uniformScale, Vector3 localEuler)
        {
            GameObject modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(modelPrefabPath);
            if (modelAsset == null)
            {
                Debug.LogError($"[StarSparrowIntegrator] Missing model prefab: {modelPrefabPath}");
                return;
            }

            GameObject root = PrefabUtility.LoadPrefabContents(targetPrefabPath);
            try
            {
                Transform oldVisual = root.transform.Find("VisualModel");
                if (oldVisual != null)
                {
                    Object.DestroyImmediate(oldVisual.gameObject);
                }

                GameObject newVisual = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset, root.transform);
                newVisual.name = "VisualModel";
                newVisual.transform.localPosition = Vector3.zero;
                newVisual.transform.localRotation = Quaternion.Euler(localEuler);
                newVisual.transform.localScale = Vector3.one * uniformScale;

                // Remove any nested colliders on visual mesh so root trigger collider remains sole hitbox
                foreach (var col in newVisual.GetComponentsInChildren<Collider>(true))
                {
                    Object.DestroyImmediate(col);
                }

                if (overrideMat != null)
                {
                    foreach (var r in newVisual.GetComponentsInChildren<Renderer>(true))
                    {
                        r.sharedMaterial = overrideMat;
                    }
                }

                PrefabUtility.SaveAsPrefabAsset(root, targetPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }
    }
}
