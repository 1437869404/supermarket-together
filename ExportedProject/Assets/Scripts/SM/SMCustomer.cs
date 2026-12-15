using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// 单个顾客的状态机。
///
/// 流程：
///   Entering  → 走进店
///   Browsing  → 在货架上随机逛、停留挑货（累计购买件数）
///   ToCheckout→ 走向收银台排队位
///   Queueing  → 排队等待前面结算完
///   Paying    → 结算（付钱、动画）
///   Leaving   → 走出店门后销毁
/// </summary>
public class SMCustomer : MonoBehaviour
{
    private enum State { Entering, Browsing, ToCheckout, Queueing, Paying, Leaving }

    private SMGameBootstrap _game;
    private NavMeshAgent _agent;
    private System.Collections.Generic.List<Vector3> _checkoutSpots;

    private State _state = State.Entering;
    private int _browseLeft;
    private int _items;
    private float _timer;
    private Animator _animator;
    private Vector3 _queueAnchor;
    private int _queueIndex;
    private bool _reachedCheckout;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int MoveSpeedHash = Animator.StringToHash("MoveSpeed");
    private static readonly int WalkHash = Animator.StringToHash("Walk");

    public void Setup(SMGameBootstrap game, NavMeshAgent agent,
        System.Collections.Generic.List<Vector3> checkoutSpots)
    {
        _game = game;
        _agent = agent;
        _checkoutSpots = checkoutSpots;
        _animator = GetComponentInChildren<Animator>();

        _browseLeft = Random.Range(2, 4);
        _items = 0;

        // 先把动画切到走路
        SetAnimSpeed(1f);
        PickBrowseTarget();
    }

    private void Update()
    {
        if (_agent == null) { Destroy(gameObject); return; }

        switch (_state)
        {
            case State.Entering:
            case State.Browsing:
                TickBrowsing();
                break;
            case State.ToCheckout:
            case State.Queueing:
                TickQueue();
                break;
            case State.Paying:
                TickPaying();
                break;
            case State.Leaving:
                TickLeaving();
                break;
        }
    }

    // ---------------- 逛店 ----------------

    private void TickBrowsing()
    {
        if (!Arrived()) return;

        SetAnimSpeed(0.15f);
        _timer -= Time.deltaTime;
        if (_timer > 0f) return;

        _browseLeft--;
        if (_browseLeft > 0)
        {
            // 在当前位置附近再挑一个货架点
            PickBrowseTarget();
        }
        else
        {
            // 逛够了去收银
            GoToCheckout();
        }
    }

    private void PickBrowseTarget()
    {
        // 一次"停留挑货"耗时
        _timer = Random.Range(1.2f, 2.8f);
        _items += Random.Range(1, 4);

        if (_game != null && _game.TryGetRoamPoint(transform.position, 9f, out var p))
        {
            _agent.SetDestination(p);
            SetAnimSpeed(1f);
        }
        else
        {
            // 采样失败就原地再等一轮，避免卡死
            _browseLeft++;
        }
    }

    // ---------------- 排队结账 ----------------

    private void GoToCheckout()
    {
        _state = State.ToCheckout;
        SetAnimSpeed(1f);

        if (_checkoutSpots == null || _checkoutSpots.Count == 0)
        {
            _state = State.Leaving;
            return;
        }

        _queueAnchor = _checkoutSpots[Random.Range(0, _checkoutSpots.Count)];
        _queueIndex = 0;
        _reachedCheckout = false;
        _agent.SetDestination(_queueAnchor);
    }

    private void TickQueue()
    {
        if (!Arrived()) return;

        if (!_reachedCheckout)
        {
            _reachedCheckout = true;
            SetAnimSpeed(0.1f);
            _timer = Random.Range(1.0f, 1.8f);
        }

        _timer -= Time.deltaTime;
        if (_timer > 0f) return;

        // 结算
        _state = State.Paying;
        _timer = 0.6f;
    }

    private void TickPaying()
    {
        _timer -= Time.deltaTime;
        if (_timer > 0f) return;

        if (_game != null) _game.OnCustomerPaid(this, Mathf.Max(1, _items));

        // 离开
        _state = State.Leaving;
        SetAnimSpeed(1f);

        // 朝门外走：用生成点反方向
        Vector3 exit = transform.position + (transform.position - _queueAnchor).normalized * 12f;
        if (NavMesh.SamplePosition(exit, out var hit, 14f, NavMesh.AllAreas))
            _agent.SetDestination(hit.position);
        else
            _agent.SetDestination(exit);

        _timer = 12f;
    }

    private void TickLeaving()
    {
        _timer -= Time.deltaTime;
        if (_timer <= 0f)
        {
            Despawn();
            return;
        }
        if (Arrived() && _timer < 10f)
        {
            Despawn();
        }
    }

    private void Despawn()
    {
        if (_game != null) _game.OnCustomerGone(this);
        Destroy(gameObject);
    }

    // ---------------- 工具 ----------------

    private bool Arrived()
    {
        if (_agent == null) return true;
        if (_agent.pathPending) return false;
        if (_agent.remainingDistance > _agent.stoppingDistance + 0.15f) return false;
        return true;
    }

    /// <summary>驱动动画：优先 Speed，其次 MoveSpeed，都没有则用 root motion 自身播放</summary>
    private void SetAnimSpeed(float speed)
    {
        if (_animator == null) return;
        if (_animator.runtimeAnimatorController == null) return;

        foreach (var p in _animator.parameters)
        {
            if (p.nameHash == SpeedHash || p.nameHash == MoveSpeedHash)
            {
                _animator.SetFloat(p.nameHash, speed);
                return;
            }
        }
        // 有 Walk 触发器就切
        foreach (var p in _animator.parameters)
        {
            if (p.nameHash == WalkHash && p.type == AnimatorControllerParameterType.Bool)
            {
                _animator.SetBool(WalkHash, speed > 0.3f);
                return;
            }
        }
    }
}