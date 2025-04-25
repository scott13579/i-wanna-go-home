using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerGlobalDataManager : MonoSingleton<PlayerGlobalDataManager>
{
    PlayerGlobalData data = new();

   // string savePath => Path.Combine(Application.persistentDataPath, "playerData.json");


    private void Start() 
    {
        DontDestroyOnLoad(this);

        LoadData();
    }

    void SaveData(List<string> unlockCharName, int gem = 10, int difficultyLevel=1) // 일괄 세이브
    {
        // 글로벌 데이터 저장
        data.unlockedCharacterNames = unlockCharName;
        data.gem = gem;
        JsonDataHandler.Save(data, "playerData");
    }


    // 캐릭터 해금 업데이트
    public void UnlockCharUpdate(string unlockCharName)
    {
        data.unlockedCharacterNames.Add(unlockCharName);
        JsonDataHandler.Save(data, "playerData");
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
            data.unlockedCharacterNames.Add("Character_Default");
            SaveData(data.unlockedCharacterNames);
        }
    }
}
