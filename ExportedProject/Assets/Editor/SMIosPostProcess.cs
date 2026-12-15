using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Callbacks;
using UnityEngine;

/// <summary>
/// iOS 构建后处理：补 Info.plist 里联机需要的键。
///
/// SMNetwork 用 UDP 做局域网联机，iOS 14+ 要求声明本地网络用途，
/// 否则第一次搜索局域网设备时会被系统静默拒绝。
/// </summary>
public class SMIosPostProcess
{
    [PostProcessBuild(100)]
    public static void OnPostProcessBuild(BuildTarget target, string pathToBuiltProject)
    {
        if (target != BuildTarget.iOS) return;

        string plistPath = Path.Combine(pathToBuiltProject, "Info.plist");
        if (!File.Exists(plistPath))
        {
            Debug.LogWarning($"[SM] 未找到 Info.plist: {plistPath}");
            return;
        }

        // ---- 本地网络（局域网联机）----
        SetPlistString(plistPath, "NSLocalNetworkUsageDescription",
            "本游戏需要访问本地网络，用于同一 WiFi 下的多人联机");

        // ---- Bonjour 服务类型（UDP 广播场景）----
        AddPlistArrayItem(plistPath, "NSBonjourServices", "_supermarket._udp");

        // ---- 允许 http（如果后续要连自建服务器）----
        SetPlistBool(plistPath, "NSAppTransportSecurity_NSAllowsArbitraryLoads", true);

        Debug.Log("[SM] Info.plist 已补充本地网络权限");
    }

    private static void SetPlistString(string plistPath, string key, string value)
    {
        string content = File.ReadAllText(plistPath);
        string entry = $"<key>{key}</key>\n\t<string>{value}</string>";

        if (content.Contains($"<key>{key}</key>"))
        {
            // 已存在就跳过（避免重复键导致 plist 损坏）
            return;
        }

        int idx = content.LastIndexOf("</dict>");
        if (idx < 0) return;
        content = content.Insert(idx, "\t" + entry + "\n");
        File.WriteAllText(plistPath, content);
    }

    private static void AddPlistArrayItem(string plistPath, string arrayKey, string item)
    {
        string content = File.ReadAllText(plistPath);

        if (content.Contains($"<key>{arrayKey}</key>"))
            return;   // 已有该数组，保持原样

        string block = $"<key>{arrayKey}</key>\n\t<array>\n\t\t<string>{item}</string>\n\t</array>";

        int idx = content.LastIndexOf("</dict>");
        if (idx < 0) return;
        content = content.Insert(idx, "\t" + block + "\n");
        File.WriteAllText(plistPath, content);
    }

    private static void SetPlistBool(string plistPath, string key, bool value)
    {
        // 复杂嵌套键（NSAppTransportSecurity.NSAllowsArbitraryLoads）用整块插入
        if (key == "NSAppTransportSecurity_NSAllowsArbitraryLoads")
        {
            string content = File.ReadAllText(plistPath);
            if (content.Contains("NSAppTransportSecurity")) return;

            string block = "<key>NSAppTransportSecurity</key>\n\t<dict>\n\t\t<key>NSAllowsArbitraryLoads</key>\n\t\t<true/>\n\t</dict>";
            int idx = content.LastIndexOf("</dict>");
            if (idx < 0) return;
            content = content.Insert(idx, "\t" + block + "\n");
            File.WriteAllText(plistPath, content);
            return;
        }

        string c = File.ReadAllText(plistPath);
        if (c.Contains($"<key>{key}</key>")) return;

        string entry = $"<key>{key}</key>\n\t<{(value ? "true" : "false")}/>";
        int i = c.LastIndexOf("</dict>");
        if (i < 0) return;
        c = c.Insert(i, "\t" + entry + "\n");
        File.WriteAllText(plistPath, c);
    }
}