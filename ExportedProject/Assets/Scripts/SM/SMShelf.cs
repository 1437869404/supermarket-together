using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 货架：管理若干槽位，每个槽位陈列一种商品与当前数量。
///
/// 顾客取货走 <see cref="TryTake"/>，员工补货走 <see cref="TryRestock"/>。
/// 陈列可视化用简单的色块实例，避免依赖导出后失效的预制体引用。
/// </summary>
public class SMShelf : MonoBehaviour
{
    [System.Serializable]
    public class Slot
    {
        public string ProductId;
        public int Count;
        public int Capacity = 8;

        // 可视化占用的实例
        [System.NonSerialized] public readonly List<GameObject> Visuals = new List<GameObject>();
    }

    [Header("货架配置")]
    [Tooltip("槽位数量（层）")]
    public int slotCount = 4;
    [Tooltip("单槽容量")]
    public int slotCapacity = 8;
    [Tooltip("每层高度")]
    public float tierHeight = 0.42f;
    [Tooltip("首层离地高度")]
    public float baseHeight = 0.55f;

    public List<Slot> Slots { get; private set; } = new List<Slot>();

    private Transform _visualRoot;
    private bool _initialized;

    public bool IsEmpty
    {
        get
        {
            foreach (var s in Slots)
                if (s.Count > 0) return false;
            return true;
        }
    }

    public float StockRatio
    {
        get
        {
            int total = 0, cap = 0;
            foreach (var s in Slots)
            {
                total += s.Count;
                cap += Mathf.Max(1, s.Capacity);
            }
            return cap == 0 ? 0f : (float)total / cap;
        }
    }

    private void Awake()
    {
        EnsureInit();
    }

    private void EnsureInit()
    {
        if (_initialized) return;
        _initialized = true;

        if (Slots.Count == 0)
        {
            for (int i = 0; i < slotCount; i++)
                Slots.Add(new Slot { Capacity = slotCapacity });
        }

        var root = new GameObject("SM_ShelfVisuals");
        root.transform.SetParent(transform, false);
        _visualRoot = root.transform;
    }

    /// <summary>给某个槽位指定商品并填满</summary>
    public void AssignProduct(int slotIndex, string productId, int count = -1)
    {
        EnsureInit();
        if (slotIndex < 0 || slotIndex >= Slots.Count) return;

        var slot = Slots[slotIndex];
        slot.ProductId = productId;
        slot.Count = count < 0 ? slot.Capacity : Mathf.Clamp(count, 0, slot.Capacity);
        RefreshVisual(slotIndex);
    }

    /// <summary>整架随机铺货（初始化用）</summary>
    public void StockRandom(System.Random rng = null)
    {
        EnsureInit();
        for (int i = 0; i < Slots.Count; i++)
        {
            var p = SMProducts.Random();
            Slots[i].ProductId = p.Id;
            Slots[i].Capacity = p.ShelfCapacity;
            Slots[i].Count = p.ShelfCapacity;
            RefreshVisual(i);
        }
    }

    /// <summary>顾客取货：成功返回商品定义</summary>
    public SMProducts.Product TryTake(int slotIndex)
    {
        EnsureInit();
        if (slotIndex < 0 || slotIndex >= Slots.Count) return null;

        var slot = Slots[slotIndex];
        if (slot.Count <= 0 || string.IsNullOrEmpty(slot.ProductId)) return null;

        slot.Count--;
        RefreshVisual(slotIndex);
        return SMProducts.Get(slot.ProductId);
    }

    /// <summary>从任意有货槽位取一个商品</summary>
    public SMProducts.Product TryTakeAny()
    {
        EnsureInit();
        // 随机挑一个非空槽位，避免总是取第一层
        var candidates = new List<int>();
        for (int i = 0; i < Slots.Count; i++)
            if (Slots[i].Count > 0) candidates.Add(i);

        if (candidates.Count == 0) return null;
        return TryTake(candidates[Random.Range(0, candidates.Count)]);
    }

    /// <summary>员工补货：返回实际补入数量</summary>
    public int TryRestock(int slotIndex, int amount)
    {
        EnsureInit();
        if (slotIndex < 0 || slotIndex >= Slots.Count) return 0;

        var slot = Slots[slotIndex];
        if (string.IsNullOrEmpty(slot.ProductId)) return 0;

        int space = slot.Capacity - slot.Count;
        int add = Mathf.Clamp(amount, 0, space);
        if (add <= 0) return 0;

        slot.Count += add;
        RefreshVisual(slotIndex);
        return add;
    }

    /// <summary>找出缺口最大的槽位，供补货员使用</summary>
    public int FindMostEmptySlot()
    {
        EnsureInit();
        int best = -1, bestGap = 0;
        for (int i = 0; i < Slots.Count; i++)
        {
            if (string.IsNullOrEmpty(Slots[i].ProductId)) continue;
            int gap = Slots[i].Capacity - Slots[i].Count;
            if (gap > bestGap) { bestGap = gap; best = i; }
        }
        return best;
    }

    // ---------------- 可视化 ----------------

    private void RefreshVisual(int slotIndex)
    {
        if (_visualRoot == null) return;

        var slot = Slots[slotIndex];
        var prod = SMProducts.Get(slot.ProductId);

        // 清掉旧的
        foreach (var go in slot.Visuals)
            if (go != null) Destroy(go);
        slot.Visuals.Clear();

        if (prod == null || slot.Count <= 0) return;

        // 每层用若干小方块表示剩余数量（最多显示 8 个）
        int show = Mathf.Min(slot.Count, 8);
        float y = baseHeight + slotIndex * tierHeight;

        for (int i = 0; i < show; i++)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = $"g_{prod.Id}";
            // 去掉碰撞体，避免挡住玩家/顾客
            var col = cube.GetComponent<Collider>();
            if (col != null) Destroy(col);

            cube.transform.SetParent(_visualRoot, false);

            float x = -0.32f + (i % 4) * 0.21f;
            float z = -0.10f + (i / 4) * 0.20f;
            cube.transform.localPosition = new Vector3(x, y, z);
            cube.transform.localScale = new Vector3(0.16f, 0.20f, 0.16f);

            var rend = cube.GetComponent<Renderer>();
            if (rend != null)
            {
                var mat = new Material(Shader.Find("Universal Render Pipeline/Lit")
                                       ?? Shader.Find("Standard"));
                mat.color = prod.Tint;
                rend.material = mat;
            }
            slot.Visuals.Add(cube);
        }
    }

    // ---------------- 调试 ----------------

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.2f, 0.9f, 0.4f, 0.35f);
        for (int i = 0; i < slotCount; i++)
        {
            var p = transform.position + Vector3.up * (baseHeight + i * tierHeight);
            Gizmos.DrawWireCube(p, new Vector3(1.0f, 0.06f, 0.7f));
        }
    }
}