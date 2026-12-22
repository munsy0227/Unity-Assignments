using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FallenBell.Editor
{
    public static class BellBuild
    {
        private const string Prefab = "Assets/Bell/Prefabs/FallenBell.prefab";
        private const string World = "Assets/Resources/Bell/World/";
        private static readonly string[] Scenes = new[] { "Vespers" }.Concat(Course.Scenes)
            .Select(name => "Assets/Scenes/" + name + ".unity").ToArray();

        [MenuItem("Bell of the Fallen/Refresh game scenes")]
        public static void Setup()
        {
            Scene active = SceneManager.GetActiveScene();
            if (SceneManager.sceneCount != 1 || active.isDirty || EditorApplication.isPlayingOrWillChangePlaymode
                || (!Scenes.Contains(active.path) && active.path != "Assets/Scenes/SampleScene.unity"))
            {
                throw new InvalidOperationException("Save your work and open only the title or a game scene before setup.");
            }
            foreach (string scenePath in Scenes)
            {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) == null)
                {
                    throw new FileNotFoundException(scenePath);
                }
            }
            if (!AssetDatabase.IsValidFolder("Assets/Bell/Prefabs"))
            {
                AssetDatabase.CreateFolder("Assets/Bell", "Prefabs");
            }
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefab);
            if (prefab == null)
            {
                var root = new GameObject("FallenBell", typeof(BellGame));
                prefab = PrefabUtility.SaveAsPrefabAsset(root, Prefab);
                UnityEngine.Object.DestroyImmediate(root);
            }
            foreach (string scenePath in Scenes.Reverse())
            {
                Scene scene = EditorSceneManager.OpenScene(scenePath);
                var roots = scene.GetRootGameObjects();
                if (!roots.Any(obj => obj.GetComponent<BellGame>() != null))
                {
                    PrefabUtility.InstantiatePrefab(prefab, scene);
                }
                var preview = roots.FirstOrDefault(obj => obj.name == "Backdrop (Editor Preview)");
                if (preview == null)
                {
                    preview = new GameObject("Backdrop (Editor Preview)", typeof(SpriteRenderer));
                    preview.tag = "EditorOnly";
                }
                string path = World + scene.name + ".png";
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                if (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.SaveAndReimport();
                }
                var backdrop = preview.GetComponent<SpriteRenderer>();
                backdrop.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                backdrop.sortingOrder = -1000;
                var camera = roots.Select(obj => obj.GetComponent<Camera>()).First(cam => cam != null);
                camera.orthographic = true;
                camera.orthographicSize = 5f;
                camera.backgroundColor = new Color(0.018f, 0.032f, 0.058f);
                float height = backdrop.sprite.bounds.size.y;
                preview.transform.localScale = Vector3.one * (10.06f / height);
                if (!EditorSceneManager.SaveScene(scene))
                {
                    throw new InvalidOperationException("Could not save " + scenePath);
                }
            }
            EditorBuildSettings.scenes = Scenes.Select(path => new EditorBuildSettingsScene(path, true)).ToArray();
            PlayerSettings.companyName = "Munsy0227";
            PlayerSettings.productName = "Bell of the Fallen";
            PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, "com.munsy0227.bellofthefallen");
            PlayerSettings.defaultScreenWidth = 1600;
            PlayerSettings.defaultScreenHeight = 900;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = false;
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(World + "Sigil.png");
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Application);
            AssetDatabase.SaveAssets();
            Debug.Log("Bell | Setup complete. " + string.Join(", ", Scenes));
        }

        [MenuItem("Bell of the Fallen/Build/Linux")]
        public static void Linux()
        {
            Build(BuildTarget.StandaloneLinux64, false);
        }

        [MenuItem("Bell of the Fallen/Build/Windows")]
        public static void Windows()
        {
            Build(BuildTarget.StandaloneWindows64, false);
        }

        public static void VerifyLinux()
        {
            Build(BuildTarget.StandaloneLinux64, true);
        }

        public static void VerifyWindows()
        {
            Build(BuildTarget.StandaloneWindows64, true);
        }

        private static void Build(BuildTarget target, bool testPlayer)
        {
            if (!EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).SequenceEqual(Scenes))
            {
                throw new BuildFailedException("The title and all three chapters must be enabled in story order.");
            }
            bool windows = target == BuildTarget.StandaloneWindows64;
            string suffix = (testPlayer ? "QA-" : "") + (windows ? "Windows" : "Linux");
            string output = Path.GetFullPath("Builds/" + suffix + "/BellOfTheFallen" + (windows ? ".exe" : ".x86_64"));
            var options = new BuildPlayerOptions
            {
                scenes = Scenes,
                locationPathName = output,
                target = target,
                extraScriptingDefines = testPlayer ? new[] { "BELL_REHEARSAL" } : Array.Empty<string>(),
                options = BuildOptions.CompressWithLz4
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            var summary = report.summary;
            if (summary.result != BuildResult.Succeeded || summary.totalErrors > 0)
            {
                throw new BuildFailedException($"Failed {target}, {summary.result}, {summary.totalErrors} errors");
            }
            Debug.Log($"Bell | Built {suffix}, {summary.totalSize} bytes, {summary.totalWarnings} warnings");
        }
    }
}
