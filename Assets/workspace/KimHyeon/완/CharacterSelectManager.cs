using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class CharacterSelectManager : MonoBehaviour
{
    private List<CharacterData> characterDataList;

    private void Awake()
    {
        characterDataList = DataManager.Instance.SoContainer.characterData.characterList;
        Debug.Log($"[CharacterSelectManager] 캐릭터 데이터 로드 완료. Count: {characterDataList.Count}");

        GameManager gameManager = new GameObject("GameManager").AddComponent<GameManager>();
    }

    public List<CharacterData> GetCharacterDataList()
    {
        return characterDataList;
    }
    
}