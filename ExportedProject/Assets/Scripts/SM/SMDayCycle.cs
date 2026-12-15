using UnityEngine;

/// <summary>
/// 日夜循环与日终结算。
///
/// 每天营业固定时长，结束后弹出结算面板：
///   营业额 − 员工工资 − 偷窃损失 = 当日净利
/// 确认后进入下一天，时间重置。
/// </summary>
public class SMDayCycle : MonoBehaviour
{
    public static SMDayCycle Instance { get; private set; }

    [Header("营业时间")]
    [Tooltip("一天的营业时长（秒）")]
    public float dayLength = 180f;
    [Tooltip("开场/收场的日光强度渐变时长")]
    public float fadeTime = 6f;

    public float DayProgress { get; private set; }
    public bool DayEnded { get; private set; }

    // 当日累计
    private float _dayStartMoney;
    private float _dayRevenue;
    private float _dayWages;
    private float _dayTheft;
    private int _dayServed;

    // 结算面板数据
    private float _lastRevenue;
    private float _lastWages;
    private float _lastTheft;
    private float _lastNet;
    private int _lastServed;

    private float _timer;
    private bool _showingResult;

    private Light[] _sunLights;
    private float[] _sunBaseIntensity;
    private Color _ambientBase;
    private bool _ambientCaptured;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
        BeginDay();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoCreate()
    {
        if (Instance != null || FindObjectOfType<SMDayCycle>() != null) return;
        var go = new GameObject("SM Day Cycle");
        go.AddComponent<SMDayCycle>();
    }

    // ---------------- 天切换 ----------------

    public void BeginDay()
    {
        DayEnded = false;
        DayProgress = 0f;
        _timer = 0f;
        _showingResult = false;

        _dayStartMoney = SMGameBootstrap.Instance != null ? SMGameBootstrap.Instance.Money : 0f;
        _dayRevenue = 0f;
        _dayWages = 0f;
        _dayTheft = 0f;
        _dayServed = 0;

        if (SMEmployeeManager.Instance != null)
            _dayWages = SMEmployeeManager.Instance.TotalWage();

        CaptureLights();
        Debug.Log($"[SM] 第 {SMGameBootstrap.Instance?.Day ?? 1} 天开始，日薪支出 {_dayWages:0}");
    }

    private void CaptureLights()
    {
        if (_ambientCaptured) return;
        _ambientCaptured = true;

        _sunLights = FindObjectsOfType<Light>();
        _sunBaseIntensity = new float[_sunLights.Length];
        for (int i = 0; i < _sunLights.Length; i++)
            _sunBaseIntensity[i] = _sunLights[i].intensity;

        _ambientBase = RenderSettings.ambientLight;
    }

    // ---------------- 主循环 ----------------

    private void Update()
    {
        if (DayEnded)
        {
            if (_showingResult && Input.GetKeyDown(KeyCode.Return))
                NextDay();
            return;
        }

        _timer += Time.deltaTime;
        DayProgress = Mathf.Clamp01(_timer / Mathf.Max(1f, dayLength));

        UpdateLighting();

        if (DayProgress >= 1f)
            EndDay();
    }

    /// <summary>按进度调整环境光，模拟从早到晚再到打烊</summary>
    private void UpdateLighting()
    {
        if (_sunLights == null || _sunLights.Length == 0) return;

        // 前 fadeTime 提升到全亮，后 fadeTime 逐渐变暗
        float openT = Mathf.Clamp01(_timer / Mathf.Max(0.01f, fadeTime));
        float closeBudget = Mathf.Max(0f, (dayLength - _timer)) / Mathf.Max(0.01f, fadeTime);
        float k = Mathf.Min(openT, Mathf.Clamp01(closeBudget));

        // 傍晚略偏暖
        float warmth = Mathf.InverseLerp(0.65f, 1f, DayProgress) * 0.35f;

        for (int i = 0; i < _sunLights.Length; i++)
        {
            if (_sunLights[i] == null) continue;
            _sunLights[i].intensity = _sunBaseIntensity[i] * Mathf.Lerp(0.25f, 1f, k);
        }

        Color tint = Color.Lerp(
            new Color(1f, 1f, 1f),
            new Color(1f, 0.88f, 0.72f), warmth);
        RenderSettings.ambientLight = _ambientBase * Mathf.Lerp(0.45f, 1f, k) * tint;
    }

