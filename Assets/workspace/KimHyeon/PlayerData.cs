using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;



public class PlayerData : MonoSingleton<PlayerData>
{
    private PlayerSaveDataFrame data = new PlayerSaveDataFrame();

    string savePath => Path.Combine(Application.persistentDataPath, "playerData.json");


    private void Start() {
        DontDestroyOnLoad(this);
        // if (Exist()) {
        //     LoadData();
        // }
        // else {
        //     CreateData();
        // }
    }

    public void SaveData() {
        data.coin = 10;
        data.unlockedCharacters = new bool[5];
        data.maxStageReached = 1;
        data.isHardModeUnlocked = false;
        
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

            Debug.Log($"불러옴: {savePath}");
        }
        else
        {
            Debug.LogWarning("저장된 파일이 없습니다. 기본값 사용.");
            // 기본값 지정
            // unlockedCharacters = new bool[5]; // 캐릭터 수 맞춰서
        }
    }
}
