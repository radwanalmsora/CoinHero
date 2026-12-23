using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BuildScript
{
    public static void Build()
    {
        AssetDatabase.CreateAsset(new Material(Shader.Find("Standard")), "Assets/Resources/Base.mat");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        EditorSceneManager.SaveScene(scene, "Assets/Main.unity");
        PlayerSettings.productName = "CoinHero";

        var args = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(args, "-customBuildPath");
        var path = i >= 0 ? args[i + 1] : "build/StandaloneWindows64/CoinHero.exe";
        var report = BuildPipeline.BuildPlayer(new[] { "Assets/Main.unity" }, path,
            BuildTarget.StandaloneWindows64, BuildOptions.None);
        EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
    }
}
