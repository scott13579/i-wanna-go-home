using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;



public class PlayerGlobalData : MonoSingleton<PlayerGlobalData>
{
    private PlayerSaveDataFrame data = new PlayerSaveDataFrame();

    string savePath => Path.Combine(Application.persistentDataPath, "playerData.json");


    private void Start() 
    {
        DontDestroyOnLoad(this);

        LoadData();
    }

    public void SaveData() // 변동 사항 있을때 (해금등)
    {
        // TODO 현재 임시값, 글로벌 데이터 저장
        data.coin = 10;
        data.unlockedCharacters = new bool[5];
        data.maxStageReached = 1;
        data.isHardModeUnlocked = false;
        
        string json = JsonUtility.ToJson(data, true); // pretty print
        File.WriteAllText(savePath, json);
        Debug.Log($"저장됨: {savePath}");
    }

    public void LoadData() // 게임 처음 시작 시 로드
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
            // TODO 기본 글로벌 데이터 저장
        }
    }
}
