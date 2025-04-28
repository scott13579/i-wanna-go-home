using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Trigger : MonoBehaviour
{
    private Enemy _enemy;
    private Enemy_State _enemyState;
    
    private void Awake()
    {
        _enemy = GetComponent<Enemy>();
        _enemyState = GetComponent<Enemy_State>();
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            _enemy.Hp -= (int)collision.GetComponent<Weapon>().damage;

            if (_enemy.Hp > 0)
            {
                _enemyState.hit();
            }
            else
            {
                _enemyState.Dead();
            }
        }
    }
}
