using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyChaseState : IState
{
    private readonly EnemyBase enemy;

    public EnemyChaseState(EnemyBase enemy)
    {
        this.enemy = enemy;
    }

    public void OnEnter()
    {
        Debug.Log("Chase 시작");
    }

    public void OnUpdate()
    {
        enemy.MoveToPlayer();

        if (enemy.IsInAttackRange())
        {
            enemy.StateMachine.ChangeState(new EnemyAttackState(enemy));
        }
    }

    public void OnExit()
    {
        Debug.Log("Chase 종료");
    }
}
