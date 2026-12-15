using UnityEngine;

/// <summary>
/// 玩家控制：WASD / 摇杆移动，鼠标右键或右半屏拖动转视角。
///
/// 自适应：场景里已有 Player 对象就用它的位置，没有就新建。
/// 优先使用 CharacterController 做碰撞，缺失时自动补上。
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class SMPlayer : MonoBehaviour
{
    [Header("移动")]
    public float walkSpeed = 3.6f;
    public float runSpeed = 6.2f;
    public float acceleration = 18f;
    public float rotationLerp = 14f;

    [Header("视角")]
    public float lookSensitivity = 2.4f;
    public float minPitch = -20f;
    public float maxPitch = 62f;
    public float cameraDistance = 5.2f;
    public float cameraHeight = 1.55f;
    public float cameraLerp = 10f;

    private CharacterController _cc;
    private Transform _cam;
    private float _yaw;
    private float _pitch = 22f;
    private Vector3 _velocity;
    private float _verticalVel;

    private static SMPlayer _instance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoCreate()
    {
        if (_instance != null) return;

        // 场景里找现成的 Player
        GameObject go = null;
        foreach (var t in FindObjectsOfType<Transform>(true))
        {
            if (t.name == "Player") { go = t.gameObject; break; }
        }

        if (go == null)
        {
            var anchor = GameObject.Find("Player Starting Position");
            Vector3 pos = anchor != null ? anchor.transform.position : new Vector3(0f, 0f, 8f);
            go = new GameObject("Player");
            go.transform.position = pos + Vector3.up * 0.1f;
        }

        if (go.GetComponent<SMPlayer>() == null)
            go.AddComponent<SMPlayer>();
    }

    private void Awake()
    {
        if (_instance != null && _instance != this) { Destroy(this); return; }
        _instance = this;

        _cc = GetComponent<CharacterController>();
        if (_cc == null) _cc = gameObject.AddComponent<CharacterController>();
        _cc.height = 1.75f;
        _cc.radius = 0.32f;
        _cc.center = new Vector3(0f, 0.88f, 0f);
        _cc.slopeLimit = 50f;
        _cc.stepOffset = 0.35f;

        // 禁用原工程的空壳控制器，避免抢移动
        foreach (var mb in GetComponents<MonoBehaviour>())
        {
            if (mb == this) continue;
            var tn = mb.GetType().Name;
            if (tn == "PlayerController" || tn == "PlayerETCInput" || tn == "PlayerInteraction")
                mb.enabled = false;
        }

        _yaw = transform.eulerAngles.y;

        var cam = Camera.main;
        if (cam != null) _cam = cam.transform;
    }

    private void Update()
    {
        HandleLook();
        HandleMove();
        HandleCamera();
    }

    // ---------------- 视角 ----------------

    private void HandleLook()
    {
        // 鼠标（编辑器/PC）
        if (Input.GetMouseButton(1))
        {
            _yaw += Input.GetAxisRaw("Mouse X") * lookSensitivity;
            _pitch -= Input.GetAxisRaw("Mouse Y") * lookSensitivity;
        }

        // 触摸：右半屏拖动
        for (int i = 0; i < Input.touchCount; i++)
        {
            var t = Input.GetTouch(i);
            if (t.position.x > Screen.width * 0.45f &&
                (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary))
            {
                _yaw += t.deltaPosition.x * 0.12f;
                _pitch -= t.deltaPosition.y * 0.10f;
            }
        }

        _pitch = Mathf.Clamp(_pitch, minPitch, maxPitch);
    }

    // ---------------- 移动 ----------------

    private void HandleMove()
    {
        Vector2 input = Vector2.zero;

        // 键盘
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        if (Mathf.Abs(h) > 0.01f || Mathf.Abs(v) > 0.01f)
            input = new Vector2(h, v);

        // 触摸：左半屏虚拟摇杆
        for (int i = 0; i < Input.touchCount; i++)
        {
            var t = Input.GetTouch(i);
            if (t.position.x <= Screen.width * 0.45f)
            {
                if (t.phase == TouchPhase.Began)
                    _joyOrigin = t.position;
                else if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary)
                {
                    Vector2 d = (t.position - _joyOrigin) / (Screen.height * 0.09f);
                    input = Vector2.ClampMagnitude(d, 1f);
                }
            }
        }

        bool running = Input.GetKey(KeyCode.LeftShift) || input.magnitude > 0.92f;
        float target = (running ? runSpeed : walkSpeed) * Mathf.Clamp01(input.magnitude);

        // 相机相对方向
        float rad = _yaw * Mathf.Deg2Rad;
        Vector3 fwd = new Vector3(Mathf.Sin(rad), 0f, Mathf.Cos(rad));
        Vector3 right = new Vector3(fwd.z, 0f, -fwd.x);
        Vector3 wish = (right * input.x + fwd * input.y).normalized * target;

        _velocity = Vector3.Lerp(_velocity, wish, acceleration * Time.deltaTime);

        if (wish.sqrMagnitude > 0.02f)
        {
            Quaternion look = Quaternion.LookRotation(wish);
            transform.rotation = Quaternion.Slerp(transform.rotation, look,
                rotationLerp * Time.deltaTime);
        }

        // 重力
        if (_cc.isGrounded && _verticalVel < 0f) _verticalVel = -1f;
        _verticalVel += -19f * Time.deltaTime;

        Vector3 move = _velocity + Vector3.up * _verticalVel;
        _cc.Move(move * Time.deltaTime);
    }

    private Vector2 _joyOrigin;

    // ---------------- 相机 ----------------

    private void HandleCamera()
    {
        if (_cam == null)
        {
            var cam = Camera.main;
            if (cam == null) return;
            _cam = cam.transform;
        }

        float yawRad = _yaw * Mathf.Deg2Rad;
        float pitchRad = _pitch * Mathf.Deg2Rad;

        Vector3 pivot = transform.position + Vector3.up * cameraHeight;
        Vector3 offset = new Vector3(
            -Mathf.Sin(yawRad) * Mathf.Cos(pitchRad),
            Mathf.Sin(pitchRad),
            -Mathf.Cos(yawRad) * Mathf.Cos(pitchRad)) * cameraDistance;

        Vector3 desired = pivot + offset;

        // 别穿地
        if (desired.y < 0.7f) desired.y = 0.7f;

        _cam.position = Vector3.Lerp(_cam.position, desired, cameraLerp * Time.deltaTime);
        _cam.rotation = Quaternion.LookRotation(pivot - _cam.position, Vector3.up);
    }
}