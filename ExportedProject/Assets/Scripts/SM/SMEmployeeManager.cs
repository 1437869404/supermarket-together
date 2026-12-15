using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// 员工管理：雇佣、工资结算、数量上限。
///
/// 员工用和顾客同一套角色预制体，挂 SMEmployee 驱动行为。
/// </summary>
public class SMEmployeeManager : MonoBehaviour
{
    public static SMEmployeeManager Instance { get; private set; }

    [Header("雇佣成本")]
    public float cashierCost = 450f;
    public float restockerCost = 380f;
    public float guardCost = 520f;

    [Header("工资（每天）")]
    public float cashierWage = 60f;
    public float restockerWage = 55f;
    public float guardWage = 70f;

    [Header("上限")]
    public int maxPerRole = 4;

    public List<SMEmployee> Employees { get; private set; } = new List<SMEmployee>();

    private GameObject[] _characterPrefabs;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
        _characterPrefabs = Resources.LoadAll<GameObject>("Customers");
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoCreate()
    {
        if (Instance != null || FindObjectOfType<SMEmployeeManager>() != null) return;
        var go = new GameObject("SM Employee Manager");
        go.AddComponent<SMEmployeeManager>();
    }

    public int CountOf(SMEmployee.Role role)
    {
        int n = 0;
        foreach (var e in Employees)
            if (e != null && e.role == role) n++;
        return n;
    }

    public float CostOf(SMEmployee.Role role)
    {
        switch (role)
        {
            case SMEmployee.Role.Cashier: return cashierCost;
            case SMEmployee.Role.Restocker: return restockerCost;
            default: return guardCost;
        }
    }

    public float WageOf(SMEmployee.Role role)
    {
        switch (role)
        {
            case SMEmployee.Role.Cashier: return cashierWage;
            case SMEmployee.Role.Restocker: return restockerWage;
            default: return guardWage;
        }
    }

    /// <summary>雇佣一名员工，成功返回实例</summary>
    /// <param name="free">true 表示读档恢复，不扣钱</param>
    public SMEmployee Hire(SMEmployee.Role role, bool free = false)
    {
        if (CountOf(role) >= maxPerRole)
        {
            if (!free) Debug.LogWarning($"[SM] {role} 已达上限 {maxPerRole}");
            return null;
        }

        float cost = CostOf(role);
        if (!free && SMGameBootstrap.Instance != null)
        {
            if (!SMGameBootstrap.Instance.Spend(cost))
            {
                Debug.LogWarning($"[SM] 钱不够雇佣 {role}（需要 {cost}）");
                return null;
            }
        }

        Vector3 home = FindHome(role);

        GameObject go;
        if (_characterPrefabs != null && _characterPrefabs.Length > 0)
        {
            var prefab = _characterPrefabs[Random.Range(0, _characterPrefabs.Length)];
            go = Instantiate(prefab, home, Quaternion.identity);
            go.name = $"Employee_{role}_{Employees.Count}";
            StripStubs(go);
        }
        else
        {
            go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = $"Employee_{role}_{Employees.Count}";
            go.transform.position = home;
        }

        var emp = go.AddComponent<SMEmployee>();
        emp.Init(role, home);
        Employees.Add(emp);

        Debug.Log($"[SM] 雇佣 {role}，花费 {cost}");
        return emp;
    }

    /// <summary>解雇</summary>
    public void Fire(SMEmployee emp)
    {
        if (emp == null) return;
        Employees.Remove(emp);
        Destroy(emp.gameObject);
    }

    /// <summary>每日工资总额</summary>
    public float TotalWage()
    {
        float sum = 0f;
        foreach (var e in Employees)
            if (e != null) sum += WageOf(e.role);
        return sum;
    }

    private Vector3 FindHome(SMEmployee.Role role)
    {
        string[] hints;
        switch (role)
        {
            case SMEmployee.Role.Cashier:
                hints = new[] { "Cashiers", "Checkout Manager", "DefaultCheckoutPosition" };
                break;
            case SMEmployee.Role.Restocker:
                hints = new[] { "Restockers", "RestockerManager", "Restocker Spawn Position (1)" };
                break;
            default:
                hints = new[] { "Spawn Position (1)", "DefaultCheckoutPosition" };
                break;
        }

        foreach (var h in hints)
        {
            var t = GameObject.Find(h);
            if (t != null)
            {
                Vector3 p = t.transform.position + new Vector3(
                    Random.Range(-1.2f, 1.2f), 0f, Random.Range(-1.2f, 1.2f));
                if (NavMesh.SamplePosition(p, out var hit, 4f, NavMesh.AllAreas))
                    return hit.position;
                return p;
            }
        }

        // 兜底：玩家附近
        if (SMGameBootstrap.Instance != null)
            return SMGameBootstrap.Instance.transform.position + Vector3.forward * 2f;
        return Vector3.zero;
    }

    private static void StripStubs(GameObject root)
    {
        var comps = root.GetComponentsInChildren<MonoBehaviour>(true);
        foreach (var c in comps)
        {
            if (c == null) continue;
            var asm = c.GetType().Assembly.GetName().Name;
            if (asm.StartsWith("Assembly-CSharp") && !(c is SMEmployee))
                Destroy(c);
        }
    }

    // ---------------- 调试面板 ----------------

    private bool _show;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.H)) _show = !_show;
    }

    private void OnGUI()
    {
        if (!_show) return;

        var rect = new Rect(Screen.width - 300, 60, 286, 250);
        GUI.Box(rect, "员工管理");
        GUILayout.BeginArea(new Rect(rect.x + 10, rect.y + 24, rect.width - 20, rect.height - 34));

        DrawRole(SMEmployee.Role.Cashier, "收银员");
        DrawRole(SMEmployee.Role.Restocker, "补货员");
        DrawRole(SMEmployee.Role.Guard, "保安");

        GUILayout.Space(8);
        GUILayout.Label($"每日工资合计 ${TotalWage():0}");

        GUILayout.EndArea();
    }

    private void DrawRole(SMEmployee.Role r, string label)
    {
        GUILayout.BeginHorizontal();
        GUILayout.Label($"{label} x{CountOf(r)}", GUILayout.Width(100));
        if (GUILayout.Button($"雇佣 ${CostOf(r):0}", GUILayout.Width(120)))
            Hire(r);
        GUILayout.EndHorizontal();
    }
}