using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 世界空间反馈特效：浮动金额文字、扫码闪光、找零硬币粒子。
///
/// 用屏幕投影 + OnGUI 绘制，避免依赖 TextMesh/TMP 的字体资源
/// （导出工程里的 TMP 字体资产引用可能已失效）。
/// </summary>
public class SMVisualFx : MonoBehaviour
{
    public static SMVisualFx Instance { get; private set; }

    private class FloatText
    {
        public Vector3 World;
        public string Text;
        public Color Color;
        public float Life;
        public float MaxLife;
        public float Rise;
    }

    private class Flash
    {
        public Vector3 World;
        public Color Color;
        public float Life;
        public float MaxLife;
        public float Size;
    }

    private readonly List<FloatText> _texts = new List<FloatText>();
    private readonly List<Flash> _flashes = new List<Flash>();

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoCreate()
    {
        if (Instance != null || FindObjectOfType<SMVisualFx>() != null) return;
        var go = new GameObject("SM Visual FX");
        go.AddComponent<SMVisualFx>();
    }

    // ---------------- 对外接口 ----------------

    /// <summary>在某个世界坐标上方飘一行字</summary>
    public void ShowText(Vector3 world, string text, Color color,
        float life = 1.2f, float rise = 1.1f)
    {
        _texts.Add(new FloatText
        {
            World = world,
            Text = text,
            Color = color,
            Life = life,
            MaxLife = life,
            Rise = rise,
        });
    }

    /// <summary>扫码成功闪光</summary>
    public void ShowScanFlash(Vector3 world)
    {
        _flashes.Add(new Flash
        {
            World = world,
            Color = new Color(0.45f, 0.95f, 0.6f, 0.9f),
            Life = 0.35f,
            MaxLife = 0.35f,
            Size = 34f,
        });
    }

    /// <summary>付款成功：金额上浮 + 绿色闪光</summary>
    public void ShowPayment(Vector3 world, float amount)
    {
        ShowText(world, $"+${amount:0.00}", new Color(0.50f, 1f, 0.62f), 1.5f, 1.3f);
        _flashes.Add(new Flash
        {
            World = world,
            Color = new Color(0.85f, 0.95f, 0.4f, 0.85f),
            Life = 0.5f,
            MaxLife = 0.5f,
            Size = 52f,
        });
    }

    /// <summary>损失提示</summary>
    public void ShowLoss(Vector3 world, float amount)
    {
        ShowText(world, $"-${amount:0.00}", new Color(1f, 0.45f, 0.42f), 1.5f, 1.1f);
    }

    // ---------------- 主循环 ----------------

    private void Update()
    {
        float dt = Time.deltaTime;

        for (int i = _texts.Count - 1; i >= 0; i--)
        {
            var t = _texts[i];
            t.Life -= dt;
            t.World += Vector3.up * t.Rise * dt;
            if (t.Life <= 0f) _texts.RemoveAt(i);
        }

        for (int i = _flashes.Count - 1; i >= 0; i--)
        {
            var f = _flashes[i];
            f.Life -= dt;
            if (f.Life <= 0f) _flashes.RemoveAt(i);
        }
    }

    private void OnGUI()
    {
        var cam = Camera.main;
        if (cam == null) return;

        foreach (var f in _flashes)
        {
            Vector3 sp = cam.WorldToScreenPoint(f.World);
            if (sp.z <= 0f) continue;

            float a = Mathf.Clamp01(f.Life / Mathf.Max(0.01f, f.MaxLife));
            float size = f.Size * (1.4f - a * 0.4f);

            GUI.color = new Color(f.Color.r, f.Color.g, f.Color.b, a * 0.85f);
            GUI.DrawTexture(new Rect(sp.x - size * 0.5f,
                Screen.height - sp.y - size * 0.5f, size, size),
                Texture2D.whiteTexture);
        }

        foreach (var t in _texts)
        {
            Vector3 sp = cam.WorldToScreenPoint(t.World);
            if (sp.z <= 0f) continue;

            float a = Mathf.Clamp01(t.Life / Mathf.Max(0.01f, t.MaxLife));
            var style = new GUIStyle(GUI.skin.label)
            {
                fontSize = 20,
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
            };
            style.normal.textColor = new Color(t.Color.r, t.Color.g, t.Color.b, a);

            var r = new Rect(sp.x - 90f, Screen.height - sp.y - 14f, 180f, 30f);
            // 描边提升可读性
            var shadow = new GUIStyle(style);
            shadow.normal.textColor = new Color(0f, 0f, 0f, a * 0.6f);
            GUI.Label(new Rect(r.x + 1, r.y + 1, r.width, r.height), t.Text, shadow);
            GUI.Label(r, t.Text, style);
        }

        GUI.color = Color.white;
    }
}