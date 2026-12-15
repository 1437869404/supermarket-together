using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// 单个顾客的状态机。
///
/// 流程：
///   Entering  → 走进店
///   Browsing  → 逛货架，从 SMShelf 实际取货（受定价影响购买意愿）
///   ToCheckout→ 走到收银台，把商品放上传送带
///   Queueing  → 等收银员/玩家扫完码
///   Paying    → 付款，钱进账户
///   Leaving   → 走出店门后销毁
/// </summary>
public class SMCustomer : MonoBehaviour
{
    private enum State { Entering, Browsing, ToCheckout, Queueing, Paying, Leaving, Stealing, Caught }

    [Header("偷窃")]
    [Tooltip("成为小偷的概率")]
    public float thiefChance = 0.09f;

    private SMGameBootstrap _game;
    private NavMeshAgent _agent;
    private List<Vector3> _checkoutSpots;
    private SMCheckout _checkout;

    private State _state = State.Entering;
    private int _browseLeft;
    private readonly List<SMProducts.Product> _cart = new List<SMProducts.Product>();
    private float _timer;
    private Animator _animator;

    public bool IsThief { get; private set; }
    public bool IsCaught { get; private set; }
    public int CartCount => _cart.Count;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int MoveSpeedHash = Animator.StringToHash("MoveSpeed");

