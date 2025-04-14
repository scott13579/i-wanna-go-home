using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossPhaseChangeState : IState
{
    private readonly BossEnemy boss;
    private float transitionTime = 2f;
    private float timer;

    public BossPhaseChangeState(BossEnemy boss)
    {
        this.boss = boss;
    }

    public void OnEnter()
    {
        Debug.Log("보스 페이즈 전환 시작!");
        timer = 0f;
        // TODO: 이펙트나 카메라 연출, 무적 처리 등
        boss.MakeInvincible(true);
    }

    public void OnUpdate()
    {
        timer += Time.deltaTime;
        if (timer >= transitionTime)
        {
            boss.ChangePhase();  // 실제 페이즈 변화 처리
            boss.StateMachine.ChangeState(new BossIdleState(boss));
        }
    }

    public void OnExit()
    {
        Debug.Log("보스 페이즈 전환 종료");
        boss.MakeInvincible(false);
        // TODO: 연출 종료, 무적 해제 등
    }
}
