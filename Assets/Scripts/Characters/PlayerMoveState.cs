using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveState : IState
{
    private readonly PlayerBase player;

    public PlayerMoveState(PlayerBase player)
    {
        this.player = player;
    }

    public void OnEnter()
    {
        Debug.Log("플레이어 이동 상태 진입");
        // TODO: 이동 애니메이션 시작 등
    }

    public void OnUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 move = new Vector3(h, 0, v);

        if (move.magnitude > 0.01f)
        {
            player.transform.Translate(move.normalized * 5f * Time.deltaTime, Space.World);
        }
        else
        {
            player.StateMachine.ChangeState(new PlayerIdleState(player));
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            //player.StateMachine.ChangeState(new PlayerAttackState(player));
        }
    }

    public void OnExit()
    {
        Debug.Log("플레이어 이동 상태 종료");
        // TODO: 이동 애니메이션 종료 등
    }
}
