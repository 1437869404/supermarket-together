using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// CI 用 iOS 构建脚本。
/// 由命令行调用：
///   Unity -quit -batchmode -nographics -projectPath . \
///         -executeMethod IosBuilder.Build
///
/// 产出 Xcode 工程到 Build/iOS，供 xcodebuild 继续编译成 IPA。
/// </summary>
public static class IosBuilder
{
    private const string OutputDir = "Build/iOS";

    [MenuItem("Build/Build iOS (Xcode Project)")]
    public static void Build()
    {
        try
        {
            ConfigurePlayerSettings();

            // 收集场景：优先 EditorBuildSettings，为空则扫描 Assets 下所有 .unity
            string[] scenes = GetScenes();
            if (scenes.Length == 0)
                Fail("没有可构建的场景");

            Debug.Log($"[IosBuilder] 场景数 {scenes.Length}: {string.Join(", ", scenes)}");

            Directory.CreateDirectory(OutputDir);

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = OutputDir,
                target = BuildTarget.iOS,
                targetGroup = BuildTargetGroup.iOS,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            Debug.Log($"[IosBuilder] 结果={summary.result} 大小={summary.totalSize} 耗时={summary.totalTime} 错误={summary.totalErrors}");

            if (summary.result != BuildResult.Succeeded)
            {
                Fail($"构建失败: {summary.result}, errors={summary.totalErrors}");
                return;
            }

            // 校验产物
            string proj = Path.Combine(OutputDir, "Unity-iPhone.xcodeproj");
            if (!Directory.Exists(proj))
                Fail("未生成 Unity-iPhone.xcodeproj");
            else
                Debug.Log("[IosBuilder] ✔ Xcode 工程已生成");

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

        // 回退：扫描全部场景，把主场景排在最前
        string[] all = AssetDatabase.FindAssets("t:Scene")
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(p => p.EndsWith(".unity", StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(p => p.IndexOf("Main Scene", StringComparison.OrdinalIgnoreCase) >= 0)
            .ThenBy(p => p)
            .ToArray();
        return all;
    }

    private static void ConfigurePlayerSettings()
    {
        PlayerSettings.companyName = PlayerSettings.companyName ?? "SuperMarket";
        PlayerSettings.productName = string.IsNullOrEmpty(PlayerSettings.productName)
            ? "SupermarketTogether"
            : PlayerSettings.productName;

        PlayerSettings.SetApplicationIdentifier(
            BuildTargetGroup.iOS, "com.supermarket.together");

        PlayerSettings.iOS.buildNumber = Environment.GetEnvironmentVariable("BUILD_NUMBER") ?? "1";
        PlayerSettings.bundleVersion = Environment.GetEnvironmentVariable("BUNDLE_VERSION") ?? "1.0.0";

        // 目标 iOS 版本：12.0 兼容较广
        PlayerSettings.iOS.targetOSVersionString = "12.0";

        // 架构：默认 ARM64
        PlayerSettings.SetArchitecture(BuildTargetGroup.iOS, 1);

        // 关闭 Bitcode（新版 Xcode 已弃用）
        PlayerSettings.iOS.appleEnableAutomaticSigning = false;

        Debug.Log($"[IosBuilder] bundle={PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.iOS)} " +
                  $"ver={PlayerSettings.bundleVersion} build={PlayerSettings.iOS.buildNumber}");
    }

    private static void Fail(string msg)
    {
        Debug.LogError("[IosBuilder] " + msg);
        if (Application.isBatchMode)
            EditorApplication.Exit(1);
    }
}