using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// 构建前置处理：把运行时用 Shader.Find 找的 shader 写入 Always Included Shaders。
///
/// 原因：构建时未被任何材质引用的 shader 会被剥离，
/// 运行时 Shader.Find 返回 null，程序化生成的材质就变成洋红色或直接崩。
///
/// 这个脚本在每次构建（含 CI 的 -executeMethod 流程）前自动执行。
/// 也可以在编辑器菜单 Tools/超市/修复 Shader 引用 手动跑一次。
/// </summary>
public class SMShaderSetup : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    private static readonly string[] RequiredShaders =
    {
        "SM/Lit",
        "Universal Render Pipeline/Lit",
        "Universal Render Pipeline/Simple Lit",
        "Universal Render Pipeline/Unlit",
        "Standard",
        "Sprites/Default",
        "UI/Default",
        "Hidden/Internal-Colored",
    };

    public void OnPreprocessBuild(BuildReport report)
    {
        // 这个回调只是保护 shader 不被剥离，绝不能因为它让整个构建失败。
        // 任何异常都只记警告。
        try
        {
            int added = EnsureShadersIncluded();
            Debug.Log($"[SM] 构建前 shader 检查完成，新增 {added} 个到 Always Included");
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"[SM] shader 预检查出错（已忽略，不影响构建）: {e.Message}");
        }
    }

    [MenuItem("Tools/超市/修复 Shader 引用")]
    public static void FixFromMenu()
    {
        int added = EnsureShadersIncluded();
        Debug.Log($"[SM] 已把 {added} 个 shader 加入 Always Included Shaders");
    }

    /// <summary>确保列表里的 shader 都在 Always Included 中</summary>
    public static int EnsureShadersIncluded()
    {
        // GraphicsSettings 是 ProjectSettings 下的资产，用 AssetDatabase 取不到，
        // 必须走 ProjectSettings 目录下的 SerializedObject 路径。
        var graphicsSettings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset");
        if (graphicsSettings == null || graphicsSettings.Length == 0)
        {
            Debug.LogWarning("[SM] 找不到 GraphicsSettings.asset");
            return 0;
        }

        var so = new SerializedObject(graphicsSettings[0]);
        var arrayProp = so.FindProperty("m_AlwaysIncludedShaders");
        if (arrayProp == null || !arrayProp.isArray)
        {
            Debug.LogWarning("[SM] GraphicsSettings 里没有 m_AlwaysIncludedShaders");
            return 0;
        }

        // 已有条目
        var existing = new HashSet<Shader>();
        for (int i = 0; i < arrayProp.arraySize; i++)
        {
            var s = arrayProp.GetArrayElementAtIndex(i).objectReferenceValue as Shader;
            if (s != null) existing.Add(s);
        }

        int added = 0;
        foreach (var name in RequiredShaders)
        {
            var shader = Shader.Find(name);
            if (shader == null)
            {
                Debug.LogWarning($"[SM] shader 不存在，跳过: {name}");
                continue;
            }
            if (existing.Contains(shader)) continue;

            arrayProp.InsertArrayElementAtIndex(arrayProp.arraySize);
            arrayProp.GetArrayElementAtIndex(arrayProp.arraySize - 1)
                .objectReferenceValue = shader;
            existing.Add(shader);
            added++;
            Debug.Log($"[SM] 加入 Always Included: {name}");
        }

        if (added > 0)
        {
            so.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();
        }
        return added;
    }
}