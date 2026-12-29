using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ToolTemplates.Workflow
{
    /// <summary>Builds enabled scenes to a fresh folder for the current desktop target.</summary>
    public static class BuildExample
    {
        public const string HookKey = "ToolTemplates.Build.Report";


        [MenuItem("Tools/Templates/Build Desktop Player")]
        private static void Build()
        {
            BuildTarget target = EditorUserBuildSettings.activeBuildTarget;
            string extension;

            switch (target)
            {
                case BuildTarget.StandaloneWindows64:
                    extension = ".exe";
                    break;
                case BuildTarget.StandaloneOSX:
                    extension = ".app";
                    break;
                case BuildTarget.StandaloneLinux64:
                    extension = ".x86_64";
                    break;
                default:
                    Debug.LogWarning("Select a Windows x64, macOS or Linux desktop target first.");
                    return;
            }

            string[] paths = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray();

            if (paths.Length == 0 || paths.Any(path => !File.Exists(path)))
            {
                Debug.LogError("Check the enabled scenes in Build Settings or the active build profile.");
                return;
            }

            string directory = EditorUtility.OpenFolderPanel("Choose a build directory outside Assets", "", "");

            if (directory.Length == 0)
                return;

            string pathRoot = Path.GetFullPath(directory).Replace('\\', '/').TrimEnd('/') + "/";

            if (pathRoot.StartsWith(Application.dataPath + "/", StringComparison.OrdinalIgnoreCase))
            {
                Debug.LogWarning("Choose a destination outside Assets.");
                return;
            }

            string output = Path.Combine(directory, "Build-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"));

            if (Directory.Exists(output))
                return;

            Directory.CreateDirectory(output);
            SessionState.SetBool(HookKey, true);

            try
            {
                BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = paths,
                    target = target,
                    locationPathName = Path.Combine(output, "Game" + extension),
                    options = BuildOptions.Development
                });

                Debug.Log($"Build result: {report.summary.result}");
            }
            finally
            {
                SessionState.EraseBool(HookKey);
            }
        }
    }

    /// <summary>Limits sample build callbacks to builds started by the example command.</summary>
    public class BuildChecks : IPreprocessBuildWithReport, IPostprocessBuildWithReport
    {
        public int callbackOrder => 0;


        public void OnPreprocessBuild(BuildReport report)
        {
            if (SessionState.GetBool(BuildExample.HookKey, false) && string.IsNullOrWhiteSpace(PlayerSettings.productName))
                throw new BuildFailedException("Enter a product name.");
        }

        public void OnPostprocessBuild(BuildReport report)
        {
            if (SessionState.GetBool(BuildExample.HookKey, false))
                Debug.Log($"Output: {report.summary.outputPath} ({report.summary.totalSize} bytes)");
        }
    }
}
