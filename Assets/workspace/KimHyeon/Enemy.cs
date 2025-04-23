using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public string enemyName;
    public int maxHp;
    public int attackPower;
    public float spawnCoolTime;

    public void Init(EnemyInfoData enemyData)
    {
        enemyName = enemyData.enemyName;
        maxHp = enemyData.maxHp;
        attackPower = enemyData.attackPower;   
        spawnCoolTime = enemyData.spawnCoolTime;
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
