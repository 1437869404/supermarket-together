using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 商店管理器：负责货架阵列的生成与全局库存调度。
///
/// 原版货架是 Rack Manager 运行时生成的（导出后逻辑为空），
/// 这里改为自己程序化布设：中央区域 2 列 × 4 排货架，
/// 每排货架用 SMShelf 管理槽位与库存，并在货架上有可视化色块。
/// </summary>
public class SMStoreManager : MonoBehaviour
{
    public static SMStoreManager Instance { get; private set; }

    [Header("货架布局")]
    public int rows = 4;
    public int cols = 2;
    public float rowSpacing = 5.0f;
    public float colSpacing = 5.2f;
    public Vector3 origin = new Vector3(0f, 0f, -2f);

    [Header("货架尺寸")]
    public float shelfWidth = 3.2f;
    public float shelfDepth = 1.0f;
    public float shelfHeight = 2.1f;

    public List<SMShelf> Shelves { get; private set; } = new List<SMShelf>();

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;

        BuildShelves();
    }

    private void BuildShelves()
    {
        var root = new GameObject("SM_Shelves");
        root.transform.SetParent(transform, false);

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                float x = origin.x + (c - (cols - 1) * 0.5f) * colSpacing;
                float z = origin.z + (r - (rows - 1) * 0.5f) * rowSpacing;

                var go = new GameObject($"SM_Shelf_{r}_{c}");
                go.transform.SetParent(root.transform, false);
                go.transform.position = new Vector3(x, 0f, z);

                // 货架主体（视觉 + 碰撞）
                BuildShelfBody(go.transform);

                var shelf = go.AddComponent<SMShelf>();
                shelf.slotCount = 4;
                shelf.slotCapacity = 8;
                shelf.StockRandom();

                Shelves.Add(shelf);
            }
        }

        Debug.Log($"[SM] 生成货架 {Shelves.Count} 个 (rows={rows}, cols={cols})");
    }

    /// <summary>用基础几何体拼一个货架：立柱 + 层板 + 背板</summary>
    private void BuildShelfBody(Transform parent)
    {
        var metal = new Color(0.55f, 0.57f, 0.60f);
        var board = new Color(0.88f, 0.88f, 0.86f);

        // 背板
        AddBox(parent, "back", new Vector3(0f, shelfHeight * 0.5f, -shelfDepth * 0.5f),
            new Vector3(shelfWidth, shelfHeight, 0.06f), board);

        // 四根立柱
        float hw = shelfWidth * 0.5f - 0.06f;
        float hd = shelfDepth * 0.5f - 0.06f;
        foreach (var sx in new[] { -1f, 1f })
        {
            foreach (var sz in new[] { -1f, 1f })
            {
                AddBox(parent, "post",
                    new Vector3(sx * hw, shelfHeight * 0.5f, sz * hd),
                    new Vector3(0.08f, shelfHeight, 0.08f), metal);
            }
        }

        // 层板（4 层）
        for (int i = 0; i < 4; i++)
        {
            float y = 0.55f + i * 0.42f;
            AddBox(parent, "tier", new Vector3(0f, y, 0f),
                new Vector3(shelfWidth * 0.96f, 0.05f, shelfDepth * 0.92f), board);
        }

        // 顶帽
        AddBox(parent, "cap", new Vector3(0f, shelfHeight, 0f),
            new Vector3(shelfWidth, 0.06f, shelfDepth), metal);
    }

    private static void AddBox(Transform parent, string name, Vector3 localPos,
        Vector3 size, Color color)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = size;

        var col = go.GetComponent<Collider>();
        if (col != null) Destroy(col);

        var rend = go.GetComponent<Renderer>();
        if (rend != null)
        {
            var sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var mat = new Material(sh);
            mat.color = color;
            rend.material = mat;
        }
    }

    // ---------------- 库存调度 ----------------

    /// <summary>随机找一个有货的货架取一个商品</summary>
    public SMProducts.Product TakeAnyProduct(out SMShelf fromShelf)
    {
        fromShelf = null;
        if (Shelves.Count == 0) return null;

        // 先随机尝试若干次，避免遍历全部
        for (int i = 0; i < 12; i++)
        {
            var s = Shelves[Random.Range(0, Shelves.Count)];
            var p = s.TryTakeAny();
            if (p != null) { fromShelf = s; return p; }
        }

        // 兜底遍历
        foreach (var s in Shelves)
        {
            var p = s.TryTakeAny();
            if (p != null) { fromShelf = s; return p; }
        }
        return null;
    }

    /// <summary>所有货架的缺货总量（0~1，1 表示全空）</summary>
    public float EmptyRatio()
    {
        if (Shelves.Count == 0) return 0f;
        float sum = 0f;
        foreach (var s in Shelves) sum += (1f - s.StockRatio);
        return sum / Shelves.Count;
    }

    /// <summary>找一个最需要补货的货架</summary>
    public SMShelf FindNeediestShelf()
    {
        SMShelf best = null;
        int bestGap = 0;
        foreach (var s in Shelves)
        {
            int slot = s.FindMostEmptySlot();
            if (slot < 0) continue;
            int gap = s.Slots[slot].Capacity - s.Slots[slot].Count;
            if (gap > bestGap) { bestGap = gap; best = s; }
        }
        return best;
    }
}