    private void EndDay()
    {
        DayEnded = true;
        _showingResult = true;

        if (SMGameBootstrap.Instance != null)
        {
            float now = SMGameBootstrap.Instance.Money;
            _lastRevenue = Mathf.Max(0f, now - _dayStartMoney + _dayWages);
            _lastServed = SMGameBootstrap.Instance.ServedCount - _dayServed;
        }

        _lastWages = _dayWages;
        _lastTheft = SMGameBootstrap.Instance != null
            ? Mathf.Max(0f, SMGameBootstrap.Instance.TheftLoss - _dayTheft)
            : 0f;

        _lastNet = _lastRevenue - _lastWages - _lastTheft;

        // 实际扣工资
        if (SMGameBootstrap.Instance != null && _lastWages > 0f)
            SMGameBootstrap.Instance.Spend(_lastWages);

        // 存档
        if (SMSaveManager.Instance != null) SMSaveManager.Instance.Save();

        if (SMAudio.Instance != null) SMAudio.Instance.DayEnd();

        Debug.Log($"[SM] 打烊 收入{_lastRevenue:0} 工资{_lastWages:0} 损失{_lastTheft:0} 净利{_lastNet:0}");
    }

    public void NextDay()
    {
        if (SMGameBootstrap.Instance != null)
        {
            SMGameBootstrap.Instance.Day++;
            _dayServed = SMGameBootstrap.Instance.ServedCount;
            _dayTheft = SMGameBootstrap.Instance.TheftLoss;
        }
        BeginDay();
    }

    // ---------------- 结算面板 ----------------

    private void OnGUI()
    {
        // 顶部营业进度条
        if (!DayEnded)
        {
            float w = Screen.width * 0.34f;
            var bar = new Rect((Screen.width - w) * 0.5f, 14, w, 10);
            GUI.color = new Color(0f, 0f, 0f, 0.45f);
            GUI.DrawTexture(bar, Texture2D.whiteTexture);
            GUI.color = new Color(0.42f, 0.80f, 0.55f, 0.95f);
            GUI.DrawTexture(new Rect(bar.x, bar.y, bar.width * DayProgress, bar.height),
                Texture2D.whiteTexture);
            GUI.color = Color.white;

            var lstyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 12,
                normal = { textColor = new Color(0.85f, 0.9f, 0.95f) }
            };
            GUI.Label(new Rect(bar.x, bar.y + 12, bar.width, 20),
                $"第 {SMGameBootstrap.Instance?.Day ?? 1} 天   营业 {DayProgress * 100f:0}%", lstyle);
        }

        if (!_showingResult) return;

        // 结算面板
        float pw = 420f, ph = 300f;
        var panel = new Rect((Screen.width - pw) * 0.5f, (Screen.height - ph) * 0.5f, pw, ph);

        GUI.color = new Color(0f, 0f, 0f, 0.55f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        GUI.Box(panel, "打烊结算");

        GUILayout.BeginArea(new Rect(panel.x + 24, panel.y + 34, panel.width - 48, panel.height - 60));

        var big = new GUIStyle(GUI.skin.label) { fontSize = 18 };
        var mid = new GUIStyle(GUI.skin.label) { fontSize = 14 };

        GUILayout.Label($"营业额      ${_lastRevenue:0}", big);
        GUILayout.Label($"成交笔数    {_lastServed}", mid);
        GUILayout.Space(6);
        GUILayout.Label($"员工工资   -${_lastWages:0}", big);
        GUILayout.Label($"偷窃损失   -${_lastTheft:0}", big);
        GUILayout.Space(8);

        var netStyle = new GUIStyle(GUI.skin.label) { fontSize = 22 };
        netStyle.normal.textColor = _lastNet >= 0f
            ? new Color(0.45f, 0.95f, 0.62f)
            : new Color(0.95f, 0.45f, 0.42f);
        GUILayout.Label($"当日净利   ${_lastNet:0}", netStyle);

        GUILayout.Space(14);
        if (GUILayout.Button("进入下一天 (Enter)", GUILayout.Height(40)))
            NextDay();

        GUILayout.EndArea();
    }
}