using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttackState : IState
{
    private readonly EnemyBase enemy;

    public EnemyAttackState(EnemyBase enemy)
    {
        this.enemy = enemy;
    }

    public void OnEnter()
    {
        Debug.Log("Attack 시작");
    }

    public void OnUpdate()
    {
        
    }

    public void OnExit()
    {
        Debug.Log("Attack 종료");
    }
}
