using System.IO;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Jackstone.EditorTools
{
    public static class Week18Release
    {
        public const string Version = "1.0.0";
        public const int VersionCode = 8;

        private const string BuildFolder = "Builds";
        private const string ApkName = "J1_Jackstone_1.0.0.apk";
        private const string AabName = "J1_Jackstone_1.0.0.aab";
        private const string EvidenceFolder = "docs/MAURICIO_Shandy_23-10039_Jackstone/Week_18/Evidence";

        private static bool running;

        [MenuItem("Tools/Week 18/Apply Final Settings")]
        public static void ApplySettings()
        {
            PlayerSettings.bundleVersion = Version;
            PlayerSettings.Android.bundleVersionCode = VersionCode;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.mauricio.jackstone");
            PlayerSettings.companyName = "Shandy Mauricio";
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorApplication.ExecuteMenuItem("File/Save Project");
            AssetDatabase.SaveAssets();

            Debug.Log($"[Week18] product={PlayerSettings.productName} version={PlayerSettings.bundleVersion} " +
                      $"code={PlayerSettings.Android.bundleVersionCode} " +
                      $"id={PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Android)}");
        }

        [MenuItem("Tools/Week 18/Build Final APK and AAB")]
        public static void BuildBoth()
        {
            if (running)
            {
                return;
            }

            running = true;
            EditorApplication.delayCall += () => Run(false);
        }

        private static void Run(bool bundle)
        {
            string status = StatusPath(bundle);
            string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", BuildFolder));
            Directory.CreateDirectory(folder);
            Directory.CreateDirectory(Path.GetDirectoryName(status));

            string path = Path.Combine(folder, bundle ? AabName : ApkName);
            File.WriteAllText(status, "building " + path);
            EditorUserBuildSettings.buildAppBundle = bundle;

            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Jackstone.unity" },
                locationPathName = path,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.None
            });

            BuildSummary summary = report.summary;
            EditorUserBuildSettings.buildAppBundle = false;

            string line = $"result={summary.result} errors={summary.totalErrors} warnings={summary.totalWarnings} " +
                          $"seconds={summary.totalTime.TotalSeconds:F0}";

            if (summary.result == BuildResult.Succeeded && File.Exists(path))
            {
                FileInfo info = new FileInfo(path);
                line += $" file={path} bytes={info.Length} md5={Md5(path)}";
                Debug.Log("[Week18] BUILD OK " + line);
            }
            else
            {
                Debug.LogError("[Week18] BUILD FAILED " + line);
            }

            File.WriteAllText(status, line);

            if (!bundle)
            {
                Run(true);
                return;
            }

            running = false;
            Debug.Log("[Week18] both artefacts finished");
        }

        private static string StatusPath(bool bundle)
        {
            return Path.GetFullPath(Path.Combine(Application.dataPath, "..", EvidenceFolder,
                bundle ? "build_aab_status.txt" : "build_apk_status.txt"));
        }

        private static string Md5(string path)
        {
            using (MD5 md5 = MD5.Create())
            using (FileStream stream = File.OpenRead(path))
            {
                byte[] hash = md5.ComputeHash(stream);
                System.Text.StringBuilder builder = new System.Text.StringBuilder(hash.Length * 2);

                foreach (byte b in hash)
                {
                    builder.Append(b.ToString("x2"));
                }

                return builder.ToString();
            }
        }
    }
}
