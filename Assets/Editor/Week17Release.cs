using System.IO;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Jackstone.EditorTools
{
    public static class Week17Release
    {
        public const string Version = "1.0.0-rc1";
        public const int VersionCode = 7;
        private const string BuildFolder = "Builds";
        private const string ApkName = "J1_Jackstone_1.0.0-rc1.apk";
        private const string AabName = "J1_Jackstone_1.0.0-rc1.aab";
        private const string EvidenceFolder = "docs/MAURICIO_Shandy_23-10039_Jackstone/Week_17/Evidence";

        [MenuItem("Tools/Week 17/Apply Release Candidate Settings")]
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

            Debug.Log($"[Week17] product={PlayerSettings.productName} version={PlayerSettings.bundleVersion} " +
                      $"code={PlayerSettings.Android.bundleVersionCode} id={PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Android)} " +
                      $"arch={PlayerSettings.Android.targetArchitectures} backend={PlayerSettings.GetScriptingBackend(BuildTargetGroup.Android)} " +
                      $"minSdk={PlayerSettings.Android.minSdkVersion}");
        }

        [MenuItem("Tools/Week 17/Build Release Candidate APK")]
        public static void BuildReleaseCandidate()
        {
            string status = StatusPath();
            Directory.CreateDirectory(Path.GetDirectoryName(status));
            File.WriteAllText(status, "queued");
            Debug.Log("[Week17] build queued; the editor will start it on the next update");

            queued = false;
            EditorApplication.update -= QueuedTick;
            EditorApplication.update += QueuedTick;
        }

        [MenuItem("Tools/Week 17/Build Release Candidate AAB")]
        public static void BuildReleaseCandidateBundle()
        {
            bundleBuild = true;
            BuildReleaseCandidate();
        }

        private static bool bundleBuild;

        private static bool queued;

        private static void QueuedTick()
        {
            if (queued)
            {
                return;
            }

            queued = true;
            EditorApplication.update -= QueuedTick;
            RunBuild();
        }

        private static void RunBuild()
        {
            bool bundle = bundleBuild;
            bundleBuild = false;

            string status = StatusPath(bundle);
            string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", BuildFolder));
            Directory.CreateDirectory(folder);
            string apk = Path.Combine(folder, bundle ? AabName : ApkName);

            File.WriteAllText(status, "building " + apk);

            EditorUserBuildSettings.buildAppBundle = bundle;

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Jackstone.unity" },
                locationPathName = apk,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;
            EditorUserBuildSettings.buildAppBundle = false;

            string line = $"result={summary.result} errors={summary.totalErrors} warnings={summary.totalWarnings} " +
                          $"size={summary.totalSize} seconds={summary.totalTime.TotalSeconds:F0}";

            if (summary.result == BuildResult.Succeeded && File.Exists(apk))
            {
                FileInfo info = new FileInfo(apk);
                string md5 = Md5(apk);
                line += $" file={apk} bytes={info.Length} md5={md5}";
                Debug.Log("[Week17] BUILD OK " + line);
            }
            else
            {
                Debug.LogError("[Week17] BUILD FAILED " + line);
            }

            File.WriteAllText(status, line);
        }

        private static string StatusPath()
        {
            return Path.GetFullPath(Path.Combine(Application.dataPath, "..", EvidenceFolder, "build_status.txt"));
        }

        private static string StatusPath(bool bundle)
        {
            return Path.GetFullPath(Path.Combine(Application.dataPath, "..", EvidenceFolder,
                bundle ? "build_aab_status.txt" : "build_status.txt"));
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
