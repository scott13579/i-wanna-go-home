using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGlobalDataManager : Singleton<PlayerGlobalDataManager>
{
    PlayerGlobalData data = new();
    private const string DataFileName = "playerData";
    
    void SaveData(List<int> unlockCharID,
        int point,
        UnLockedGameModes unLockedGameModes,
        int highestClearedAscension,
        List<PlayerAchievementProgress> achievementProgressList,
        
        int difficultyLevel = 1) // 일괄 세이브
    {
        Debug.Log("playerData 경로: " + Application.persistentDataPath);
        // 글로벌 데이터 저장
        data.unlockedCharacterIds = unlockCharID;
        data.point = point;
        data.unLockedGameModes = unLockedGameModes;
        data.highestClearedAscension = highestClearedAscension;
        data.achievementProgressList = achievementProgressList;
        JsonDataHandler.Save(data, DataFileName);
    }
    
    public void UnlockCharUpdate(int id)
    {
        data.unlockedCharacterIds.Add(id);
        JsonDataHandler.Save(data, DataFileName);
    }

    public void UnlockedGameModesUpdate(UnLockedGameModes unlockedGameModes)
    {
        data.unLockedGameModes = unlockedGameModes;
        JsonDataHandler.Save(data, DataFileName);
    }

    public void HighestClearedAscensionUpdate(int highestClearedAscension)
    {
        data.highestClearedAscension = highestClearedAscension;
        JsonDataHandler.Save(data, DataFileName);
    }

    public void AchievementProgressUpdate(List<PlayerAchievementProgress> achievementProgress)
    {
        data.achievementProgressList = achievementProgress;
        JsonDataHandler.Save(data, DataFileName);
    }

    public void AddGem(int point) {
        data.point += point;
    }

    // 젬 업데이트
    public void GemUpdate(int point)
    {
        data.point = point;
        JsonDataHandler.Save(data, DataFileName);
    }

    public void LoadData()
    {
        data = JsonDataHandler.Load<PlayerGlobalData>(DataFileName);

        if (data.unlockedCharacterIds.Count == 0)
        {
            UnlockCharUpdate(3001);
        }
    }

    // 현재 해금된 캐릭터 이름 목록 반환
    // 캐릭터 씬 초기화 시 사용
    public List<int> GetUnlockedCharacterIds()
    {
        return data.unlockedCharacterIds;
    }
}