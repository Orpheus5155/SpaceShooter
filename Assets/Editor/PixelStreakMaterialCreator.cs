using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using System.IO;

namespace SpaceShooter.Editor
{
    public static class PixelStreakMaterialCreator
    {
        private const string MaterialsFolder = "Assets/Materials";

        [MenuItem("Tools/SpaceShooter/Create Pixel Streak Materials")] 
        public static void CreateMaterials()
        {
            var shader = Shader.Find("Custom/PixelStreaks");
            if (shader == null)
            {
                EditorUtility.DisplayDialog("PixelStreaks", "Shader 'Custom/PixelStreaks' not found. Make sure PixelStreaks.shader is imported.", "OK");
                return;
            }

            if (!AssetDatabase.IsValidFolder(MaterialsFolder))
            {
                AssetDatabase.CreateFolder("Assets", "Materials");
            }

            // Background multi-band streaks
            var bg = new Material(shader);
            bg.name = "PixelStreaks_Background";
            bg.SetColor("_Color", new Color(0.2f, 0.65f, 1f, 1f));
            bg.SetColor("_BackgroundColor", Color.black);
            bg.SetColor("_Tint", Color.white);
            bg.SetFloat("_SingleStreak", 0f);
            bg.SetFloat("_BandCount", 14f);
            bg.SetFloat("_Speed", 0.8f);
            bg.SetFloat("_Thickness", 0.04f);
            bg.SetFloat("_Glow", 0.10f);
            bg.SetFloat("_Intensity", 1.6f);
            bg.SetFloat("_NoiseAmount", 0.25f);
            bg.SetFloat("_Wobble", 0.06f);
            bg.SetFloat("_UseBackground", 1f);
            bg.SetFloat("_Rotation", 0f);
            bg.SetFloat("_HeadWidth", 0.12f);
            bg.SetFloat("_HeadBoost", 2.0f);

            var bgPath = Path.Combine(MaterialsFolder, bg.name + ".mat");
            AssetDatabase.CreateAsset(bg, bgPath);

            // Single streak bar
            var single = new Material(shader);
            single.name = "PixelStreaks_Single";
            single.SetColor("_Color", new Color(0.25f, 0.7f, 1f, 1f));
            single.SetColor("_BackgroundColor", Color.black);
            single.SetColor("_Tint", Color.white);
            single.SetFloat("_SingleStreak", 1f);
            single.SetFloat("_Speed", 1.2f);
            single.SetFloat("_Thickness", 0.06f);
            single.SetFloat("_Glow", 0.12f);
            single.SetFloat("_Intensity", 2.0f);
            single.SetFloat("_NoiseAmount", 0.15f);
            single.SetFloat("_Rotation", 0f);
            single.SetFloat("_HeadWidth", 0.18f);
            single.SetFloat("_HeadBoost", 2.4f);
            single.SetFloat("_UseBackground", 1f);

            var singlePath = Path.Combine(MaterialsFolder, single.name + ".mat");
            AssetDatabase.CreateAsset(single, singlePath);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog("PixelStreaks", "Created:\n- " + bgPath + "\n- " + singlePath, "OK");
        }
    }
}
#endif
