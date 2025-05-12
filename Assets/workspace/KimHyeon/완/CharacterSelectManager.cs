using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class CharacterSelectManager : MonoBehaviour
{
    private List<CharacterData> characterDataList;

    private void Awake()
    {
        try
        {
            characterDataList = DataManager.Instance.SoContainer.characterData.characterList;
            Debug.Log($"[CharacterSelectManager] 캐릭터 데이터 로드 완료. Count: {characterDataList.Count}");

            GameManager gameManager = new GameObject("GameManager").AddComponent<GameManager>();
        }
        catch (Exception e)
        {
            Debug.LogError("씬 충돌 예외처리");
        }
    }

    public List<CharacterData> GetCharacterDataList()
    {
        return characterDataList;
    }
    
}