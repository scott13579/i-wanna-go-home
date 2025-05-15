using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public string enemyName;
    public int maxHp;
    public int Hp;
    public float attackPower;
    public float spawnCoolTime;
    public float move_Speed;
    public float gold_Drop;
    public string enemy_Type;
    public string enemy_Trait;
    public EnemyData _enemyData;
    
    public void Init(EnemyData enemyData)
    {
        _enemyData = enemyData;
        enemyName = enemyData.Enemy_Name;
        maxHp = (int)enemyData.Enemy_Health;
        attackPower = enemyData.Enemy_Attack_Power;   
        spawnCoolTime = enemyData.Enemy_Respawn_Interval;
        move_Speed = enemyData.Enemy_Move_Speed;
        gold_Drop = enemyData.Enemy_Gold_Drop;
        enemy_Type = enemyData.Enemy_Type;
        enemy_Trait = enemyData.Enemy_Trait;
        // 여기서 ScriptableObject 로부터 데이터 초기화할 수도 있음
    }

    public void OnSpawn()
    {
        gameObject.SetActive(true);
        Hp = maxHp;
        // 체력 초기화 등
    }

    public void OnDespawn()
    {
        gameObject.SetActive(false);
    }
    
    public void setSpeed(float speed)
    {
        move_Speed = move_Speed * (1 + (speed / 100));
    }
}
