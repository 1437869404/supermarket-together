using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 定价分析面板：条形图展示每个商品的成本、售价与毛利率。
///
/// 用 OnGUI 绘制，不需要 Canvas 预制体（导出工程里的 UI 引用可能失效）。
/// 快捷键 G 开关。
/// </summary>
public class SMPricingChart : MonoBehaviour
{
    public static SMPricingChart Instance { get; private set; }

    private bool _show;
    private Vector2 _scroll;
    private readonly List<SMProducts.Product> _sorted = new List<SMProducts.Product>();

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoCreate()
    {
        if (Instance != null || FindObjectOfType<SMPricingChart>() != null) return;
        var go = new GameObject("SM Pricing Chart");
        go.AddComponent<SMPricingChart>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.G)) _show = !_show;
    }

    private void OnGUI()
    {
        if (!_show) return;

        float w = 460f, h = Mathf.Min(Screen.height - 80f, 560f);
        var panel = new Rect(Screen.width - w - 20f,
            (Screen.height - h) * 0.5f, w, h);

        GUI.color = new Color(0.06f, 0.07f, 0.09f, 0.93f);
        GUI.DrawTexture(panel, Texture2D.whiteTexture);
        GUI.color = Color.white;

        var title = new GUIStyle(GUI.skin.label)
        {
            fontSize = 17,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter,
        };
        title.normal.textColor = new Color(0.92f, 0.94f, 0.97f);
        GUI.Label(new Rect(panel.x, panel.y + 8, w, 26), "定价分析", title);

        BuildSortedList();

        var body = new Rect(panel.x + 12, panel.y + 40, w - 24, h - 52);
        GUILayout.BeginArea(body);

        // 汇总
        GUILayout.BeginHorizontal();
        float avgMargin = AverageMargin();
        GUILayout.Label($"平均毛利率 {avgMargin * 100f:0.0}%", GUILayout.Width(150));
        if (SMPriceManager.Instance != null)
            GUILayout.Label($"全局倍率 {SMPriceManager.Instance.globalMultiplier:0.00}x",
                GUILayout.Width(150));
        GUILayout.EndHorizontal();

        GUILayout.Space(6);

        _scroll = GUILayout.BeginScrollView(_scroll);

        foreach (var p in _sorted)
        {
            float mult = SMPriceManager.Instance != null
                ? SMPriceManager.Instance.GetMultiplier(p.Id) : 1f;
            float price = p.BasePrice * mult;
            float margin = (price - p.CostPrice) / Mathf.Max(0.01f, price);

            GUILayout.BeginHorizontal();

            var nameStyle = new GUIStyle(GUI.skin.label) { fontSize = 12 };
            nameStyle.normal.textColor = new Color(0.85f, 0.87f, 0.90f);
            GUILayout.Label(p.DisplayName, nameStyle, GUILayout.Width(64));

            // 条形图：成本段（暗红） + 利润段（绿）
            Rect barRect = GUILayoutUtility.GetRect(180f, 16f);
            DrawBar(barRect, p.CostPrice, price, margin);

            var numStyle = new GUIStyle(GUI.skin.label) { fontSize = 12 };
            numStyle.normal.textColor = margin < 0.15f
                ? new Color(0.95f, 0.55f, 0.45f)
                : new Color(0.62f, 0.92f, 0.70f);
            GUILayout.Label($"${price:0.0}", numStyle, GUILayout.Width(46));
            GUILayout.Label($"{margin * 100f:0}%", numStyle, GUILayout.Width(34));

            if (SMPriceManager.Instance != null)
            {
                float nm = GUILayout.HorizontalSlider(mult, 0.5f, 2.5f, GUILayout.Width(70));
                if (!Mathf.Approximately(nm, mult))
                    SMPriceManager.Instance.SetMultiplier(p.Id, nm);
            }

            GUILayout.EndHorizontal();
        }

        GUILayout.EndScrollView();
        GUILayout.EndArea();

        // 关闭提示
        var hint = new GUIStyle(GUI.skin.label) { fontSize = 11 };
        hint.normal.textColor = new Color(0.6f, 0.64f, 0.70f);
        hint.alignment = TextAnchor.MiddleRight;
        GUI.Label(new Rect(panel.x, panel.y + h - 20, w - 12, 16), "G 关闭", hint);
    }

    private void DrawBar(Rect r, float cost, float price, float margin)
    {
        // 背景
        GUI.color = new Color(1f, 1f, 1f, 0.06f);
        GUI.DrawTexture(r, Texture2D.whiteTexture);

        float maxPrice = price > 0f ? price : 1f;
        float costW = Mathf.Clamp01(cost / maxPrice) * r.width;
        float profitW = Mathf.Max(0f, r.width - costW);

        // 成本段
        GUI.color = new Color(0.72f, 0.32f, 0.30f, 0.85f);
        GUI.DrawTexture(new Rect(r.x, r.y, costW, r.height), Texture2D.whiteTexture);

        // 利润段
        float g = Mathf.Clamp01(margin);
        GUI.color = new Color(0.35f + 0.35f * g, 0.75f, 0.45f + 0.2f * g, 0.88f);
        GUI.DrawTexture(new Rect(r.x + costW, r.y, profitW, r.height), Texture2D.whiteTexture);

        GUI.color = Color.white;
    }

    private void BuildSortedList()
    {
        _sorted.Clear();
        foreach (var p in SMProducts.All) _sorted.Add(p);

        // 按毛利率从低到高，先看到最需要调价的
        _sorted.Sort((a, b) =>
        {
            float ma = MarginOf(a), mb = MarginOf(b);
            return ma.CompareTo(mb);
        });
    }

    private float MarginOf(SMProducts.Product p)
    {
        float mult = SMPriceManager.Instance != null
            ? SMPriceManager.Instance.GetMultiplier(p.Id) : 1f;
        float price = p.BasePrice * mult;
        return (price - p.CostPrice) / Mathf.Max(0.01f, price);
    }

    private float AverageMargin()
    {
        if (SMProducts.All.Count == 0) return 0f;
        float sum = 0f;
        foreach (var p in SMProducts.All) sum += MarginOf(p);
        return sum / SMProducts.All.Count;
    }
}