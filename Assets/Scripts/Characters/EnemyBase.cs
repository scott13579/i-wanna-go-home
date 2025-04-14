using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EnemyBase : MonoBehaviour
{
    public StateMachine StateMachine { get; private set; }

    protected virtual void Awake()
    {
        StateMachine = new StateMachine();
    }

    protected virtual void Start()
    {
        StateMachine.ChangeState(new EnemyIdleState(this));
    }

    protected virtual void Update()
    {
        StateMachine.Update();
    }

    // 공통 행동 정의
    public virtual bool CanSeePlayer() => false;
    public virtual void MoveToPlayer() { }
    public virtual bool IsInAttackRange() => false;

    public virtual void AttackPlayer() { }
    public virtual void Die() { }
}