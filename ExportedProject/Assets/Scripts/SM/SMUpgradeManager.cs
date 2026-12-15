using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 店铺升级：提升顾客上限、货架容量、移动速度等。
///
/// 每项升级有等级、成本曲线；购买后立即生效。
/// </summary>
public class SMUpgradeManager : MonoBehaviour
{
    public static SMUpgradeManager Instance { get; private set; }

    public class UpgradeDef
    {
        public string Id;
        public string Title;
        public string Desc;
        public int MaxLevel = 5;
        public float BaseCost = 300f;
        public float CostGrowth = 1.85f;
        public int Level;
    }

    private readonly List<UpgradeDef> _defs = new List<UpgradeDef>();

    public IReadOnlyList<UpgradeDef> All => _defs;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
        EnsureDefs();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoCreate()
    {
        if (Instance != null || FindObjectOfType<SMUpgradeManager>() != null) return;
        var go = new GameObject("SM Upgrade Manager");
        go.AddComponent<SMUpgradeManager>();
    }

    private void EnsureDefs()
    {
        if (_defs.Count > 0) return;

        _defs.Add(new UpgradeDef
        {
            Id = "capacity", Title = "客流上限", Desc = "增加同时进场顾客数",
            BaseCost = 320f, CostGrowth = 1.9f
        });
        _defs.Add(new UpgradeDef
        {
            Id = "shelf", Title = "货架容量", Desc = "每个槽位可放更多商品",
            BaseCost = 420f, CostGrowth = 2.0f
        });
        _defs.Add(new UpgradeDef
        {
            Id = "speed", Title = "员工效率", Desc = "员工移动与补货更快",
            BaseCost = 480f, CostGrowth = 2.1f
        });
        _defs.Add(new UpgradeDef
        {
            Id = "marketing", Title = "营销推广", Desc = "顾客进店更快、消费更高",
            BaseCost = 560f, CostGrowth = 2.2f
        });
    }

    public UpgradeDef Get(string id)
    {
        foreach (var d in _defs) if (d.Id == id) return d;
        return null;
    }

    public float CostOf(UpgradeDef d)
    {
        return d.BaseCost * Mathf.Pow(d.CostGrowth, d.Level);
    }

    public bool TryBuy(string id)
    {
        var d = Get(id);
        if (d == null || d.Level >= d.MaxLevel) return false;

        float cost = CostOf(d);
        if (SMGameBootstrap.Instance == null || SMGameBootstrap.Instance.Money < cost)
            return false;

        SMGameBootstrap.Instance.Spend(cost);
        d.Level++;
        ApplyEffects();
        return true;
    }

    /// <summary>把升级效果同步到各系统</summary>
    public void ApplyEffects()
    {
        var cap = Get("capacity");
        var shelf = Get("shelf");
        var speed = Get("speed");
        var mkt = Get("marketing");

        if (SMGameBootstrap.Instance != null)
        {
            SMGameBootstrap.Instance.maxCustomers = 9 + (cap?.Level ?? 0) * 2;
            SMGameBootstrap.Instance.spawnInterval =
                Mathf.Max(1.0f, 2.6f - (mkt?.Level ?? 0) * 0.25f);
        }

        if (SMStoreManager.Instance != null)
        {
            int extra = (shelf?.Level ?? 0) * 3;
            foreach (var s in SMStoreManager.Instance.Shelves)
                foreach (var slot in s.Slots)
                    slot.Capacity = 8 + extra;
        }

        if (SMEmployeeManager.Instance != null)
        {
            float mult = 1f + (speed?.Level ?? 0) * 0.15f;
            foreach (var e in SMEmployeeManager.Instance.Employees)
                if (e != null) e.moveSpeed = 2.2f * mult;
        }
    }

    // ---------------- 界面 ----------------

    private bool _show;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.U)) _show = !_show;
    }

    private void OnGUI()
    {
        if (!_show) return;

        var rect = new Rect(Screen.width - 320, 60, 306, 300);
        GUI.Box(rect, "店铺升级");
        GUILayout.BeginArea(new Rect(rect.x + 10, rect.y + 24, rect.width - 20, rect.height - 34));

        foreach (var d in _defs)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label($"{d.Title} Lv.{d.Level}/{d.MaxLevel}", GUILayout.Width(140));
            if (d.Level >= d.MaxLevel)
                GUILayout.Label("已满级", GUILayout.Width(130));
            else if (GUILayout.Button($"${CostOf(d):0}", GUILayout.Width(130)))
                TryBuy(d.Id);
            GUILayout.EndHorizontal();
            var small = new GUIStyle(GUI.skin.label) { fontSize = 11 };
            GUILayout.Label(d.Desc, small);
            GUILayout.Space(4);
        }

        GUILayout.EndArea();
    }
}