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

            // 关键：CI/命令行模式下 Unity 启动后资源还在异步导入，
            // 此时直接 BuildPlayer 会立刻失败（0.x 秒返回 Failed）。
            // 必须先等导入与编译都结束。
            WaitForAssetImport();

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

    private static void WaitForAssetImport()
    {
        // 先强制同步刷新一次
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

        int waited = 0;
        const int maxSeconds = 1800;   // 最多等 30 分钟

        while (waited < maxSeconds)
        {
            bool busy = EditorApplication.isCompiling || EditorApplication.isUpdating;
            if (!busy) break;

            if (waited % 10 == 0)
                Debug.Log($"[AndroidBuilder] 等待资源导入/编译... {waited}s " +
                          $"(compiling={EditorApplication.isCompiling}, updating={EditorApplication.isUpdating})");

            System.Threading.Thread.Sleep(500);
            waited++;
        }

        // 再冲刷一次，确保资产数据库一致
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        Debug.Log($"[AndroidBuilder] 导入等待结束，共 {waited * 0.5f:0}s");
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

        // ---- Android 工具链路径（Unity 不会自动填，必须显式设置）----
        ConfigureAndroidToolchain();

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

        // 脚本后端：默认 Mono。
        // 原因：这台机器 8 GB 内存，IL2CPP 编译 700+ 脚本会吃爆内存直接崩（KERNELBASE RaiseException）。
        // 需要 IL2CPP 时设置环境变量 SM_USE_IL2CPP=1。
        bool forceIl2Cpp = Environment.GetEnvironmentVariable("SM_USE_IL2CPP") == "1";
        bool hasNdk = !string.IsNullOrEmpty(_ndkPath) && Directory.Exists(_ndkPath);

        if (forceIl2Cpp && hasNdk)
        {
            PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetIl2CppCompilerConfiguration(android, Il2CppCompilerConfiguration.Release);
            Debug.Log("[AndroidBuilder] 使用 IL2CPP");
        }
        else
        {
            PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.Mono2x);
            Debug.Log("[AndroidBuilder] 使用 Mono 后端（省内存，构建更快）");
        }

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

    private static string _ndkPath;

    /// <summary>
    /// 设置 Android SDK / JDK / NDK 路径。
    /// 优先用环境变量（CI 里配置），其次用本机已有的安装目录。
    /// </summary>
    private static void ConfigureAndroidToolchain()
    {
        string sdk = Environment.GetEnvironmentVariable("ANDROID_SDK_ROOT");
        if (string.IsNullOrEmpty(sdk)) sdk = Environment.GetEnvironmentVariable("ANDROID_HOME");

        // 本机已有的 SDK（之前做原生 Android 时装的）
        if (string.IsNullOrEmpty(sdk) && Directory.Exists(@"D:\android\sdk"))
            sdk = @"D:\android\sdk";

        string jdk = Environment.GetEnvironmentVariable("JAVA_HOME");
        if (string.IsNullOrEmpty(jdk) && Directory.Exists(@"D:\android\jdk\jdk-17.0.2"))
            jdk = @"D:\android\jdk\jdk-17.0.2";

        string ndk = Environment.GetEnvironmentVariable("ANDROID_NDK_ROOT");
        if (string.IsNullOrEmpty(ndk))
        {
            string[] ndkCandidates =
            {
                @"C:\Program Files\Unity\Hub\Editor\6000.0.59f2\Editor\Data\PlaybackEngines\AndroidPlayer\NDK",
                @"D:\android\sdk\ndk\27.2.12479018",
                @"D:\android\sdk\ndk\27.1.12297006",
            };
            foreach (var c in ndkCandidates)
            {
                if (Directory.Exists(c)) { ndk = c; break; }
            }
        }

        _ndkPath = ndk;

        // Unity 6 把 Android 工具链路径存在 AndroidExternalToolsSettings 里。
        // 三项分开设置：SDK 校验失败不能连累 JDK。
        bool sdkOk = false, jdkOk = false, ndkOk = false;

        if (!string.IsNullOrEmpty(sdk))
        {
            try
            {
                UnityEditor.Android.AndroidExternalToolsSettings.sdkRootPath = sdk;
                sdkOk = true;
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[AndroidBuilder] SDK 路径无效: {e.Message}");
            }
            EditorPrefs.SetString("AndroidSdkRoot", sdk);
        }

        if (!string.IsNullOrEmpty(jdk))
        {
            try
            {
                UnityEditor.Android.AndroidExternalToolsSettings.jdkRootPath = jdk;
                jdkOk = true;
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[AndroidBuilder] JDK 路径无效: {e.Message}");
            }
            EditorPrefs.SetString("JdkPath", jdk);
        }

        if (!string.IsNullOrEmpty(ndk))
        {
            try
            {
                UnityEditor.Android.AndroidExternalToolsSettings.ndkRootPath = ndk;
                ndkOk = true;
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[AndroidBuilder] NDK 路径无效: {e.Message}");
            }
            EditorPrefs.SetString("AndroidNdkRoot", ndk);
        }

        Debug.Log($"[AndroidBuilder] SDK={sdk ?? "(未找到)"} ok={sdkOk}");
        Debug.Log($"[AndroidBuilder] JDK={jdk ?? "(未找到)"} ok={jdkOk}");
        Debug.Log($"[AndroidBuilder] NDK={ndk ?? "(未找到)"} ok={ndkOk}");
    }

    private static void Fail(string msg)
    {
        Debug.LogError("[AndroidBuilder] " + msg);
        if (Application.isBatchMode)
            EditorApplication.Exit(1);
    }
}