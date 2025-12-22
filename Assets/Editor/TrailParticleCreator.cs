using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

namespace SpaceShooter.Editor
{
    public static class TrailParticleCreator
    {
        private const string PrefabsFolder = "Assets/Prefabs";
        private const string MaterialsFolder = "Assets/Materials";
        private const string TrailTexturePath = "Assets/Texture/Trail/trail.png";

        [MenuItem("Tools/SpaceShooter/Create Trail Particle Prefab")] 
        public static void CreateTrailEmitterPrefab()
        {
            // Validate texture
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(TrailTexturePath);
            if (tex == null)
            {
                EditorUtility.DisplayDialog("Trail Texture Missing",
                    $"Could not find texture at:\n{TrailTexturePath}\nPlease ensure the file exists.", "OK");
                return;
            }

            // Ensure folders
            if (!AssetDatabase.IsValidFolder(PrefabsFolder))
                AssetDatabase.CreateFolder("Assets", "Prefabs");
            if (!AssetDatabase.IsValidFolder(MaterialsFolder))
                AssetDatabase.CreateFolder("Assets", "Materials");

            // Create trail material
            var trailMat = new Material(Shader.Find("Sprites/Default"));
            trailMat.name = "TrailMaterial";
            trailMat.SetTexture("_MainTex", tex);
            trailMat.SetColor("_Color", Color.white);
            var trailMatPath = Path.Combine(MaterialsFolder, trailMat.name + ".mat");
            AssetDatabase.CreateAsset(trailMat, trailMatPath);

            // Create GameObject
            var go = new GameObject("TrailEmitter");
            var ps = go.AddComponent<ParticleSystem>();
            var psr = go.GetComponent<ParticleSystemRenderer>();

            // Configure ParticleSystem basic emission
            var main = ps.main;
            main.loop = true;
            main.startLifetime = 1.5f;
            main.startSpeed = 2.0f;
            main.startSize = 0.2f;
            main.startRotation3D = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 30f;

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 10f;
            shape.radius = 0.1f;

            // Trails module
            var trails = ps.trails;
            trails.enabled = true;
            trails.mode = ParticleSystemTrailMode.Ribbon;
            trails.ribbonCount = 12;
            trails.lifetime = 0.8f;
            trails.minVertexDistance = 0.05f;
            trails.worldSpace = true;
            trails.textureMode = ParticleSystemTrailTextureMode.Stretch;

            // Color over lifetime for soft fade
            var colorOverLifetime = ps.colorOverLifetime;
            colorOverLifetime.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] {
                    new GradientColorKey(new Color(0.2f,0.7f,1f), 0f),
                    new GradientColorKey(new Color(0.1f,0.4f,0.9f), 1f)
                },
                new[] {
                    new GradientAlphaKey(1f, 0f),
                    new GradientAlphaKey(0f, 1f)
                }
            );
            colorOverLifetime.color = new ParticleSystem.MinMaxGradient(grad);

            // Renderer settings
            psr.material = trailMat;
            psr.renderMode = ParticleSystemRenderMode.Billboard;
            psr.sortMode = ParticleSystemSortMode.Distance;
            psr.alignment = ParticleSystemRenderSpace.View;

            // Save as prefab
            var prefabPath = Path.Combine(PrefabsFolder, "TrailEmitter.prefab");
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, prefabPath);

            Object.DestroyImmediate(go);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorGUIUtility.PingObject(prefab);
            EditorUtility.DisplayDialog("Trail Emitter Created",
                $"Created:\n- {trailMatPath}\n- {prefabPath}\n\nDrag 'TrailEmitter.prefab' into a scene.", "OK");
        }
    }
}
#endif
