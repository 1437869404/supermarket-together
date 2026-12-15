using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// 存档：把关键进度写到 persistentDataPath。
///
/// 用 JsonUtility + 简单的 DTO，避免依赖 Newtonsoft（虽然工程里有）。
/// </summary>
public class SMSaveManager : MonoBehaviour
{
    public static SMSaveManager Instance { get; private set; }

    [Serializable]
    public class ShelfSlotDto
    {
        public string productId;
        public int count;
        public int capacity;
    }

    [Serializable]
    public class ShelfDto
    {
        public List<ShelfSlotDto> slots = new List<ShelfSlotDto>();
    }

    [Serializable]
    public class EmployeeDto
    {
        public int role;     // 0=收银 1=补货 2=保安
        public float x, y, z;
    }

    [Serializable]
    public class SaveData
    {
        public int version = 1;
        public float money;
        public int served;
        public int day;
        public float globalPriceMultiplier = 1f;
        public List<ShelfDto> shelves = new List<ShelfDto>();
        public List<EmployeeDto> employees = new List<EmployeeDto>();
        public List<int> upgradeLevels = new List<int>();
        public string savedAt;
    }

    private string SavePath =>
        Path.Combine(Application.persistentDataPath, "sm_save.json");

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoCreate()
    {
        if (Instance != null || FindObjectOfType<SMSaveManager>() != null) return;
        var go = new GameObject("SM Save Manager");
        go.AddComponent<SMSaveManager>();
    }

    private void Start()
    {
        // 自动读档
        Load();
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause) Save();
    }

    private void OnApplicationQuit()
    {
        Save();
    }

    // ---------------- 保存 ----------------

    public void Save()
    {
        try
        {
            var d = new SaveData();
            if (SMGameBootstrap.Instance != null)
            {
                d.money = SMGameBootstrap.Instance.Money;
                d.served = SMGameBootstrap.Instance.ServedCount;
                d.day = SMGameBootstrap.Instance.Day;
            }
            if (SMPriceManager.Instance != null)
                d.globalPriceMultiplier = SMPriceManager.Instance.globalMultiplier;

            if (SMStoreManager.Instance != null)
            {
                foreach (var s in SMStoreManager.Instance.Shelves)
                {
                    var sd = new ShelfDto();
                    foreach (var slot in s.Slots)
                        sd.slots.Add(new ShelfSlotDto
                        {
                            productId = slot.ProductId,
                            count = slot.Count,
                            capacity = slot.Capacity
                        });
                    d.shelves.Add(sd);
                }
            }

            if (SMEmployeeManager.Instance != null)
            {
                foreach (var e in SMEmployeeManager.Instance.Employees)
                {
                    if (e == null) continue;
                    d.employees.Add(new EmployeeDto
                    {
                        role = (int)e.role,
                        x = e.transform.position.x,
                        y = e.transform.position.y,
                        z = e.transform.position.z
                    });
                }
            }

            if (SMUpgradeManager.Instance != null)
                foreach (var u in SMUpgradeManager.Instance.All)
                    d.upgradeLevels.Add(u.Level);

            d.savedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            File.WriteAllText(SavePath, JsonUtility.ToJson(d, true));
            Debug.Log($"[SM] 已存档 -> {SavePath}");
        }
        catch (Exception e)
        {
            Debug.LogError($"[SM] 存档失败: {e.Message}");
        }
    }

    // ---------------- 读取 ----------------

    public bool Load()
    {
        try
        {
            if (!File.Exists(SavePath)) return false;

            var json = File.ReadAllText(SavePath);
            var d = JsonUtility.FromJson<SaveData>(json);
            if (d == null) return false;

            if (SMGameBootstrap.Instance != null)
            {
                SMGameBootstrap.Instance.SetMoney(d.money);
                SMGameBootstrap.Instance.RestoreServed(d.served);
                SMGameBootstrap.Instance.Day = d.day;
            }
            if (SMPriceManager.Instance != null)
                SMPriceManager.Instance.globalMultiplier = d.globalPriceMultiplier;

            if (SMStoreManager.Instance != null && d.shelves.Count > 0)
            {
                int n = Mathf.Min(d.shelves.Count, SMStoreManager.Instance.Shelves.Count);
                for (int i = 0; i < n; i++)
                {
                    var s = SMStoreManager.Instance.Shelves[i];
                    var sd = d.shelves[i];
                    int m = Mathf.Min(sd.slots.Count, s.Slots.Count);
                    for (int j = 0; j < m; j++)
                    {
                        s.Slots[j].ProductId = sd.slots[j].productId;
                        s.Slots[j].Count = sd.slots[j].count;
                        s.Slots[j].Capacity = sd.slots[j].capacity;
                    }
                }
            }

            if (SMEmployeeManager.Instance != null)
            {
                foreach (var ed in d.employees)
                    SMEmployeeManager.Instance.Hire((SMEmployee.Role)ed.role, true);
            }

            if (SMUpgradeManager.Instance != null && d.upgradeLevels.Count > 0)
            {
                int n = Mathf.Min(d.upgradeLevels.Count, SMUpgradeManager.Instance.All.Count);
                for (int i = 0; i < n; i++)
                    SMUpgradeManager.Instance.All[i].Level = d.upgradeLevels[i];
                SMUpgradeManager.Instance.ApplyEffects();
            }

            Debug.Log($"[SM] 已读档: 钱={d.money:0} 天数={d.day} ({d.savedAt})");
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"[SM] 读档失败: {e.Message}");
            return false;
        }
    }

    public void DeleteSave()
    {
        try
        {
            if (File.Exists(SavePath)) File.Delete(SavePath);
            Debug.Log("[SM] 存档已删除");
        }
        catch (Exception e)
        {
            Debug.LogError($"[SM] 删除存档失败: {e.Message}");
        }
    }

    // ---------------- 按钮 ----------------

    private void OnGUI()
    {
        var r = new Rect(16, Screen.height - 92, 108, 34);
        if (GUI.Button(r, "存档")) Save();

        var r2 = new Rect(16, Screen.height - 52, 108, 34);
        if (GUI.Button(r2, "读档")) Load();
    }
}