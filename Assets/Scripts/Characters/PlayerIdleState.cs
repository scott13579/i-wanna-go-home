using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerIdleState : IState
{
    private readonly PlayerBase player;

    public PlayerIdleState(PlayerBase player)
    {
        this.player = player;
    }

    public void OnEnter()
    {
        Debug.Log("플레이어 Idle 상태");
    }

    public void OnUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
           // player.StateMachine.ChangeState(new PlayerAttackState(player));
        }

        if (Input.GetAxisRaw("Horizontal") != 0 || Input.GetAxisRaw("Vertical") != 0)
        {
            player.StateMachine.ChangeState(new PlayerMoveState(player));
        }
    }

    public void OnExit() { }
}
