using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// 员工：收银员 / 补货员 / 保安。
///
/// 收银员：站到收银台后自动扫码结算。
/// 补货员：巡航货架，发现缺货就补满。
/// 保安：在店里巡逻，降低偷窃损失（简化实现）。
/// </summary>
public class SMEmployee : MonoBehaviour
{
    public enum Role { Cashier, Restocker, Guard }

    public Role role = Role.Restocker;
    public float moveSpeed = 2.2f;

    private NavMeshAgent _agent;
    private SMCheckout _boundCheckout;
    private float _thinkTimer;
    private Vector3 _home;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private Animator _animator;

    public void Init(Role r, Vector3 home)
    {
        role = r;
        _home = home;
        transform.position = home;

        _agent = GetComponent<NavMeshAgent>();
        if (_agent == null) _agent = gameObject.AddComponent<NavMeshAgent>();
        _agent.speed = moveSpeed;
        _agent.angularSpeed = 420f;
        _agent.acceleration = 12f;
        _agent.stoppingDistance = 0.8f;
        _agent.radius = 0.3f;
        _agent.height = 1.7f;

        _animator = GetComponentInChildren<Animator>();

        if (role == Role.Cashier) BindNearestCheckout();

        _thinkTimer = Random.Range(0.2f, 1.2f);
    }

    private void BindNearestCheckout()
    {
        float best = float.MaxValue;
        foreach (var c in SMCheckout.All)
        {
            float d = (c.transform.position - transform.position).sqrMagnitude;
            if (d < best) { best = d; _boundCheckout = c; }
        }
        if (_boundCheckout != null)
            _agent.SetDestination(_boundCheckout.transform.position +
                                  _boundCheckout.transform.forward * 0.9f);
    }

    private void Update()
    {
        if (_agent == null) return;

        _thinkTimer -= Time.deltaTime;
        if (_thinkTimer > 0f) return;
        _thinkTimer = 0.6f;

        switch (role)
        {
            case Role.Cashier: TickCashier(); break;
            case Role.Restocker: TickRestocker(); break;
            case Role.Guard: TickGuard(); break;
        }
    }

    // ---------------- 收银员 ----------------

    private void TickCashier()
    {
        if (_boundCheckout == null) { BindNearestCheckout(); return; }

        // 有顾客就自动扫码
        if (_boundCheckout.ActiveCustomer != null && !_boundCheckout.AllScanned)
        {
            _boundCheckout.StartAutoScan();
        }

        // 不在收银台就回去
        if (!Arrived())
        {
            SetAnimSpeed(1f);
            return;
        }
        SetAnimSpeed(0.1f);

        // 慢慢转身面向顾客
        if (_boundCheckout.ActiveCustomer != null)
        {
            Vector3 dir = _boundCheckout.ActiveCustomer.transform.position - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation,
                    Quaternion.LookRotation(dir), 5f * Time.deltaTime);
        }
    }

    // ---------------- 补货员 ----------------

    private void TickRestocker()
    {
        if (SMStoreManager.Instance == null) return;

        if (!Arrived())
        {
            SetAnimSpeed(1f);
            return;
        }

        // 到了目标货架 → 补货
        var target = SMStoreManager.Instance.FindNeediestShelf();
        if (target == null)
        {
            // 没缺货，闲逛回原位
            SetAnimSpeed(1f);
            if ((transform.position - _home).sqrMagnitude > 4f)
                _agent.SetDestination(_home);
            else
                SetAnimSpeed(0.1f);
            return;
        }

        float d = (target.transform.position - transform.position).sqrMagnitude;
        if (d < 2.5f * 2.5f)
        {
            // 补货：优先从待上架区取货，没有存货就空手而归（需要玩家去订货）
            int slot = target.FindMostEmptySlot();
            if (slot >= 0)
            {
                bool pulled = SMOrderSystem.Instance != null &&
                              SMOrderSystem.Instance.TryPullForShelf(target, slot);
                if (pulled)
                {
                    if (SMAudio.Instance != null) SMAudio.Instance.Stock();
                    SetAnimSpeed(0.2f);
                    _thinkTimer = 0.8f;
                    return;
                }

                // 没货可上，继续找下一个货架
                SetAnimSpeed(1f);
                return;
            }
            SetAnimSpeed(0.2f);
            _thinkTimer = 0.8f;
        }
        else
        {
            _agent.SetDestination(target.transform.position +
                                  target.transform.forward * 1.2f);
            SetAnimSpeed(1f);
        }
    }

    // ---------------- 保安 ----------------

    private void TickGuard()
    {
        // 先找视野内的小偷
        var thief = FindVisibleThief();
        if (thief != null && !thief.IsCaught)
        {
            float d = (thief.transform.position - transform.position).sqrMagnitude;
            if (d < 1.4f * 1.4f)
            {
                thief.CatchByGuard();
                SetAnimSpeed(0.1f);
                _thinkTimer = 1.2f;
                return;
            }

            // 追
            _agent.SetDestination(thief.transform.position);
            _agent.speed = moveSpeed * 1.6f;
            SetAnimSpeed(1.6f);
            return;
        }

        _agent.speed = moveSpeed;

        if (!Arrived())
        {
            SetAnimSpeed(1f);
            return;
        }

        // 没目标就巡逻
        if (SMGameBootstrap.Instance != null &&
            SMGameBootstrap.Instance.TryGetRoamPoint(transform.position, 14f, out var p))
        {
            _agent.SetDestination(p);
            SetAnimSpeed(1f);
        }
    }

    /// <summary>找出视野范围内正在偷东西的顾客</summary>
    private SMCustomer FindVisibleThief()
    {
        SMCustomer best = null;
        float bestDist = float.MaxValue;

        var all = FindObjectsOfType<SMCustomer>();
        foreach (var c in all)
        {
            if (c == null || !c.IsThief || c.IsCaught) continue;
            if (!c.InViewOf(transform.position, transform.forward, 9f, 240f)) continue;

            float d = (c.transform.position - transform.position).sqrMagnitude;
            if (d < bestDist) { bestDist = d; best = c; }
        }
        return best;
    }

    // ---------------- 工具 ----------------

    private bool Arrived()
    {
        if (_agent == null) return true;
        if (_agent.pathPending) return false;
        return _agent.remainingDistance <= _agent.stoppingDistance + 0.2f;
    }

    private void SetAnimSpeed(float s)
    {
        if (_animator == null || _animator.runtimeAnimatorController == null) return;
        foreach (var p in _animator.parameters)
        {
            if (p.nameHash == SpeedHash)
            {
                _animator.SetFloat(SpeedHash, s);
                return;
            }
        }
    }
}