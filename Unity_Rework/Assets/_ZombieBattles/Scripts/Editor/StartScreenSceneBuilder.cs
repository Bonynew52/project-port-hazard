using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using ZombieBattles.Presentation.Scenes;

namespace ZombieBattles.EditorTools
{
    public static class StartScreenSceneBuilder
    {
        private const string ScenePath = "Assets/_ZombieBattles/Scenes/ProvisionalStartScreen.unity";
        private const string SplashResourcePath = "StartScreen/splashPage_iphone";

        [MenuItem("ZombieBattles/Build Provisional Start Screen")]
        public static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "ProvisionalStartScreen";

            var cameraObject = new GameObject("Main Camera", typeof(Camera));
            var camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.orthographic = true;
            cameraObject.tag = "MainCamera";

            var presenterObject = new GameObject("StartScreenPresenter", typeof(StartScreenPresenter));
            var serializedPresenter = new SerializedObject(presenterObject.GetComponent<StartScreenPresenter>());
            serializedPresenter.FindProperty("splashResourcePath").stringValue = SplashResourcePath;
            serializedPresenter.ApplyModifiedPropertiesWithoutUndo();

            var sceneDirectory = Path.GetDirectoryName(ScenePath);
            if (!string.IsNullOrEmpty(sceneDirectory))
            {
                Directory.CreateDirectory(sceneDirectory);
            }
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings("Assets/_ZombieBattles/Scenes/Boot.unity");
            AddSceneToBuildSettings(ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void AddSceneToBuildSettings(string path)
        {
            var scenes = EditorBuildSettings.scenes;
            foreach (var scene in scenes)
            {
                if (scene.path == path)
                {
                    return;
                }
            }

            var updated = new EditorBuildSettingsScene[scenes.Length + 1];
            scenes.CopyTo(updated, 0);
            updated[updated.Length - 1] = new EditorBuildSettingsScene(path, true);
            EditorBuildSettings.scenes = updated;
        }
    }
}
