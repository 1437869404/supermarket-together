using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using UnityEngine;

/// <summary>
/// 轻量联机层（零外部依赖，只用 .NET 的 UdpClient）。
///
/// 设计为「主机权威」：
///   · 主机：监听端口，接收各客户端的输入状态，向所有客户端广播快照
///   · 客户端：把自己的位置/朝向发给主机，接收快照渲染其他玩家
///
/// 消息格式（小端）：
///   [1B type][1B id][payload...]
///     type=1 HELLO      payload: 无
///     type=2 STATE      payload: 6*float (x,y,z,yaw,动画相位0,保留)
///     type=3 SNAPSHOT   payload: [1B count] 然后 count 个 (1B id + 6*float)
///
/// 选 UDP 而不是 Mirror/Photon：不需要 UPM 拉包，CI 一次就能编译过。
/// </summary>
public class SMNetwork : MonoBehaviour
{
    public static SMNetwork Instance { get; private set; }

    public enum Mode { Offline, Host, Client }

    [Header("配置")]
    public int port = 7777;
    public string connectAddress = "127.0.0.1";
    [Tooltip("每秒同步次数")]
    public int tickRate = 20;

    public Mode CurrentMode { get; private set; } = Mode.Offline;
    public bool IsConnected => CurrentMode != Mode.Offline;
    public int PeerCount => _peers.Count;

    // ---- 网络对象 ----
    private UdpClient _socket;
    private Thread _recvThread;
    private volatile bool _running;
    private IPEndPoint _hostEndPoint;

    // 远端玩家：id -> 状态
    private class PeerState
    {
        public int Id;
        public IPEndPoint EndPoint;
        public Vector3 Pos;
        public float Yaw;
        public float LastSeen;
        public GameObject Avatar;
    }

    private readonly Dictionary<int, PeerState> _peers = new Dictionary<int, PeerState>();
    private readonly Queue<byte[]> _inbox = new Queue<byte[]>();
    private readonly object _inboxLock = new object();

    private int _myId = 1;
    private float _sendTimer;
    private float _lastHostSeen;

    private const byte T_HELLO = 1;
    private const byte T_STATE = 2;
    private const byte T_SNAPSHOT = 3;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoCreate()
    {
        if (Instance != null || FindObjectOfType<SMNetwork>() != null) return;
        var go = new GameObject("SM Network");
        go.AddComponent<SMNetwork>();
    }

    private void OnDestroy() { Shutdown(); }
    private void OnApplicationQuit() { Shutdown(); }

    // ================= 启动 / 停止 =================

