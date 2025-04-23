using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Serialization;

// 적 데이터를 관리하는 ScriptableObject 클래스
[CreateAssetMenu(fileName = "EnemyData", menuName = "ScriptableObjects/EnemyData")]
public class EnemyDataSO : ScriptableObject
{
    public List<EnemyData> enemyList = new List<EnemyData>();

    // ID로 몬스터를 찾는 메서드
    public EnemyData FindEnemy(int id)
    {
        if (enemyList == null)
        {
            Debug.LogWarning("[EnemyDataSO] Enemy list is null when trying to find Enemy with ID: " + id);
            return null;
        }
        return enemyList.Find(enemy => enemy.ID == id);
    }
}