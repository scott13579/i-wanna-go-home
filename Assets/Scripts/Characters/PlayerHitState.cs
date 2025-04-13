using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHitState : IState
{
    private readonly PlayerBase player;
    private float hitStunTime = 0.5f;
    private float timer;

    public PlayerHitState(PlayerBase player)
    {
        this.player = player;
    }

    public void OnEnter()
    {
        Debug.Log("플레이어 피격 상태 진입");
        timer = 0f;
        // TODO: 피격 애니메이션 재생, 무적 상태 진입 등
    }

    public void OnUpdate()
    {
        timer += Time.deltaTime;
        if (timer >= hitStunTime)
        {
            player.StateMachine.ChangeState(new PlayerIdleState(player));
        }
    }

    public void OnExit()
    {
        Debug.Log("플레이어 피격 상태 종료");
        // TODO: 무적 해제 등
    }
}
