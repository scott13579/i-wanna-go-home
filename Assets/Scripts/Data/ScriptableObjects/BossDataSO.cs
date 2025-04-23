using UnityEngine;
using System.Collections.Generic;

// 보스 데이터를 관리하는 ScriptableObject 클래스
[CreateAssetMenu(fileName = "BossData", menuName = "ScriptableObjects/BossData")]
public class BossDataSO : ScriptableObject
{
    public List<BossData> bossList = new List<BossData>();

    // ID로 보스를 찾는 메서드
    public BossData FindBoss(int id, string name)
    {
        if (bossList == null)
        {
            Debug.LogWarning("[BossDataSO] Boss list is null when trying to find boss with ID: " + id);
            return null;
        }

        return bossList.Find(boss => boss.ID == id);
    }
}