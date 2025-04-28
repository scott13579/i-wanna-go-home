using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Trigger : MonoBehaviour
{
    private PlayerMover _player;
    private Player_State _playerState;

    private void Awake()
    {
        _player = GetComponent<PlayerMover>();
        _playerState = GetComponent<Player_State>();
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (!collision.gameObject.CompareTag("Enemy"))
            return;

        Debug.Log("적에게 닿음");
        _player.Character_Health -= (int)collision.GetComponent<Enemy>().attackPower;

        if (_player.Character_Health > 0)
        {
            Debug.Log("_playerState.hit 동작");
            _playerState.hit();
        }
        else
        {
            _playerState.Dead();
        }
    }
}
