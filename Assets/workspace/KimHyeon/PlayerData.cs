using Base;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;



public class PlayerData : MonoSingleton<PlayerData>
{
    public int coin;
    public bool[] unlockedCharacters;
    public int maxStageReached;
    public bool isHardModeUnlocked;

    string savePath => Path.Combine(Application.persistentDataPath, "playerData.json");


    private void Start() {
        DontDestroyOnLoad(this);
    }

    public void SaveData()
    {
        PlayerSaveDataFrame data = new PlayerSaveDataFrame
        {
            coin = this.coin,
            unlockedCharacters = this.unlockedCharacters,
            maxStageReached = this.maxStageReached,
            isHardModeUnlocked = this.isHardModeUnlocked,
        };

        string json = JsonUtility.ToJson(data, true); // pretty print
        File.WriteAllText(savePath, json);
        Debug.Log($"저장됨: {savePath}");
    }

    public void LoadData()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            PlayerSaveDataFrame data = JsonUtility.FromJson<PlayerSaveDataFrame>(json);

            this.coin = data.coin;
            this.unlockedCharacters = data.unlockedCharacters;
            this.maxStageReached = data.maxStageReached;
            this.isHardModeUnlocked = data.isHardModeUnlocked;

            Debug.Log($"불러옴: {savePath}");
        }
        else
        {
            Debug.LogWarning("저장된 파일이 없습니다. 기본값 사용.");
            // 기본값 지정
            unlockedCharacters = new bool[5]; // 캐릭터 수 맞춰서
        }
    }
}
