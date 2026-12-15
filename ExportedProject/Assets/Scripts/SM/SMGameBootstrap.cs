using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// 核心玩法驱动。
///
/// 独立实现，不依赖原工程里那 4025 个空壳方法。
/// 直接复用场景中已有的布置（Spawn Position / DefaultCheckoutPosition / 已烘焙的 NavMesh）
/// 和导出好的角色预制体，重建最小可玩闭环：
///
///   生成顾客 → NavMesh 随机逛货架 → 走向收银台 → 排队 → 结算入账 → 离开
///
/// 挂载方式：场景里空物体挂上即可；也可用菜单 Tools/超市/生成玩法控制器 自动创建。
/// </summary>
[DisallowMultipleComponent]
public class SMGameBootstrap : MonoBehaviour
{
    public static SMGameBootstrap Instance { get; private set; }

    [Header("顾客")]
    [Tooltip("每次生成间隔（秒）")]
    public float spawnInterval = 2.6f;
    [Tooltip("场上顾客上限")]
    public int maxCustomers = 9;
    [Tooltip("逛货架的停留次数区间")]
    public Vector2Int browseStops = new Vector2Int(1, 3);

    [Header("经济")]
    [Tooltip("开局资金")]
    public float startMoney = 500f;
    [Tooltip("单件商品基础售价")]
    public float baseItemPrice = 6.5f;

    [Header("手感")]
    [Tooltip("顾客移动速度")]
    public float customerSpeed = 1.9f;

    // ---- 运行时状态 ----
    public float Money { get; private set; }
    public int ServedCount { get; private set; }
    public int CustomerCount => _customers.Count;

    private readonly List<SMCustomer> _customers = new List<SMCustomer>();
    private readonly List<Vector3> _checkoutSpots = new List<Vector3>();
    private readonly List<Vector3> _spawnPoints = new List<Vector3>();
    private GameObject[] _characterPrefabs;

    private float _spawnTimer;
    private int _nextId;

    // ================= 初始化 =================

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoBootstrap()
    {
        if (Instance != null) return;
        // 场景里已经有手挂的就不重复创建
        if (FindObjectOfType<SMGameBootstrap>() != null) return;

        var go = new GameObject("SM Game Bootstrap");
        go.AddComponent<SMGameBootstrap>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        Money = startMoney;
        LoadCharacters();
        ScanScene();
    }

    private void LoadCharacters()
    {
        _characterPrefabs = Resources.LoadAll<GameObject>("Customers");
        if (_characterPrefabs == null || _characterPrefabs.Length == 0)
        {
            Debug.LogWarning("[SM] Resources/Customers 下没有角色预制体，将用占位胶囊代替");
            _characterPrefabs = new GameObject[0];
        }
        else
        {
            Debug.Log($"[SM] 载入角色预制体 {_characterPrefabs.Length} 个");
        }
    }

    /// <summary>从场景里找出生成点与收银点</summary>
    private void ScanScene()
    {
        _spawnPoints.Clear();
        _checkoutSpots.Clear();

        var all = FindObjectsOfType<Transform>(true);
        foreach (var t in all)
        {
            var n = t.name;

            if (n.StartsWith("Spawn Position") || n.StartsWith("First Customer Position"))
                _spawnPoints.Add(t.position);

            else if (n == "DefaultCheckoutPosition" || n.StartsWith("Checkout Position"))
                _checkoutSpots.Add(t.position);
        }

        // 兜底：没有生成点就用门口附近
        if (_spawnPoints.Count == 0)
        {
            Debug.LogWarning("[SM] 未找到 Spawn Position，使用兜底生成点");
            _spawnPoints.Add(new Vector3(0f, 0f, 12f));
        }

        // 兜底：没有收银点就沿一条线摆几个
        if (_checkoutSpots.Count == 0)
        {
            Debug.LogWarning("[SM] 未找到 DefaultCheckoutPosition，使用兜底收银点");
            for (int i = 0; i < 3; i++)
                _checkoutSpots.Add(new Vector3(-8f + i * 8f, 0f, 6f));
        }

        Debug.Log($"[SM] 生成点 {_spawnPoints.Count} 个 / 收银点 {_checkoutSpots.Count} 个");
    }

    // ================= 主循环 =================

    private void Update()
    {
        _spawnTimer -= Time.deltaTime;
        if (_spawnTimer <= 0f && _customers.Count < maxCustomers)
        {
            _spawnTimer = spawnInterval;
            SpawnCustomer();
        }

        // 清理已销毁的引用
        for (int i = _customers.Count - 1; i >= 0; i--)
        {
            if (_customers[i] == null) _customers.RemoveAt(i);
        }
    }

