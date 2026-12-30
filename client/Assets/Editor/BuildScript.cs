using System;
using UnityEditor;
using UnityEngine;

/// <summary>Unity.exe -batchmode -quit -projectPath client -executeMethod BuildScript.Windows (tools/build-client.ps1)</summary>
public static class BuildScript
{
    public static void Windows()
    {
        PlayerSettings.companyName = "RotfReborn"; PlayerSettings.productName = "RotF Exalted";
        PlayerSettings.defaultScreenWidth = 1280; PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed; PlayerSettings.resizableWindow = true; PlayerSettings.runInBackground = true;
        PlayerSettings.insecureHttpOption = InsecureHttpOption.AlwaysAllowed; // the server offers its sounds over plain http only
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/Main.unity" }, locationPathName = "Build/RotfExalted.exe", target = BuildTarget.StandaloneWindows64,
            options = Array.IndexOf(Environment.GetCommandLineArgs(), "-dev") >= 0 ? BuildOptions.Development : BuildOptions.None,
        });
        Debug.Log("BUILD " + report.summary.result + " errors " + report.summary.totalErrors);
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) EditorApplication.Exit(1);
    }
}
