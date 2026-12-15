using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 收银台：传送带 + 扫码 + 结算。
///
/// 流程：
///   顾客到达 → 商品放上传送带（色块）→ 逐个扫码（玩家按 E 或收银员自动）
///   → 全部扫完生成总额 → 顾客付款 → 钱进账户 → 顾客离开
///
/// 传送带上的商品用简单色块表示，避免依赖失效的预制体。
/// </summary>
public class SMCheckout : MonoBehaviour
{
    public static readonly List<SMCheckout> All = new List<SMCheckout>();

    [Header("参数")]
    [Tooltip("每件商品扫码耗时（秒）")]
    public float scanDuration = 0.45f;
    [Tooltip("传送带长度")]
    public float beltLength = 1.9f;

    // 当前正在结账的顾客
    public SMCustomer ActiveCustomer { get; private set; }
    public bool IsBusy => ActiveCustomer != null;

    // 已上带但未扫的商品
    private readonly List<SMProducts.Product> _onBelt = new List<SMProducts.Product>();
    private readonly List<GameObject> _beltVisuals = new List<GameObject>();

    // 已扫码商品与累计金额
    public int ScannedCount { get; private set; }
    public float RunningTotal { get; private set; }
    public bool AllScanned => _onBelt.Count > 0 && ScannedCount >= _onBelt.Count;

    private Transform _beltRoot;
    private float _scanTimer;
    private bool _scanning;

    private void OnEnable() { if (!All.Contains(this)) All.Add(this); }
    private void OnDisable() { All.Remove(this); }

    private void Start()
    {
        if (_beltRoot == null)
        {
            var go = new GameObject("SM_BeltVisuals");
            go.transform.SetParent(transform, false);
            _beltRoot = go.transform;
        }
    }

    // ---------------- 顾客侧接口 ----------------

    /// <summary>顾客把商品交上来，返回是否接受</summary>
    public bool BeginCheckout(SMCustomer customer, List<SMProducts.Product> items)
    {
        if (ActiveCustomer != null && ActiveCustomer != customer) return false;
        if (items == null || items.Count == 0) return false;

        ActiveCustomer = customer;
        _onBelt.Clear();
        _onBelt.AddRange(items);
        ScannedCount = 0;
        RunningTotal = 0f;
        _scanning = false;

        RebuildBeltVisuals();
        return true;
    }

    /// <summary>顾客取回结果（结算完成后调用）</summary>
    public float FinishCheckout(SMCustomer customer)
    {
        if (ActiveCustomer != customer) return 0f;

        float total = RunningTotal;
        ClearBelt();
        ActiveCustomer = null;
        ScannedCount = 0;
        RunningTotal = 0f;
        _scanning = false;
        return total;
    }

    // ---------------- 扫码 ----------------

    /// <summary>玩家手动扫码一次</summary>
    public bool ScanOne()
    {
        if (ActiveCustomer == null) return false;
        if (ScannedCount >= _onBelt.Count) return false;

        var p = _onBelt[ScannedCount];
        ScannedCount++;
        RunningTotal += CurrentPrice(p);

        // 反馈
        if (SMAudio.Instance != null) SMAudio.Instance.Scan();
        if (SMVisualFx.Instance != null)
        {
            Vector3 at = transform.position + Vector3.up * 1.15f +
                         transform.forward * (0.2f + ScannedCount * 0.12f);
            SMVisualFx.Instance.ShowScanFlash(at);
            SMVisualFx.Instance.ShowText(at, $"${CurrentPrice(p):0.00}",
                new Color(0.75f, 0.95f, 1f), 0.7f, 0.6f);
        }
        return true;
    }

    /// <summary>开启自动扫码（收银员/自助机）</summary>
    public void StartAutoScan() { _scanning = true; }

    private void Update()
    {
        if (!_scanning || ActiveCustomer == null) return;
        if (ScannedCount >= _onBelt.Count) { _scanning = false; return; }

        _scanTimer -= Time.deltaTime;
        if (_scanTimer <= 0f)
        {
            _scanTimer = scanDuration;
            ScanOne();
        }
    }

    private float CurrentPrice(SMProducts.Product p)
    {
        // 售价受定价系统影响（若存在）
        if (SMPriceManager.Instance != null)
            return SMPriceManager.Instance.GetSellPrice(p);
        return p.BasePrice;
    }

    // ---------------- 传送带可视化 ----------------

    private void RebuildBeltVisuals()
    {
        if (_beltRoot == null) return;
        ClearBeltVisualObjects();

        for (int i = 0; i < _onBelt.Count; i++)
        {
            var prod = _onBelt[i];
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = $"belt_{prod.Id}";
            var col = cube.GetComponent<Collider>();
            if (col != null) Destroy(col);

            cube.transform.SetParent(_beltRoot, false);

            float t = _onBelt.Count <= 1 ? 0.5f : (float)i / (_onBelt.Count - 1);
            cube.transform.localPosition = new Vector3(0f, 0.06f, t * beltLength);
            cube.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);

            var rend = cube.GetComponent<Renderer>();
            if (rend != null)
            {
                var sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                var mat = new Material(sh);
                // 已扫过的商品变暗
                mat.color = i < ScannedCount ? prod.Tint * 0.45f : prod.Tint;
                rend.material = mat;
            }
            _beltVisuals.Add(cube);
        }
    }

    private void ClearBeltVisualObjects()
    {
        foreach (var go in _beltVisuals)
            if (go != null) Destroy(go);
        _beltVisuals.Clear();
    }

    private void ClearBelt()
    {
        _onBelt.Clear();
        ClearBeltVisualObjects();
    }

    // ---------------- 交互提示 ----------------

    private void OnGUI()
    {
        if (ActiveCustomer == null) return;

        var cam = Camera.main;
        if (cam == null) return;

        Vector3 sp = cam.WorldToScreenPoint(transform.position + Vector3.up * 1.2f);
        if (sp.z <= 0f) return;

        float gw = 220f, gh = 66f;
        var r = new Rect(sp.x - gw * 0.5f, Screen.height - sp.y - gh - 10f, gw, gh);

        GUI.color = new Color(0f, 0f, 0f, 0.65f);
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = Color.white;

        var st = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 15,
            normal = { textColor = Color.white }
        };
        GUI.Label(new Rect(r.x, r.y + 6, gw, 24),
            $"${RunningTotal:0.00}  ({ScannedCount}/{_onBelt.Count})", st);

        var st2 = new GUIStyle(st) { fontSize = 12 };
        st2.normal.textColor = new Color(0.7f, 0.9f, 0.75f);
        GUI.Label(new Rect(r.x, r.y + 32, gw, 24),
            AllScanned ? "按 E 完成结算" : "按 E 扫码", st2);
    }
}