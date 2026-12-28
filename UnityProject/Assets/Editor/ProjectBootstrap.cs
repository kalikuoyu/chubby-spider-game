#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace ChubbySpider.EditorTools
{
    [InitializeOnLoad]
    public static class ProjectBootstrap
    {
        static ProjectBootstrap()
        {
            EditorApplication.delayCall += EnsureProjectReady;
        }

        [MenuItem("Chubby Spider/Prepare Project")]
        public static void EnsureProjectReady()
        {
            EnsureFolders();
            EnsureUrpAsset();
            EnsureMainScene();
            PlayerSettings.activeInputHandler = PlayerSettings.ActiveInputHandler.Both;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.companyName = "Chubby Spider Studio";
            PlayerSettings.productName = "胖蛛侠";
            AssetDatabase.SaveAssets();
        }

        private static void EnsureFolders()
        {
            if (!Directory.Exists("Assets/Scenes")) Directory.CreateDirectory("Assets/Scenes");
            if (!Directory.Exists("Assets/Settings")) Directory.CreateDirectory("Assets/Settings");
            AssetDatabase.Refresh();
        }

        private static void EnsureUrpAsset()
        {
            var existing = GraphicsSettings.defaultRenderPipeline as UniversalRenderPipelineAsset;
            if (existing == null)
            {
                var renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                renderer.name = "ChubbySpider_Renderer";
                AssetDatabase.CreateAsset(renderer, "Assets/Settings/ChubbySpider_Renderer.asset");
                var pipeline = UniversalRenderPipelineAsset.Create(renderer);
                pipeline.name = "ChubbySpider_URP";
                pipeline.supportsHDR = true;
                pipeline.supportsCameraDepthTexture = true;
                pipeline.supportsCameraOpaqueTexture = true;
                pipeline.mainLightShadowmapResolution = 2048;
                pipeline.shadowDistance = 160f;
                pipeline.shadowCascadeCount = 4;
                pipeline.msaaSampleCount = 4;
                pipeline.maxAdditionalLightsCount = 4;
                AssetDatabase.CreateAsset(pipeline, "Assets/Settings/ChubbySpider_URP.asset");
                GraphicsSettings.defaultRenderPipeline = pipeline;
                QualitySettings.renderPipeline = pipeline;
            }
            else
            {
                QualitySettings.renderPipeline = existing;
            }
            AssetDatabase.SaveAssets();
        }

        private static void EnsureMainScene()
        {
            const string scenePath = "Assets/Scenes/Main.unity";
            if (!File.Exists(scenePath))
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var root = new GameObject("RuntimeBootstrap");
                root.AddComponent<RuntimeBootstrap>();
                EditorSceneManager.SaveScene(scene, scenePath);
            }
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(scenePath, true)
            };
            AssetDatabase.SaveAssets();
        }
    }
}
#endif
