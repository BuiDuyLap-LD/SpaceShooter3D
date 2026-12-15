using UnityEditor;
using UnityEngine;

namespace SpaceShooter3D.Editor
{
    public static class PolyAnarchyUrpConverter
    {
        public static void ConvertAll()
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            Shader urpParticleUnlit = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (urpLit == null)
            {
                Debug.LogError("[PolyAnarchyUrpConverter] Could not find Universal Render Pipeline/Lit shader.");
                return;
            }

            string[] matGuids = AssetDatabase.FindAssets("t:Material", new[] { "Assets/PolyAnarchy" });
            int converted = 0;

            foreach (string guid in matGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (mat == null || mat.shader == null) continue;

                string shaderName = mat.shader.name;
                if (shaderName == "Universal Render Pipeline/Lit" || shaderName == "Universal Render Pipeline/Particles/Unlit")
                    continue;

                if (shaderName.Contains("Particle") && urpParticleUnlit != null)
                {
                    Texture mainTex = mat.HasProperty("_MainTex") ? mat.GetTexture("_MainTex") : null;
                    Color tint = mat.HasProperty("_TintColor") ? mat.GetColor("_TintColor") : Color.white;
                    mat.shader = urpParticleUnlit;
                    if (mainTex != null) mat.SetTexture("_BaseMap", mainTex);
                    mat.SetColor("_BaseColor", tint);
                    mat.SetFloat("_Surface", 1f);
                    EditorUtility.SetDirty(mat);
                    converted++;
                    continue;
                }

                Texture baseTex = mat.HasProperty("_MainTex") ? mat.GetTexture("_MainTex") : null;
                Texture bumpTex = mat.HasProperty("_BumpMap") ? mat.GetTexture("_BumpMap") : null;
                Texture metalTex = mat.HasProperty("_MetallicMap") ? mat.GetTexture("_MetallicMap") :
                                   (mat.HasProperty("_MetallicGlossMap") ? mat.GetTexture("_MetallicGlossMap") : null);
                Texture emisTex = mat.HasProperty("_EmissionMap") ? mat.GetTexture("_EmissionMap") : null;
                float glossVal = mat.HasProperty("_GlossValue") ? mat.GetFloat("_GlossValue") : 0.65f;
                float emisVal = mat.HasProperty("_EmissionValue") ? mat.GetFloat("_EmissionValue") : 1.5f;
                Color baseCol = baseTex != null ? Color.white : (mat.HasProperty("_AlbedoColor1") ? mat.GetColor("_AlbedoColor1") : Color.white);

                mat.shader = urpLit;
                mat.SetColor("_BaseColor", baseCol);
                if (baseTex != null) mat.SetTexture("_BaseMap", baseTex);

                if (bumpTex != null)
                {
                    mat.SetTexture("_BumpMap", bumpTex);
                    mat.EnableKeyword("_NORMALMAP");
                }

                if (metalTex != null)
                {
                    mat.SetTexture("_MetallicGlossMap", metalTex);
                    mat.EnableKeyword("_METALLICSPECGLOSSMAP");
                    mat.SetFloat("_Smoothness", Mathf.Clamp01(glossVal));
                }
                else
                {
                    mat.SetFloat("_Metallic", 0.35f);
                    mat.SetFloat("_Smoothness", 0.6f);
                }

                if (emisTex != null)
                {
                    mat.SetTexture("_EmissionMap", emisTex);
                    mat.EnableKeyword("_EMISSION");
                    mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                    mat.SetColor("_EmissionColor", Color.white * Mathf.Clamp(emisVal * 0.45f, 1.0f, 2.2f));
                }

                EditorUtility.SetDirty(mat);
                converted++;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[PolyAnarchyUrpConverter] Converted {converted} PolyAnarchy materials to URP.");
        }
    }
}
