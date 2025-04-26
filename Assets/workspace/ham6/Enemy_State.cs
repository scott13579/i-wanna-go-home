using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_State : MonoBehaviour
{
    private Enemy _enemy;
    
    private void Awake()
    {
        _enemy = GetComponent<Enemy>();
    }

    public void hit()
    {
        
    }

    public void Dead()
    {
        _enemy.OnDespawn();
    }
}