    public void Setup(SMGameBootstrap game, NavMeshAgent agent, List<Vector3> checkoutSpots)
    {
        _game = game;
        _agent = agent;
        _checkoutSpots = checkoutSpots;
        _animator = GetComponentInChildren<Animator>();

        _browseLeft = Random.Range(2, 5);
        _cart.Clear();

        IsThief = Random.value < thiefChance;
        IsCaught = false;
        if (IsThief)
        {
            // 小偷更快的挑完就走
            _browseLeft = Random.Range(1, 3);
            Debug.Log("[SM] 出现小偷");
        }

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
                TickToCheckout();
                break;
            case State.Queueing:
                TickQueue();
                break;
            case State.Paying:
                TickPaying();
                break;
            case State.Leaving:
                TickLeaving();
                break;
            case State.Stealing:
                TickStealing();
                break;
            case State.Caught:
                TickCaught();
                break;
        }
    }

    // ---------------- 逛店取货 ----------------

    private void TickBrowsing()
    {
        if (!Arrived()) return;

        SetAnimSpeed(0.15f);
        _timer -= Time.deltaTime;
        if (_timer > 0f) return;

        _browseLeft--;
        if (_browseLeft > 0)
        {
            PickBrowseTarget();
        }
        else if (IsThief)
        {
            // 小偷直接往门口溜，不结账
            StartStealing();
        }
        else
        {
            GoToCheckout();
        }
    }

    private void PickBrowseTarget()
    {
        _timer = Random.Range(1.0f, 2.4f);

        // 尝试从货架取货（1~3 件）
        if (SMStoreManager.Instance != null)
        {
            int want = Random.Range(1, 4);
            for (int i = 0; i < want; i++)
            {
                var p = SMStoreManager.Instance.TakeAnyProduct(out _);
                if (p == null) break;

                // 定价太贵，顾客可能放弃
                if (SMPriceManager.Instance != null &&
                    SMPriceManager.Instance.IsTooExpensive(p.Id) &&
                    Random.value < 0.55f)
                {
                    continue;
                }
                _cart.Add(p);
            }
        }

        // 走向某个货架附近
        var shelfPos = PickShelfPosition();
        if (NavMesh.SamplePosition(shelfPos, out var hit, 4f, NavMesh.AllAreas))
        {
            _agent.SetDestination(hit.position);
            SetAnimSpeed(1f);
        }
        else if (_game != null && _game.TryGetRoamPoint(transform.position, 9f, out var p))
        {
            _agent.SetDestination(p);
            SetAnimSpeed(1f);
        }
    }

    private Vector3 PickShelfPosition()
    {
        if (SMStoreManager.Instance != null && SMStoreManager.Instance.Shelves.Count > 0)
        {
            var s = SMStoreManager.Instance.Shelves[
                Random.Range(0, SMStoreManager.Instance.Shelves.Count)];
            Vector3 basePos = s.transform.position;
            // 站在货架前方
            return basePos + s.transform.forward * 1.3f +
                   new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-0.4f, 0.4f));
        }
        return transform.position + new Vector3(
            Random.Range(-6f, 6f), 0f, Random.Range(-6f, 6f));
    }

    // ---------------- 去收银 ----------------

    private void GoToCheckout()
    {
        _state = State.ToCheckout;
        SetAnimSpeed(1f);

        // 挑一个空闲的收银台
        _checkout = null;
        SMCheckout best = null;
        float bestDist = float.MaxValue;

        foreach (var c in SMCheckout.All)
        {
            if (c.IsBusy) continue;
            float d = (c.transform.position - transform.position).sqrMagnitude;
            if (d < bestDist) { bestDist = d; best = c; }
        }

        // 全忙就选最近的排队
        if (best == null && SMCheckout.All.Count > 0)
        {
            foreach (var c in SMCheckout.All)
            {
                float d = (c.transform.position - transform.position).sqrMagnitude;
                if (d < bestDist) { bestDist = d; best = c; }
            }
        }

        _checkout = best;

        Vector3 target;
        if (_checkout != null)
            target = _checkout.transform.position + _checkout.transform.forward * 1.6f;
        else if (_checkoutSpots != null && _checkoutSpots.Count > 0)
            target = _checkoutSpots[Random.Range(0, _checkoutSpots.Count)];
        else
        {
            _state = State.Leaving;
            return;
        }

        if (NavMesh.SamplePosition(target, out var hit, 5f, NavMesh.AllAreas))
            target = hit.position;
        _agent.SetDestination(target);
    }

    private void TickToCheckout()
    {
        if (!Arrived()) return;

        // 到收银台 → 上带
        if (_checkout != null)
        {
            if (_checkout.BeginCheckout(this, _cart))
            {
                _state = State.Queueing;
                _timer = 60f;   // 最长等待，防卡死
                SetAnimSpeed(0.1f);
                return;
            }
            // 被别人占了，重新找
            GoToCheckout();
            return;
        }

        // 没有收银台：直接结算
        CompletePayment();
    }

    // ---------------- 排队扫码 ----------------

    private void TickQueue()
    {
        SetAnimSpeed(0.08f);
        _timer -= Time.deltaTime;

        if (_checkout == null) { CompletePayment(); return; }

        // 玩家可按 E 手动扫码
        if (_checkout.ActiveCustomer == this)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (!_checkout.AllScanned) _checkout.ScanOne();
                else { _state = State.Paying; _timer = 0.35f; return; }
            }

            // 全部扫完自动进入付款
            if (_checkout.AllScanned)
            {
                _state = State.Paying;
                _timer = 0.35f;
            }
        }

        if (_timer <= 0f)
        {
            // 超时兜底
            CompletePayment();
        }
    }

    private void TickPaying()
    {
        _timer -= Time.deltaTime;
        if (_timer > 0f) return;
        CompletePayment();
    }

    // ---------------- 偷窃 ----------------

    private void StartStealing()
    {
        _state = State.Stealing;
        SetAnimSpeed(1.4f);   // 走得快一点

        Vector3 exit = SMGameBootstrap.Instance != null
            ? SMGameBootstrap.Instance.GetExitPoint()
            : transform.position + Vector3.forward * 14f;

        if (NavMesh.SamplePosition(exit, out var hit, 16f, NavMesh.AllAreas))
            exit = hit.position;
        _agent.SetDestination(exit);
        _agent.speed = 2.8f;
        _timer = 16f;
    }

    private void TickStealing()
    {
        _timer -= Time.deltaTime;

        if (_timer <= 0f || Arrived())
        {
            // 成功跑掉：商品损失
            if (_game != null) _game.OnTheftSucceeded(this, _cart.Count);
            if (SMAudio.Instance != null) SMAudio.Instance.Deny();
            if (SMVisualFx.Instance != null)
                SMVisualFx.Instance.ShowLoss(transform.position + Vector3.up * 1.8f,
                    _cart.Count * 6.5f);
            if (_game != null) _game.OnCustomerGone(this);
            Destroy(gameObject);
        }
    }

    /// <summary>保安抓到小偷</summary>
    public void CatchByGuard()
    {
        if (_state == State.Caught || !IsThief) return;

        _state = State.Caught;
        IsCaught = true;
        _timer = 2.2f;
        _agent.ResetPath();
        _agent.speed = 0f;
        SetAnimSpeed(0f);

        if (_game != null) _game.OnTheftStopped(this, _cart.Count);
        _cart.Clear();

        if (SMAudio.Instance != null) SMAudio.Instance.Catch();
        if (SMVisualFx.Instance != null)
            SMVisualFx.Instance.ShowText(transform.position + Vector3.up * 2f,
                "被抓住了！", new Color(1f, 0.65f, 0.35f), 1.8f, 0.9f);

        Debug.Log("[SM] 小偷被保安抓住");
    }

    private void TickCaught()
    {
        _timer -= Time.deltaTime;
        if (_timer > 0f) return;

        // 灰溜溜离店
        _state = State.Leaving;
        _agent.speed = 2.4f;
        SetAnimSpeed(1f);
        Vector3 exit = SMGameBootstrap.Instance != null
            ? SMGameBootstrap.Instance.GetExitPoint()
            : transform.position + Vector3.forward * 14f;
        if (NavMesh.SamplePosition(exit, out var hit, 16f, NavMesh.AllAreas))
            exit = hit.position;
        _agent.SetDestination(exit);
        _timer = 14f;
    }

    /// <summary>保安用来判断小偷是否在视野内</summary>
    public bool InViewOf(Vector3 guardPos, Vector3 guardForward, float maxDist, float fovDeg)
    {
        Vector3 to = transform.position - guardPos;
        to.y = 0f;
        float dist = to.magnitude;
        if (dist > maxDist) return false;
        if (dist < 0.01f) return true;

        float ang = Vector3.Angle(guardForward, to);
        return ang <= fovDeg * 0.5f;
    }

    private void CompletePayment()
    {
        float total = 0f;
        if (_checkout != null && _checkout.ActiveCustomer == this)
            total = _checkout.FinishCheckout(this);

        if (_game != null)
            _game.OnCustomerPaid(this, _cart.Count, total);

        // 付款反馈
        if (total > 0f)
        {
            if (SMAudio.Instance != null) SMAudio.Instance.Pay();
            if (SMVisualFx.Instance != null)
                SMVisualFx.Instance.ShowPayment(
                    transform.position + Vector3.up * 1.9f, total);
        }

        // 去门口
        _state = State.Leaving;
        SetAnimSpeed(1f);
        Vector3 exit = transform.position + Vector3.forward * 14f;
        if (SMGameBootstrap.Instance != null)
            exit = SMGameBootstrap.Instance.GetExitPoint();
        if (NavMesh.SamplePosition(exit, out var hit, 16f, NavMesh.AllAreas))
            exit = hit.position;
        _agent.SetDestination(exit);
        _timer = 14f;
    }

    private void TickLeaving()
    {
        _timer -= Time.deltaTime;
        if (_timer <= 0f) { Despawn(); return; }
        if (Arrived() && _timer < 12f) Despawn();
    }

    private void Despawn()
    {
        if (_checkout != null && _checkout.ActiveCustomer == this)
            _checkout.FinishCheckout(this);
        if (_game != null) _game.OnCustomerGone(this);
        Destroy(gameObject);
    }

    // ---------------- 工具 ----------------

    private bool Arrived()
    {
        if (_agent == null) return true;
        if (_agent.pathPending) return false;
        return _agent.remainingDistance <= _agent.stoppingDistance + 0.2f;
    }

    private void SetAnimSpeed(float speed)
    {
        if (_animator == null || _animator.runtimeAnimatorController == null) return;
        foreach (var p in _animator.parameters)
        {
            if (p.nameHash == SpeedHash || p.nameHash == MoveSpeedHash)
            {
                _animator.SetFloat(p.nameHash, speed);
                return;
            }
        }
    }
}