using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossIdleState : IState
{
    private readonly BossEnemy boss;

    public BossIdleState(BossEnemy boss)
    {
        this.boss = boss;
    }

    public void OnEnter()
    {
        Debug.Log("보스: 대기 상태 진입");
    }

    public void OnUpdate()
    {
        if (boss.CanSeePlayer())
        {
            if (boss.IsInAttackRange())
            {
                boss.StateMachine.ChangeState(new BossSkillCastState(boss));
            }
            else
            {
                boss.MoveToPlayer(); // 기존 메서드 재사용
            }
        }
    }

    public void OnExit()
    {
        Debug.Log("보스: 대기 상태 종료");
    }
}