    private void SpawnCustomer()
    {
        Vector3 pos = _spawnPoints[Random.Range(0, _spawnPoints.Count)];

        // 贴到 NavMesh 上
        if (NavMesh.SamplePosition(pos, out var hit, 6f, NavMesh.AllAreas))
            pos = hit.position;

        GameObject go;
        if (_characterPrefabs.Length > 0)
        {
            var prefab = _characterPrefabs[Random.Range(0, _characterPrefabs.Length)];
            go = Instantiate(prefab, pos, Quaternion.identity);
            go.name = $"Customer_{_nextId++}_{prefab.name}";
            // 去掉原预制体上可能存在的空壳脚本，避免它们抢控制权
            StripStubComponents(go);
            ApplyVariantTint(go);
        }
        else
        {
            go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.transform.position = pos;
            go.name = $"Customer_{_nextId++}_placeholder";
        }

        var agent = go.GetComponent<NavMeshAgent>();
        if (agent == null) agent = go.AddComponent<NavMeshAgent>();
        agent.speed = customerSpeed;
        agent.angularSpeed = 480f;
        agent.acceleration = 14f;
        agent.stoppingDistance = 0.6f;
        agent.radius = 0.32f;
        agent.height = 1.7f;
        agent.baseOffset = 0f;

        var cust = go.GetComponent<SMCustomer>();
        if (cust == null) cust = go.AddComponent<SMCustomer>();
        cust.Setup(this, agent, _checkoutSpots);

        _customers.Add(cust);
    }

    /// <summary>
    /// 移除导出时挂上的空壳行为脚本（方法体为空的原版组件）。
    /// 只保留渲染、动画、寻路相关的组件。
    /// </summary>
    private static void StripStubComponents(GameObject root)
    {
        var keepTypes = new HashSet<string>
        {
            "Transform", "Animator", "SkinnedMeshRenderer", "MeshRenderer",
            "MeshFilter", "CapsuleCollider", "BoxCollider", "SphereCollider",
            "NavMeshAgent", "NavMeshObstacle", "Rigidbody", "LODGroup",
            "MeshCollider", "Light", "Camera", "AudioSource"
        };

        var comps = root.GetComponentsInChildren<MonoBehaviour>(true);
        foreach (var c in comps)
        {
            if (c == null) continue;
            var tn = c.GetType().Name;
            if (c is SMCustomer) continue;
            if (keepTypes.Contains(tn)) continue;

            // 只删我们自己加的类型之外的、来自原工程的空壳脚本
            // 判断依据：类型所在程序集不是 UnityEngine/AI 等
            var asm = c.GetType().Assembly.GetName().Name;
            if (asm == "Assembly-CSharp" || asm.StartsWith("Assembly-CSharp"))
                Destroy(c);
        }
    }

    /// <summary>给克隆体换一点颜色差异，让顾客看起来不是同一个人</summary>
    private static void ApplyVariantTint(GameObject go)
    {
        float hue = Random.value;
        var renderers = go.GetComponentsInChildren<Renderer>(true);
        foreach (var r in renderers)
        {
            if (r.sharedMaterial == null) continue;
            var m = new Material(r.sharedMaterial);
            var c = m.color;
            // 轻微色相偏移，保留明度
            float h, s, v;
            Color.RGBToHSV(c, out h, out s, out v);
            h = Mathf.Repeat(h + (hue - 0.5f) * 0.12f, 1f);
            m.color = Color.HSVToRGB(h, s * Random.Range(0.85f, 1.1f), v * Random.Range(0.9f, 1.05f));
            r.material = m;
        }
    }

    // ================= 对外接口 =================

    /// <summary>顾客结账完成时调用</summary>
    public void OnCustomerPaid(SMCustomer cust, int itemCount)
    {
        float amount = itemCount * baseItemPrice * Random.Range(0.9f, 1.35f);
        Money += amount;
        ServedCount++;
    }

    public void OnCustomerGone(SMCustomer cust)
    {
        _customers.Remove(cust);
    }

    /// <summary>给顾客挑一个巡逻点（NavMesh 随机采样）</summary>
    public bool TryGetRoamPoint(Vector3 near, float radius, out Vector3 result)
    {
        for (int i = 0; i < 8; i++)
        {
            Vector3 rnd = near + new Vector3(
                Random.Range(-radius, radius), 0f, Random.Range(-radius, radius));
            if (NavMesh.SamplePosition(rnd, out var hit, 3f, NavMesh.AllAreas))
            {
                result = hit.position;
                return true;
            }
        }
        result = near;
        return false;
    }

    // ================= 调试 HUD =================

    private void OnGUI()
    {
        var style = new GUIStyle(GUI.skin.box)
        {
            fontSize = 20,
            alignment = TextAnchor.MiddleLeft,
            padding = new RectOffset(12, 12, 8, 8)
        };
        var rect = new Rect(16, 16, 260, 108);
        GUI.Box(rect, GUIContent.none);
        GUI.Label(new Rect(28, 22, 240, 28), $"$ {Money:0}", style);
        GUI.Label(new Rect(28, 52, 240, 24), $"顾客 {CustomerCount}   成交 {ServedCount}",
            new GUIStyle(GUI.skin.label) { fontSize = 15, normal = { textColor = Color.white } });
        GUI.Label(new Rect(28, 78, 240, 24), $"FPS {1f / Mathf.Max(Time.smoothDeltaTime, 0.001f):0}",
            new GUIStyle(GUI.skin.label) { fontSize = 13, normal = { textColor = new Color(0.8f, 0.85f, 0.9f) } });
    }
}