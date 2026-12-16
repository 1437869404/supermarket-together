using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 商品目录（运行时生成的静态数据表）。
///
/// 原工程的 ScriptableObject 资产在导出时丢失了引用，
/// 这里用代码重建一份可用的商品定义，供货架和收银系统使用。
/// </summary>
public static class SMProducts
{
    public class Product
    {
        public string Id;
        public string DisplayName;
        public float CostPrice;     // 进货价
        public float BasePrice;     // 建议售价
        public Color Tint;          // 货架陈列色
        public int ShelfCapacity;   // 单个槽位容量
    }

    private static List<Product> _all;
    private static Dictionary<string, Product> _byId;

    public static IReadOnlyList<Product> All
    {
        get
        {
            EnsureInit();
            return _all;
        }
    }

    public static Product Get(string id)
    {
        EnsureInit();
        return _byId.TryGetValue(id, out var p) ? p : null;
    }

    public static Product Random()
    {
        EnsureInit();
        // 注意：本类里有个同名方法 Random()，会遮蔽 UnityEngine.Random，
        // 必须写全名，否则被解析成“拿方法当对象用”而报 CS0119。
        return _all[UnityEngine.Random.Range(0, _all.Count)];
    }

    private static void EnsureInit()
    {
        if (_all != null) return;

        _all = new List<Product>
        {
            // ---- 生鲜 ----
            P("apple",     "苹果",     1.2f,  3.0f,  new Color(0.85f, 0.22f, 0.20f)),
            P("banana",    "香蕉",     0.9f,  2.6f,  new Color(0.95f, 0.82f, 0.30f)),
            P("tomato",    "番茄",     1.0f,  2.8f,  new Color(0.88f, 0.26f, 0.22f)),
            P("potato",    "土豆",     0.7f,  2.2f,  new Color(0.72f, 0.58f, 0.36f)),
            P("carrot",    "胡萝卜",   0.8f,  2.4f,  new Color(0.92f, 0.55f, 0.18f)),
            P("lettuce",   "生菜",     1.1f,  2.9f,  new Color(0.42f, 0.72f, 0.38f)),

            // ---- 饮品 ----
            P("water",     "矿泉水",   0.8f,  2.5f,  new Color(0.55f, 0.74f, 0.92f)),
            P("cola",      "可乐",     1.1f,  3.2f,  new Color(0.60f, 0.16f, 0.14f)),
            P("juice",     "果汁",     1.6f,  4.2f,  new Color(0.95f, 0.60f, 0.20f)),
            P("milk",      "牛奶",     1.4f,  3.8f,  new Color(0.96f, 0.96f, 0.94f)),
            P("coffee",    "咖啡",     2.2f,  5.6f,  new Color(0.38f, 0.26f, 0.18f)),

            // ---- 零食 ----
            P("chips",     "薯片",     1.5f,  4.0f,  new Color(0.95f, 0.78f, 0.25f)),
            P("cookie",    "饼干",     1.3f,  3.6f,  new Color(0.80f, 0.62f, 0.36f)),
            P("chocolate", "巧克力",   2.0f,  5.2f,  new Color(0.42f, 0.24f, 0.16f)),
            P("candy",     "糖果",     0.9f,  2.8f,  new Color(0.92f, 0.44f, 0.62f)),
            P("nuts",      "坚果",     2.6f,  6.4f,  new Color(0.68f, 0.48f, 0.28f)),

            // ---- 主食 ----
            P("bread",     "面包",     1.2f,  3.4f,  new Color(0.88f, 0.72f, 0.46f)),
            P("rice",      "大米",     3.4f,  7.8f,  new Color(0.94f, 0.92f, 0.86f)),
            P("noodle",    "面条",     1.6f,  4.1f,  new Color(0.92f, 0.86f, 0.66f)),
            P("egg",       "鸡蛋",     1.8f,  4.6f,  new Color(0.96f, 0.90f, 0.76f)),

            // ---- 日用 ----
            P("soap",      "香皂",     1.4f,  3.9f,  new Color(0.88f, 0.86f, 0.94f)),
            P("tissue",    "纸巾",     1.7f,  4.4f,  new Color(0.95f, 0.95f, 0.93f)),
            P("toothpaste","牙膏",     2.1f,  5.4f,  new Color(0.60f, 0.80f, 0.92f)),
            P("shampoo",   "洗发水",   2.8f,  6.8f,  new Color(0.48f, 0.62f, 0.86f)),
        };

        _byId = new Dictionary<string, Product>(_all.Count);
        foreach (var p in _all) _byId[p.Id] = p;
    }

    private static Product P(string id, string name, float cost, float price, Color tint)
    {
        return new Product
        {
            Id = id,
            DisplayName = name,
            CostPrice = cost,
            BasePrice = price,
            Tint = tint,
            ShelfCapacity = 8,
        };
    }
}