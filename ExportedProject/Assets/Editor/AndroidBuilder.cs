using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// CI 用 Android 构建脚本。
/// 由命令行调用：
///   Unity -quit -batchmode -nographics -projectPath . \
///         -executeMethod AndroidBuilder.Build
///
/// 产出 APK 到 Build/Android/。
/// </summary>
public static class AndroidBuilder
{
    private const string OutputDir = "Build/Android";
    private const string ApkName = "SupermarketTogether.apk";

    [MenuItem("Build/Build Android APK")]
    public static void Build()
    {
        try
        {
            // 复用 iOS 那套 shader 保护
            SMShaderSetup.EnsureShadersIncluded();

            ConfigurePlayerSettings();

            string[] scenes = GetScenes();
            if (scenes.Length == 0)
            {
                Fail("没有可构建的场景");
                return;
            }
            Debug.Log($"[AndroidBuilder] 场景 {scenes.Length} 个");

            Directory.CreateDirectory(OutputDir);
            string outputPath = Path.Combine(OutputDir, ApkName);

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outputPath,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            Debug.Log($"[AndroidBuilder] 结果={summary.result} " +
                      $"大小={summary.totalSize / 1024f / 1024f:0.0} MB " +
                      $"耗时={summary.totalTime} 错误={summary.totalErrors}");

            if (summary.result != BuildResult.Succeeded)
            {
                Fail($"构建失败: {summary.result}, errors={summary.totalErrors}");
                return;
            }

            if (!File.Exists(outputPath))
            {
                Fail($"APK 未生成: {outputPath}");
                return;
            }

            var fi = new FileInfo(outputPath);
            Debug.Log($"[AndroidBuilder] ✔ APK 已生成 {fi.Length / 1024f / 1024f:0.0} MB");

            if (Application.isBatchMode)
                EditorApplication.Exit(0);
        }
        catch (Exception e)
        {
            Fail($"异常: {e}");
        }
    }

    private static string[] GetScenes()
    {
        string[] fromSettings = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();
        if (fromSettings.Length > 0)
            return fromSettings;

        return AssetDatabase.FindAssets("t:Scene")
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(p => p.EndsWith(".unity", StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(p => p.IndexOf("Main Scene", StringComparison.OrdinalIgnoreCase) >= 0)
            .ThenBy(p => p)
            .ToArray();
    }

    private static void ConfigurePlayerSettings()
    {
        var android = NamedBuildTarget.Android;

        PlayerSettings.SetApplicationIdentifier(android, "com.supermarket.together");
        PlayerSettings.productName = string.IsNullOrEmpty(PlayerSettings.productName)
            ? "SupermarketTogether"
            : PlayerSettings.productName;

        PlayerSettings.bundleVersion =
            Environment.GetEnvironmentVariable("BUNDLE_VERSION") ?? "1.0.0";
        PlayerSettings.Android.bundleVersionCode =
            int.TryParse(Environment.GetEnvironmentVariable("BUILD_NUMBER"), out var v) && v > 0
                ? v : 1;

        // ARM64 + ARMv7 兼顾新老设备
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7
                                                    | AndroidArchitecture.ARM64;

        // IL2CPP（Mono 在 Unity 6 的 Android 上已不推荐）
        PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetApiCompatibilityLevel(android, ApiCompatibilityLevel.NET_Standard);
        PlayerSettings.SetManagedStrippingLevel(android, ManagedStrippingLevel.Low);

        // 用 debug keystore 签名，产出可直接安装的 APK
        PlayerSettings.Android.useCustomKeystore = false;

        // 最低 API 24（Android 7），目标 34
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel34;

        // 包格式：APK（不是 AAB），方便直接安装
        EditorUserBuildSettings.buildAppBundle = false;

        // 图形 API：Vulkan + GLES3
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[]
        {
            UnityEngine.Rendering.GraphicsDeviceType.Vulkan,
            UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3
        });

        Debug.Log($"[AndroidBuilder] bundle={PlayerSettings.GetApplicationIdentifier(android)} " +
                  $"ver={PlayerSettings.bundleVersion}({PlayerSettings.Android.bundleVersionCode}) " +
                  $"minSdk={PlayerSettings.Android.minSdkVersion}");
    }

    private static void Fail(string msg)
    {
        Debug.LogError("[AndroidBuilder] " + msg);
        if (Application.isBatchMode)
            EditorApplication.Exit(1);
    }
}