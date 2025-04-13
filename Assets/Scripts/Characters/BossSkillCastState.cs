using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossSkillCastState : IState
{
    private readonly BossEnemy boss;
    private float castTime = 2f;
    private float timer;

    public BossSkillCastState(BossEnemy boss)
    {
        this.boss = boss;
    }

    public void OnEnter()
    {
        Debug.Log("보스 스킬 시전 시작!");
        timer = 0f;
        // TODO: 캐스팅 애니메이션 or 이펙트 시작
    }

    public void OnUpdate()
    {
        timer += Time.deltaTime;
        if (timer >= castTime)
        {
            CastSkill();
            boss.StateMachine.ChangeState(new BossIdleState(boss));
        }
    }

    public void OnExit()
    {
        Debug.Log("보스 스킬 시전 종료");
        // TODO: 캐스팅 애니메이션 정리
    }

    private void CastSkill()
    {
        boss.AttackPlayer(); // 원래 있던 강력한 공격 호출
    }
}
