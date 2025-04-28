using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// TODO: [ADD Header]
public class CharacterSelectController : MonoBehaviour
{
    [SerializeField] private Button characterConfirmButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button[] characterSelectButtons;

    [SerializeField] private TMP_Text characterNameText;
    [SerializeField] private TMP_Text characterInfoText;
    [SerializeField] private TMP_Text attackPowerText;
    [SerializeField] private TMP_Text moveSpeedText;
    [SerializeField] private TMP_Text attackSpeedText;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text rangeText;

    List<CharacterData> characterDataList = new List<CharacterData>();
    CharacterData selectCharacterData;

    CharacterSelectManager characterSelectManager;
    
    public void Init(CharacterSelectManager characterSelectManager, List<CharacterData> characterDatas)
    {
        Debug.Log("[CharacterSelectController] Init 호출됨");
        this.characterSelectManager = characterSelectManager;
        this.characterDataList = characterDatas;

        SetupButtons();
    }

    private void SetupButtons()
    {
        Debug.Log("[CharacterSelectController] SetupButtons 호출됨");

        characterConfirmButton.onClick.AddListener(() => OnCharacterSelected(selectCharacterData));
        backButton.onClick.AddListener(OnClickBackButton);

        for (int i = 0; i < characterSelectButtons.Length; i++)
        {
            int index = i;

            if (index < characterDataList.Count)
            {
                characterSelectButtons[i].onClick.AddListener(() =>
                {
                    selectCharacterData = characterDataList[index];
                    Debug.Log($"[CharacterSelectController] 선택 캐릭터: {selectCharacterData.Character_Name}");
                    UpdateCharacterInfoUI(selectCharacterData);
                });
            }
            else
            {
                characterSelectButtons[i].interactable = false;
                Debug.LogWarning($"[CharacterSelectController] CharacterData 부족 - 버튼 비활성화 ({i})");
            }
        }

        Debug.Log($"[CharacterSelectController] characterDataList.Count: {characterDataList.Count}");

        if (characterDataList.Count > 0)
        {
            selectCharacterData = characterDataList[0];
            UpdateCharacterInfoUI(selectCharacterData);
            Debug.Log($"[CharacterSelectController] 기본 캐릭터 설정: {selectCharacterData.Character_Name}");
        }
    }

    private void OnCharacterSelected(CharacterData characterData)
    {
        // TODO: characterData 를 GameManager에 전달하는 함수
        GameManager.Instance.SetSelectedCharacter(characterData);

        SceneTransitionData.NextScene = "Game Scene";
        SceneManager.LoadScene("Loading Scene");
    }

    private void OnClickBackButton()
    {
        SceneTransitionData.NextScene = "Main Scene";
        SceneManager.LoadScene("Loading Scene");
    }

    private void UpdateCharacterInfoUI(CharacterData data)
    {
        characterNameText.text = data.Character_Name;
        characterInfoText.text = data.Character_Info;
        attackPowerText.text = $"+{data.Character_Attack_Power}";
        moveSpeedText.text = $"+{data.Character_Move_Speed}";
        attackSpeedText.text = $"+{data.Character_Attack_Speed}";
        healthText.text = $"+{data.Character_Health}";
        rangeText.text = $"+{data.Character_Range}";

        Debug.Log($"[CharacterSelectController] 캐릭터 설명 확인: {data.Character_Info}");
    }
}
