using Jackstone.EditorTools;

public static class Week17Entry
{
    public static void ApplySettings()
    {
        Week17Release.ApplySettings();
    }

    public static void Build()
    {
        Week17Release.BuildReleaseCandidate();
    }

    public static string Report()
    {
        return $"product={UnityEngine.Application.productName} version={UnityEditor.PlayerSettings.bundleVersion} " +
               $"code={UnityEditor.PlayerSettings.Android.bundleVersionCode} " +
               $"id={UnityEditor.PlayerSettings.GetApplicationIdentifier(UnityEditor.BuildTargetGroup.Android)} " +
               $"company={UnityEditor.PlayerSettings.companyName} " +
               $"arch={UnityEditor.PlayerSettings.Android.targetArchitectures} " +
               $"backend={UnityEditor.PlayerSettings.GetScriptingBackend(UnityEditor.BuildTargetGroup.Android)} " +
               $"minSdk={UnityEditor.PlayerSettings.Android.minSdkVersion} " +
               $"target={UnityEditor.EditorUserBuildSettings.activeBuildTarget}";
    }

    public static string Screen()
    {
        return $"play={UnityEditor.EditorApplication.isPlaying} screen={UnityEngine.Screen.width}x{UnityEngine.Screen.height} " +
               $"dpi={UnityEngine.Screen.dpi:F0} version={UnityEngine.Application.version}";
    }

    public static void Screenshots()
    {
        UnityEditor.EditorApplication.ExecuteMenuItem("Tools/Week 17/Capture Release Screenshots (press Play first)");
    }

    public static void ScatterChecks()
    {
        UnityEditor.EditorApplication.ExecuteMenuItem("Tools/Jackstone/Run Scatter Checks (press Play first)");
    }

    public static void Audit()
    {
        UnityEditor.EditorApplication.ExecuteMenuItem("Tools/Week 14/Run Usability Audit (press Play first)");
    }

    public static void DataChecks()
    {
        UnityEditor.EditorApplication.ExecuteMenuItem("Tools/Week 13/Run Data Checks");
    }

    public static void Perf()
    {
        UnityEditor.EditorApplication.ExecuteMenuItem("Tools/Week 16/Run Performance Capture (press Play first)");
    }

    public static void BuildBundle()
    {
        UnityEditor.EditorApplication.ExecuteMenuItem("Tools/Week 17/Build Release Candidate AAB");
    }

    public static void FinalSettings()
    {
        Week18Release.ApplySettings();
    }

    public static void FinalBuild()
    {
        UnityEditor.EditorApplication.ExecuteMenuItem("Tools/Week 18/Build Final APK and AAB");
    }

    public static void FinalShots()
    {
        UnityEditor.EditorApplication.ExecuteMenuItem("Tools/Week 18/Capture Final Screenshots (press Play first)");
    }

    public static void FinalChecks()
    {
        UnityEditor.EditorApplication.ExecuteMenuItem("Tools/Jackstone/Run Scatter Checks (press Play first)");
        UnityEditor.EditorApplication.ExecuteMenuItem("Tools/Week 14/Run Usability Audit (press Play first)");
    }

    public static string Live()
    {
        Jackstone.GameManager game = UnityEngine.Object.FindAnyObjectByType<Jackstone.GameManager>();
        string state = game != null ? game.State.ToString() : "none";
        bool paused = game != null && game.IsPaused;

        return $"play={UnityEditor.EditorApplication.isPlaying} state={state} paused={paused} " +
               $"timeScale={UnityEngine.Time.timeScale} appVersion={UnityEngine.Application.version} " +
               $"settingVersion={UnityEditor.PlayerSettings.bundleVersion}";
    }
}
