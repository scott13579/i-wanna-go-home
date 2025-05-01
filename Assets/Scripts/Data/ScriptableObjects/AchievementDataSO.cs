using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AchievementData", menuName = "ScriptableObjects/AchievementData")]
public class AchievementDataSO : ScriptableObject
{
    public List<AchievementData> achievementList = new List<AchievementData>();

    // ID로 업적을 검색하는 헬퍼 메서드
    public AchievementData FindAchievement(int id)
    {
        return achievementList.Find(a => a.ID == id);
    }
}