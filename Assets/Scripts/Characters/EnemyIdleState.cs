using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyIdleState : IState
{
    private readonly EnemyBase enemy;

    public EnemyIdleState(EnemyBase enemy)
    {
        this.enemy = enemy;
    }

    public void OnEnter()
    {
        Debug.Log("Idle 시작");
        // 애니메이션 등
    }

    public void OnUpdate()
    {
        if (enemy.CanSeePlayer())
        {
            enemy.StateMachine.ChangeState(new EnemyChaseState(enemy));
        }
    }

    public void OnExit()
    {
        Debug.Log("Idle 종료");
    }
}
