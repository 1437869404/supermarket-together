using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 进货系统：花钱订货 → 货进入待入库队列 → 补货员上架。
///
/// 这是经营闭环的关键一环：花钱进货 → 上架 → 顾客买 → 收钱 → 再进货/升级。
/// 快捷键 O 打开订货面板。
/// </summary>
public class SMOrderSystem : MonoBehaviour
{
    public static SMOrderSystem Instance { get; private set; }

    [Header("配送")]
    [Tooltip("下单到到货的延迟（秒）")]
    public float deliveryDelay = 6f;
    [Tooltip("单次订货数量")]
    public int orderBatch = 16;

    /// <summary>待入库商品（已付款、等待上架）</summary>
    public class PendingGood
    {
        public string ProductId;
        public int Count;
        public float ArriveAt;
    }

    private readonly List<PendingGood> _pending = new List<PendingGood>();
    private readonly List<PendingGood> _ready = new List<PendingGood>();

    private bool _show;
    private Vector2 _scroll;

    /// <summary>已到货、可上架的商品总数</summary>
    public int ReadyCount
    {
        get
        {
            int n = 0;
            foreach (var p in _ready) n += p.Count;
            return n;
        }
    }

    /// <summary>在途商品总数</summary>
    public int PendingCount
    {
        get
        {
            int n = 0;
            foreach (var p in _pending) n += p.Count;
            return n;
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoCreate()
    {
        if (Instance != null || FindObjectOfType<SMOrderSystem>() != null) return;
        var go = new GameObject("SM Order System");
        go.AddComponent<SMOrderSystem>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.O)) _show = !_show;

        // 到货检查
        float now = Time.time;
        for (int i = _pending.Count - 1; i >= 0; i--)
        {
            if (now < _pending[i].ArriveAt) continue;
            var g = _pending[i];
            _pending.RemoveAt(i);

            // 合并到 ready
            var exist = _ready.Find(r => r.ProductId == g.ProductId);
            if (exist != null) exist.Count += g.Count;
            else _ready.Add(g);

            if (SMAudio.Instance != null) SMAudio.Instance.Stock();
        }
    }

    // ---------------- 下单 ----------------

    public float CostOf(SMProducts.Product p, int qty)
    {
        if (p == null) return 0f;
        // 批量进货有小幅折扣
        float discount = qty >= 32 ? 0.90f : (qty >= 16 ? 0.95f : 1f);
        return p.CostPrice * qty * discount;
    }

    public bool Order(string productId, int qty = 0)
    {
        var p = SMProducts.Get(productId);
        if (p == null) return false;

        int n = qty > 0 ? qty : orderBatch;
        float cost = CostOf(p, n);

        if (SMGameBootstrap.Instance == null) return false;
        if (!SMGameBootstrap.Instance.Spend(cost))
        {
            if (SMAudio.Instance != null) SMAudio.Instance.Deny();
            Debug.Log($"[SM] 进货失败，钱不够（需要 {cost:0}）");
            return false;
        }

        _pending.Add(new PendingGood
        {
            ProductId = productId,
            Count = n,
            ArriveAt = Time.time + deliveryDelay,
        });

        Debug.Log($"[SM] 订购 {p.DisplayName} x{n}，花费 {cost:0}");
        return true;
    }

    /// <summary>补货员取货：从待入库队列里拿一批，上架到货架</summary>
    public bool TryPullForShelf(SMShelf shelf, int slotIndex)
    {
        if (shelf == null || _ready.Count == 0) return false;

        var slot = shelf.Slots[slotIndex];
        if (string.IsNullOrEmpty(slot.ProductId)) return false;

        // 找匹配商品
        var match = _ready.Find(r => r.ProductId == slot.ProductId && r.Count > 0);
        if (match == null) return false;

        int need = slot.Capacity - slot.Count;
        if (need <= 0) return false;

        int take = Mathf.Min(need, match.Count);
        int moved = shelf.TryRestock(slotIndex, take);
        match.Count -= moved;
        if (match.Count <= 0) _ready.Remove(match);

        return moved > 0;
    }

    /// <summary>是否还有未上架的该商品</summary>
    public bool HasReady(string productId)
    {
        foreach (var r in _ready)
            if (r.ProductId == productId && r.Count > 0) return true;
        return false;
    }

    // ---------------- 界面 ----------------

    private void OnGUI()
    {
        if (!_show) return;

        float w = 470f, h = Mathf.Min(Screen.height - 80f, 580f);
        var panel = new Rect((Screen.width - w) * 0.5f,
            (Screen.height - h) * 0.5f, w, h);

        GUI.color = new Color(0.06f, 0.07f, 0.09f, 0.94f);
        GUI.DrawTexture(panel, Texture2D.whiteTexture);
        GUI.color = Color.white;

        var title = new GUIStyle(GUI.skin.label)
        {
            fontSize = 17, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter,
        };
        title.normal.textColor = new Color(0.92f, 0.94f, 0.97f);
        GUI.Label(new Rect(panel.x, panel.y + 8, w, 26), "进货", title);

        GUILayout.BeginArea(new Rect(panel.x + 14, panel.y + 40, w - 28, h - 56));

        var info = new GUIStyle(GUI.skin.label) { fontSize = 13 };
        info.normal.textColor = new Color(0.8f, 0.84f, 0.88f);
        GUILayout.Label($"在途 {PendingCount}   待上架 {ReadyCount}   余额 " +
            $"${(SMGameBootstrap.Instance?.Money ?? 0f):0}", info);

        GUILayout.Space(6);

        _scroll = GUILayout.BeginScrollView(_scroll);

        foreach (var p in SMProducts.All)
        {
            GUILayout.BeginHorizontal();

            var ns = new GUIStyle(GUI.skin.label) { fontSize = 12 };
            ns.normal.textColor = new Color(0.86f, 0.88f, 0.91f);
            GUILayout.Label(p.DisplayName, ns, GUILayout.Width(70));

            var ps = new GUIStyle(GUI.skin.label) { fontSize = 11 };
            ps.normal.textColor = new Color(0.62f, 0.68f, 0.75f);
            GUILayout.Label($"进价 ${p.CostPrice:0.0}", ps, GUILayout.Width(74));

            float c16 = CostOf(p, 16);
            bool afford = (SMGameBootstrap.Instance?.Money ?? 0f) >= c16;

            var btnStyle = new GUIStyle(GUI.skin.button) { fontSize = 11 };
            if (!afford) btnStyle.normal.textColor = new Color(0.55f, 0.5f, 0.5f);

            if (GUILayout.Button($"订 16  (${c16:0})", btnStyle, GUILayout.Width(110)))
                Order(p.Id, 16);

            GUILayout.EndHorizontal();
        }

        GUILayout.EndScrollView();
        GUILayout.EndArea();

        var hint = new GUIStyle(GUI.skin.label)
        {
            fontSize = 11, alignment = TextAnchor.MiddleRight,
        };
        hint.normal.textColor = new Color(0.6f, 0.64f, 0.70f);
        GUI.Label(new Rect(panel.x, panel.y + h - 20, w - 12, 16),
            $"到货 {deliveryDelay:0}s  ·  O 关闭", hint);
    }
}