    public bool StartHost(int portOverride = 0)
    {
        Shutdown();
        int p = portOverride > 0 ? portOverride : port;

        try
        {
            _socket = new UdpClient(new IPEndPoint(IPAddress.Any, p));
            _socket.Client.ReceiveTimeout = 200;
            CurrentMode = Mode.Host;
            _myId = 1;
            StartReceiver();
            Debug.Log($"[Net] 主机启动，端口 {p}");
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"[Net] 主机启动失败: {e.Message}");
            Cleanup();
            return false;
        }
    }

    public bool StartClient(string address = null, int portOverride = 0)
    {
        Shutdown();
        string addr = string.IsNullOrEmpty(address) ? connectAddress : address;
        int p = portOverride > 0 ? portOverride : port;

        try
        {
            _hostEndPoint = new IPEndPoint(IPAddress.Parse(addr), p);
            _socket = new UdpClient(0);
            _socket.Client.ReceiveTimeout = 200;
            CurrentMode = Mode.Client;
            _myId = 2;
            StartReceiver();

            // 打招呼
            SendRaw(BuildHello());
            _lastHostSeen = Time.time;
            Debug.Log($"[Net] 客户端连接 {addr}:{p}");
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"[Net] 客户端启动失败: {e.Message}");
            Cleanup();
            return false;
        }
    }

    public void Shutdown()
    {
        _running = false;

        try { _socket?.Close(); } catch { }
        _socket = null;

        if (_recvThread != null && _recvThread.IsAlive)
        {
            try { _recvThread.Join(300); } catch { }
        }
        _recvThread = null;

        foreach (var kv in _peers)
            if (kv.Value.Avatar != null) Destroy(kv.Value.Avatar);
        _peers.Clear();

        lock (_inboxLock) _inbox.Clear();

        CurrentMode = Mode.Offline;
    }

    private void Cleanup()
    {
        CurrentMode = Mode.Offline;
        try { _socket?.Close(); } catch { }
        _socket = null;
    }

    // ================= 接收线程 =================

    private void StartReceiver()
    {
        _running = true;
        _recvThread = new Thread(ReceiveLoop) { IsBackground = true };
        _recvThread.Start();
    }

    private void ReceiveLoop()
    {
        var anyEp = new IPEndPoint(IPAddress.Any, 0);

        while (_running && _socket != null)
        {
            try
            {
                byte[] data = _socket.Receive(ref anyEp);
                if (data == null || data.Length < 2) continue;

                lock (_inboxLock)
                {
                    // 防止队列无限增长
                    if (_inbox.Count < 512) _inbox.Enqueue(data);
                }
            }
            catch (SocketException)
            {
                // 超时或关闭，继续
            }
            catch (ObjectDisposedException)
            {
                break;
            }
            catch (Exception)
            {
                if (!_running) break;
            }
        }
    }

    // ================= 主线程 =================

    private void Update()
    {
        if (!IsConnected) return;

        // 处理收到的包
        while (true)
        {
            byte[] pkt = null;
            lock (_inboxLock)
            {
                if (_inbox.Count > 0) pkt = _inbox.Dequeue();
            }
            if (pkt == null) break;
            HandlePacket(pkt);
        }

        // 定时发送
        _sendTimer -= Time.deltaTime;
        if (_sendTimer <= 0f)
        {
            _sendTimer = 1f / Mathf.Max(1, tickRate);
            SendTick();
        }

        // 客户端超时
        if (CurrentMode == Mode.Client && Time.time - _lastHostSeen > 5f)
        {
            Debug.LogWarning("[Net] 与主机断开");
            Shutdown();
        }

        UpdateAvatars();
    }

    private void SendTick()
    {
        if (CurrentMode == Mode.Host)
        {
            SendSnapshotToAll();
        }
        else if (CurrentMode == Mode.Client)
        {
            SendRaw(BuildState(_myId, transform.position, transform.eulerAngles.y));
        }
    }

    // ================= 封包 =================

    private byte[] BuildHello() => new byte[] { T_HELLO, (byte)_myId };

    private byte[] BuildState(int id, Vector3 pos, float yaw)
    {
        var b = new byte[2 + 6 * 4];
        b[0] = T_STATE;
        b[1] = (byte)id;
        int o = 2;
        WriteF(b, ref o, pos.x);
        WriteF(b, ref o, pos.y);
        WriteF(b, ref o, pos.z);
        WriteF(b, ref o, yaw);
        WriteF(b, ref o, 0f);
        WriteF(b, ref o, 0f);
        return b;
    }

    private byte[] BuildSnapshot()
    {
        var ms = new List<byte> { T_SNAPSHOT, 0 };
        int count = 0;

        // 主机自己
        AppendState(ms, _myId, transform.position, transform.eulerAngles.y);
        count++;

        foreach (var kv in _peers)
        {
            var ps = kv.Value;
            if (Time.time - ps.LastSeen > 3f) continue;
            AppendState(ms, ps.Id, ps.Pos, ps.Yaw);
            count++;
            if (count >= 250) break;
        }

        ms[1] = (byte)Mathf.Min(count, 255);
        return ms.ToArray();
    }

    private void AppendState(List<byte> ms, int id, Vector3 pos, float yaw)
    {
        ms.Add((byte)id);
        AppendF(ms, pos.x);
        AppendF(ms, pos.y);
        AppendF(ms, pos.z);
        AppendF(ms, yaw);
        AppendF(ms, 0f);
        AppendF(ms, 0f);
    }

    private static void WriteF(byte[] b, ref int o, float v)
    {
        var bytes = BitConverter.GetBytes(v);
        b[o++] = bytes[0]; b[o++] = bytes[1]; b[o++] = bytes[2]; b[o++] = bytes[3];
    }

    private static void AppendF(List<byte> ms, float v)
    {
        var bytes = BitConverter.GetBytes(v);
        ms.Add(bytes[0]); ms.Add(bytes[1]); ms.Add(bytes[2]); ms.Add(bytes[3]);
    }

    private static float ReadF(byte[] b, ref int o)
    {
        float v = BitConverter.ToSingle(b, o);
        o += 4;
        return v;
    }

    private void SendRaw(byte[] data)
    {
        if (_socket == null || !IsConnected) return;
        try
        {
            if (CurrentMode == Mode.Client && _hostEndPoint != null)
                _socket.Send(data, data.Length, _hostEndPoint);
            else if (CurrentMode == Mode.Host)
            {
                foreach (var kv in _peers)
                    _socket.Send(data, data.Length, kv.Value.EndPoint);
            }
        }
        catch (Exception) { /* 网络抖动忽略 */ }
    }

    private void SendSnapshotToAll()
    {
        if (_peers.Count == 0) return;
        byte[] snap = BuildSnapshot();
        try
        {
            foreach (var kv in _peers)
                _socket.Send(snap, snap.Length, kv.Value.EndPoint);
        }
        catch (Exception) { }
    }

    // ================= 收包处理 =================

    private void HandlePacket(byte[] b)
    {
        byte type = b[0];
        int id = b[1];

        switch (type)
        {
            case T_HELLO:
                if (CurrentMode == Mode.Host)
                {
                    // 记录新客户端（这里用来源端点在 Send 时补充，简化用 id 占位）
                    GetOrCreatePeer(id, null);
                }
                break;

            case T_STATE:
            {
                int o = 2;
                Vector3 pos = new Vector3(ReadF(b, ref o), ReadF(b, ref o), ReadF(b, ref o));
                float yaw = ReadF(b, ref o);
                ReadF(b, ref o); ReadF(b, ref o);   // 保留

                var ps = GetOrCreatePeer(id, null);
                ps.Pos = pos;
                ps.Yaw = yaw;
                ps.LastSeen = Time.time;

                if (CurrentMode == Mode.Client) _lastHostSeen = Time.time;
                break;
            }

            case T_SNAPSHOT:
            {
                if (CurrentMode != Mode.Client) break;
                _lastHostSeen = Time.time;

                int count = b[1];
                int o = 2;
                for (int i = 0; i < count; i++)
                {
                    int pid = b[o++];
                    Vector3 pos = new Vector3(ReadF(b, ref o), ReadF(b, ref o), ReadF(b, ref o));
                    float yaw = ReadF(b, ref o);
                    ReadF(b, ref o); ReadF(b, ref o);

                    if (pid == _myId) continue;

                    var ps = GetOrCreatePeer(pid, null);
                    ps.Pos = pos;
                    ps.Yaw = yaw;
                    ps.LastSeen = Time.time;
                }
                break;
            }
        }
    }

    private PeerState GetOrCreatePeer(int id, IPEndPoint ep)
    {
        if (_peers.TryGetValue(id, out var ps))
        {
            if (ep != null) ps.EndPoint = ep;
            return ps;
        }

        ps = new PeerState { Id = id, EndPoint = ep, LastSeen = Time.time };
        _peers[id] = ps;
        Debug.Log($"[Net] 发现玩家 {id}");
        return ps;
    }

    // ================= 远端玩家可视化 =================

    private void UpdateAvatars()
    {
        foreach (var kv in _peers)
        {
            var ps = kv.Value;

            // 超时清理
            if (Time.time - ps.LastSeen > 6f)
            {
                if (ps.Avatar != null) Destroy(ps.Avatar);
                continue;
            }

            if (ps.Avatar == null)
                ps.Avatar = CreateAvatar(ps.Id);

            if (ps.Avatar != null)
            {
                ps.Avatar.transform.position = Vector3.Lerp(
                    ps.Avatar.transform.position, ps.Pos, 12f * Time.deltaTime);
                ps.Avatar.transform.rotation = Quaternion.Slerp(
                    ps.Avatar.transform.rotation,
                    Quaternion.Euler(0f, ps.Yaw, 0f), 10f * Time.deltaTime);
            }
        }
    }

    private GameObject CreateAvatar(int id)
    {
        var prefabs = Resources.LoadAll<GameObject>("Customers");
        GameObject go;
        if (prefabs != null && prefabs.Length > 0)
        {
            go = Instantiate(prefabs[id % prefabs.Length]);
            go.name = $"RemotePlayer_{id}";
            foreach (var mb in go.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (mb == null) continue;
                var asm = mb.GetType().Assembly.GetName().Name;
                if (asm.StartsWith("Assembly-CSharp")) Destroy(mb);
            }
        }
        else
        {
            go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = $"RemotePlayer_{id}";
        }

        // 加个醒目标记
        var rend = go.GetComponentInChildren<Renderer>();
        if (rend != null && rend.material != null)
        {
            var m = new Material(rend.material);
            m.color = new Color(0.95f, 0.85f, 0.25f);
            rend.material = m;
        }
        return go;
    }

    // ================= 简易 UI =================

    private void OnGUI()
    {
        var box = new Rect(Screen.width - 300, 60, 286, 210);
        GUI.Box(box, "联机");
        GUILayout.BeginArea(new Rect(box.x + 10, box.y + 24, box.width - 20, box.height - 34));

        GUILayout.Label($"状态: {CurrentMode}   玩家数: {PeerCount + (IsConnected ? 1 : 0)}");

        if (CurrentMode == Mode.Offline)
        {
            if (GUILayout.Button("作为主机开房")) StartHost();
            GUILayout.Space(4);
            connectAddress = GUILayout.TextField(connectAddress ?? "");
            if (GUILayout.Button("连接主机")) StartClient(connectAddress);
        }
        else
        {
            if (GUILayout.Button("断开")) Shutdown();
        }

        GUILayout.Space(6);
        var small = new GUIStyle(GUI.skin.label) { fontSize = 11 };
        GUILayout.Label("需同一局域网，或主机做端口映射", small);

        GUILayout.EndArea();
    }
}