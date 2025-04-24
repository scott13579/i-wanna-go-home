using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public string enemyName;
    public int maxHp;
    public float attackPower;
    public float spawnCoolTime;

    public void Init(EnemyData enemyData)
    {
        enemyName = enemyData.Enemy_Name;
        maxHp = (int)enemyData.Enemy_Health;
        attackPower = enemyData.Enemy_Attack_Power;   
        spawnCoolTime = enemyData.Enemy_Respawn_Interval;
        // 여기서 ScriptableObject 로부터 데이터 초기화할 수도 있음
    }

    public void OnSpawn()
    {
        gameObject.SetActive(true);
        // 체력 초기화 등
    }

    public void OnDespawn()
    {
        gameObject.SetActive(false);
    }
}
