// ---------------------------------------------------------------------------
// BuildScript.cs
// ---------------------------------------------------------------------------
// Unity Editor build script for automated multi-platform builds:
// - Windows (StandaloneWindows64)
// - macOS (StandaloneOSX)
// - Linux (StandaloneLinux64)
// - WebGL
// ---------------------------------------------------------------------------

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;

namespace GameCore.Editor
{
    public static class BuildScript
    {
        private static readonly string[] Scenes = new string[]
        {
            "Assets/Scenes/MainMenu.unity",
            "Assets/Scenes/Level1.unity",
            "Assets/Scenes/Level2.unity",
            "Assets/Scenes/Level3.unity"
        };

        private static string GetBuildOutputDirectory()
        {
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Builds");
            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }
            return outputDir;
        }

        [MenuItem("Build/Build All Platforms")]
        public static void BuildAll()
        {
            Debug.Log("Starting build for all platforms...");
            BuildWindows();
            BuildMacOS();
            BuildLinux();
            BuildWebGL();
            Debug.Log("All builds completed.");
        }

        [MenuItem("Build/Build Windows x64")]
        public static void BuildWindows()
        {
            string dir = Path.Combine(GetBuildOutputDirectory(), "Windows");
            string path = Path.Combine(dir, "FPSProject.exe");
            RunBuild(path, BuildTarget.StandaloneWindows64, BuildOptions.None);
        }

        [MenuItem("Build/Build macOS")]
        public static void BuildMacOS()
        {
            string dir = Path.Combine(GetBuildOutputDirectory(), "MacOS");
            string path = Path.Combine(dir, "FPSProject.app");
            RunBuild(path, BuildTarget.StandaloneOSX, BuildOptions.None);
        }

        [MenuItem("Build/Build Linux x64")]
        public static void BuildLinux()
        {
            string dir = Path.Combine(GetBuildOutputDirectory(), "Linux");
            string path = Path.Combine(dir, "FPSProject.x86_64");
            RunBuild(path, BuildTarget.StandaloneLinux64, BuildOptions.None);
        }

        [MenuItem("Build/Build WebGL")]
        public static void BuildWebGL()
        {
            string dir = Path.Combine(GetBuildOutputDirectory(), "WebGL");
            RunBuild(dir, BuildTarget.WebGL, BuildOptions.None);
        }

        private static void RunBuild(string targetPath, BuildTarget target, BuildOptions options)
        {
            // Ensure target directory exists
            string parentDir = Path.GetDirectoryName(targetPath);
            if (!string.IsNullOrEmpty(parentDir) && !Directory.Exists(parentDir))
            {
                Directory.CreateDirectory(parentDir);
            }

            BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions
            {
                scenes = Scenes,
                locationPathName = targetPath,
                target = target,
                options = options
            };

            Debug.Log($"Building for {target} at {targetPath}...");
            BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"Build succeeded for {target}! Size: {summary.totalSize} bytes, Time: {summary.totalTime.TotalSeconds:F2}s");
            }
            else if (summary.result == BuildResult.Failed)
            {
                Debug.LogError($"Build failed for {target}: {summary.totalErrors} errors.");
            }
        }
    }
}
#endif
