using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 定价系统：每个商品有售价倍率，玩家可调。
/// 倍率过高会降低顾客购买意愿（在 SMCustomer 里会读取）。
/// </summary>
public class SMPriceManager : MonoBehaviour
{
    public static SMPriceManager Instance { get; private set; }

    [Header("定价")]
    [Tooltip("全局售价倍率")]
    [Range(0.5f, 2.5f)]
    public float globalMultiplier = 1.0f;

    [Tooltip("超过这个倍率顾客会嫌贵")]
    public float expensiveThreshold = 1.45f;

    private readonly Dictionary<string, float> _perProduct = new Dictionary<string, float>();

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoCreate()
    {
        if (Instance != null || FindObjectOfType<SMPriceManager>() != null) return;
        var go = new GameObject("SM Price Manager");
        go.AddComponent<SMPriceManager>();
    }

    /// <summary>单个商品的售价倍率</summary>
    public float GetMultiplier(string productId)
    {
        return _perProduct.TryGetValue(productId, out var m) ? m : globalMultiplier;
    }

    public void SetMultiplier(string productId, float m)
    {
        _perProduct[productId] = Mathf.Clamp(m, 0.5f, 3f);
    }

    /// <summary>计算实际售价</summary>
    public float GetSellPrice(SMProducts.Product p)
    {
        if (p == null) return 0f;
        return p.BasePrice * GetMultiplier(p.Id);
    }

    /// <summary>顾客是否觉得贵（影响购买意愿）</summary>
    public bool IsTooExpensive(string productId)
    {
        return GetMultiplier(productId) > expensiveThreshold;
    }

    // ---------------- 调试界面 ----------------

    private bool _showPanel;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P)) _showPanel = !_showPanel;
    }

    private void OnGUI()
    {
        if (!_showPanel) return;

        var rect = new Rect(Screen.width - 300, 60, 286, 380);
        GUI.Box(rect, "定价");
        GUILayout.BeginArea(new Rect(rect.x + 10, rect.y + 24, rect.width - 20, rect.height - 34));

        GUILayout.Label($"全局倍率 {globalMultiplier:0.00}x");
        globalMultiplier = GUILayout.HorizontalSlider(globalMultiplier, 0.5f, 2.5f);

        GUILayout.Space(8);
        GUILayout.Label("按商品调价：");
        foreach (var p in SMProducts.All)
        {
            float m = GetMultiplier(p.Id);
            GUILayout.BeginHorizontal();
            GUILayout.Label($"{p.DisplayName}", GUILayout.Width(70));
            float nm = GUILayout.HorizontalSlider(m, 0.5f, 2.5f, GUILayout.Width(120));
            if (!Mathf.Approximately(nm, m)) SetMultiplier(p.Id, nm);
            GUILayout.Label($"${p.BasePrice * nm:0.0}", GUILayout.Width(52));
            GUILayout.EndHorizontal();
        }

        GUILayout.EndArea();
    }
}