using System.Collections.Generic;
using UnityEngine;

public class CharacterSelectManager : MonoBehaviour
{
    private GameProgressDataManager currentGameProgressDataManager;
    private List<CharacterData> characterDataList;

    private void Awake()
    {
        characterDataList = DataManager.Instance.SoContainer.characterData.characterList;
        Debug.Log($"[CharacterSelectManager] 캐릭터 데이터 로드 완료. Count: {characterDataList.Count}");
    }

    public List<CharacterData> GetCharacterDataList()
    {
        return characterDataList;
    }

    public void CharacterSelect(CharacterData selectedCharacter)
    {
        if (currentGameProgressDataManager == null)
        {
            Debug.LogError("[CharacterSelectManager] GameProgressDataManager가 설정되지 않았습니다.");
            return;
        }

        currentGameProgressDataManager.SetCharacter(selectedCharacter);
        Debug.Log($"[CharacterSelectManager] 선택한 캐릭터: {selectedCharacter.Character_Name}");
    }

    public void SetGameProgressData(GameProgressDataManager dataManager)
    {
        currentGameProgressDataManager = dataManager;
    }
}