using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGlobalDataManager : Singleton<PlayerGlobalDataManager>
{
    PlayerGlobalData data = new();

    void SaveData(List<string> unlockCharName, int gem = 10, int difficultyLevel = 1) // 일괄 세이브
    {
        Debug.Log("playerData 경로: " + Application.persistentDataPath);
        // 글로벌 데이터 저장
        data.unlockedCharacterNames = unlockCharName;
        data.gem = gem;
        JsonDataHandler.Save(data, "playerData");
    }

    // 캐릭터 해금 업데이트
    public void UnlockCharUpdate(string unlockCharName)
    {
        if (!data.unlockedCharacterNames.Contains(unlockCharName))
        {
            data.unlockedCharacterNames.Add(unlockCharName);
            JsonDataHandler.Save(data, "playerData");
        }
    }

    public void AddGem(int gem)
    {
        data.gem += gem;
    }

    // 젬 업데이트
    public void GemUpdate(int gem)
    {
        data.gem = gem;
        JsonDataHandler.Save(data, "playerData");
    }

    public void LoadData()
    {
        data = JsonDataHandler.Load<PlayerGlobalData>("playerData");
        if (data.unlockedCharacterNames.Count == 0)
        {
            data.unlockedCharacterNames.Add("신입");
            SaveData(data.unlockedCharacterNames);
        }
    }

    // 현재 해금된 캐릭터 이름 목록 반환
    // 캐릭터 씬 초기화 시 사용
    public List<string> GetUnlockedCharacterNames()
    {
        return data.unlockedCharacterNames;
    }
}