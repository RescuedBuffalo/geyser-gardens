using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GeyserGardens.Editor
{
    public static class GeyserGardensBuildPipeline
    {
        private const string BuildPathEnvironmentVariable =
            "GEYSER_GARDENS_BUILD_PATH";

        private const string DefaultBuildPath =
            "Builds/WindowsDevelopment/GeyserGardens.exe";

        [MenuItem("Geyser Gardens/Build/Windows Development")]
        public static void BuildWindowsDevelopment()
        {
            string requestedPath =
                Environment.GetEnvironmentVariable(
                    BuildPathEnvironmentVariable);
            string buildPath = string.IsNullOrWhiteSpace(requestedPath)
                ? DefaultBuildPath
                : requestedPath;
            buildPath = Path.GetFullPath(buildPath);

            string directory = Path.GetDirectoryName(buildPath);
            if (string.IsNullOrWhiteSpace(directory))
            {
                throw new BuildFailedException(
                    $"Could not resolve a build directory from '{buildPath}'.");
            }

            Directory.CreateDirectory(directory);

            string[] scenes = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .ToArray();
            if (scenes.Length == 0)
            {
                throw new BuildFailedException(
                    "No enabled scenes are present in Editor Build Settings.");
            }

            BuildReport report = BuildPipeline.BuildPlayer(
                new BuildPlayerOptions
                {
                    scenes = scenes,
                    locationPathName = buildPath,
                    target = BuildTarget.StandaloneWindows64,
                    options =
                        BuildOptions.Development |
                        BuildOptions.StrictMode
                });

            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new BuildFailedException(
                    "Geyser Gardens Windows development build failed: " +
                    $"{report.summary.result} with " +
                    $"{report.summary.totalErrors} errors.");
            }

            Debug.Log(
                "[GeyserGardensBuild] Windows development build succeeded at " +
                $"{buildPath} ({report.summary.totalSize} bytes).");
        }

        [MenuItem("Geyser Gardens/Validate/Configured Scenes")]
        public static void ValidateConfiguredScenes()
        {
            string[] scenes = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .ToArray();
            if (scenes.Length == 0)
            {
                throw new BuildFailedException(
                    "No enabled scenes are present in Editor Build Settings.");
            }

            int gameObjectCount = 0;
            foreach (string scenePath in scenes)
            {
                Scene scene = EditorSceneManager.OpenScene(
                    scenePath,
                    OpenSceneMode.Single);
                int missingScripts = 0;
                foreach (GameObject root in scene.GetRootGameObjects())
                {
                    Transform[] children =
                        root.GetComponentsInChildren<Transform>(true);
                    gameObjectCount += children.Length;
                    foreach (Transform child in children)
                    {
                        missingScripts +=
                            GameObjectUtility
                                .GetMonoBehavioursWithMissingScriptCount(
                                    child.gameObject);
                    }
                }

                if (missingScripts > 0)
                {
                    throw new BuildFailedException(
                        $"Scene '{scenePath}' contains " +
                        $"{missingScripts} missing scripts.");
                }
            }

            Debug.Log(
                "[GeyserGardensBuild] Scene integrity passed for " +
                $"{scenes.Length} configured scene(s) and " +
                $"{gameObjectCount} GameObjects; no missing scripts.");
        }
    }
}
