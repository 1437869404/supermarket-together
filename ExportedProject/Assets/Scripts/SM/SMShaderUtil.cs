using UnityEngine;

/// <summary>
/// Shader 获取工具。
///
/// 直接 `Shader.Find(...) ?? Shader.Find(...)` 有两个坑：
///   1. UnityEngine.Object 重载了 == 运算符，假 null 会让 ?? 判断失效
///   2. 构建后未被引用的 shader 会被剥离，Find 返回 null，new Material(null) 会抛异常
///
/// 这里做三件事：显式判空、多级回退、结果缓存。
/// 配套的 Assets/Editor/SMShaderSetup.cs 会在构建前把用到的 shader
/// 写进 Always Included Shaders，从根上避免被剥离。
/// </summary>
public static class SMShaderUtil
{
    private static Shader _cached;

    private static readonly string[] Candidates =
    {
        // 工程自带的完整 shader，不依赖任何包，优先使用
        "SM/Lit",
        "Universal Render Pipeline/Lit",
        "Universal Render Pipeline/Simple Lit",
        "Standard",
        "Legacy Shaders/Diffuse",
        "Sprites/Default",
        "UI/Default",
    };

    /// <summary>取一个确定能用的不透明 shader；全失败时返回 null（调用方需处理）</summary>
    public static Shader LitShader()
    {
        if (_cached != null) return _cached;

        foreach (var name in Candidates)
        {
            var s = Shader.Find(name);
            // 显式比较，绕开 Unity 的假 null 语义
            if (s != null && !ReferenceEquals(s, null))
            {
                _cached = s;
                return s;
            }
        }

        Debug.LogWarning("[SM] 未找到可用 shader，材质将使用默认值");
        return null;
    }

    /// <summary>安全创建一个带颜色的材质</summary>
    public static Material MakeMaterial(Color color)
    {
        var sh = LitShader();

        Material mat;
        if (sh != null) mat = new Material(sh);
        else
        {
            // 最后的兜底：优先用内置的 colored shader，避免 new Material(null)
            Shader fallback = Shader.Find("Hidden/Internal-Colored");
            if (fallback == null) fallback = Shader.Find("Sprites/Default");
            mat = fallback != null ? new Material(fallback) : new Material(Shader.Find("Diffuse"));
        }

        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("_Shade")) mat.SetFloat("_Shade", 1f);
        if (mat.HasProperty("_Spec")) mat.SetFloat("_Spec", 0.15f);
        if (mat.HasProperty("_Color")) mat.color = color;
        mat.color = color;
        return mat;
    }

    /// <summary>给渲染器换上带颜色的材质</summary>
    public static void ApplyColor(Renderer rend, Color color)
    {
        if (rend == null) return;
        var mat = MakeMaterial(color);
        if (mat != null) rend.material = mat;
    }
}