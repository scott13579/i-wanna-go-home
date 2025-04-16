using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;



public class PlayerGlobalData : MonoSingleton<PlayerGlobalData>
{
    PlayerGlobalDataSaveFrame data = new();

    string savePath => Path.Combine(Application.persistentDataPath, "playerData.json");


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
        data.DifficultyUnlockLevel = difficultyLevel;

        JsonSaved();
    }

    void JsonSaved()
    {
        string json = JsonUtility.ToJson(data, true); // pretty print
        File.WriteAllText(savePath, json);
        Debug.Log($"저장됨: {savePath}");
    }

    // 캐릭터 해금 업데이트
    public void UnlockCharUpdate(string unlockCharName)
    {
        data.unlockedCharacterNames.Add(unlockCharName);

        JsonSaved();
    }

    // 젬 업데이트
    public void GemUpdate(int gem)
    {
        data.gem = gem;

        JsonSaved();
    }

    // 난이도 업데이트
    public void DifficultyUnlockLevelUpdate(int difficultyLevel)
    {
        data.DifficultyUnlockLevel = difficultyLevel;

        JsonSaved();
    }




    public void LoadData() // 게임 처음 시작 시 로드
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            data = JsonUtility.FromJson<PlayerGlobalDataSaveFrame>(json);

            Debug.Log($"불러옴: {savePath}");
        }
        else
        {
            Debug.LogWarning("저장된 파일이 없습니다. 기본값 사용.");
            // 기본값 지정
            
            List<string> tempUnlockCharName = new List<string>();
            tempUnlockCharName.Add("Character_Default"); // TODO 기본 캐릭터 이름 확인, 상수화
            SaveData(tempUnlockCharName);
        }
    }
}
