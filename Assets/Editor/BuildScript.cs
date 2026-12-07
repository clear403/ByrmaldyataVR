using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildScript
{
    private const string ScenePath = "Assets/Scene/TVR_Scene.unity";
    private const string OutputPath = "Build/TVR_Simulator.exe";

    public static void BuildWindows()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };

        var options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = OutputPath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        bool success = report.summary.result == BuildResult.Succeeded;

        Debug.Log($"BUILD_RESULT={report.summary.result} " +
                  $"size={report.summary.totalSize} errors={report.summary.totalErrors} " +
                  $"output={OutputPath}");

        EditorApplication.Exit(success ? 0 : 1);
    }
}
