using UnityEngine;
using System.Collections.Generic;

// 적 데이터를 관리하는 ScriptableObject 클래스
[CreateAssetMenu(fileName = "MonsterData", menuName = "ScriptableObjects/MonsterData")]
public class MonsterDataSO : ScriptableObject
{
    public List<MonsterData> monsterList = new List<MonsterData>();

    // ID로 몬스터를 찾는 메서드
    public MonsterData FindMonster(int id)
    {
        if (monsterList == null)
        {
            Debug.LogWarning("[MonsterDataSO] Monster list is null when trying to find monster with ID: " + id);
            return null;
        }
        return monsterList.Find(monster => monster.ID == id);
    }
}