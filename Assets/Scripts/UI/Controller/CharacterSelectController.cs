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
    

    // TODO: [ADD SerializeField] 캐릭터 정보 텍스트 UI 연결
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
        this.characterSelectManager = characterSelectManager;
        this.characterDataList = characterDatas;
    }

    private void Start()
    {
        characterConfirmButton.onClick.AddListener(() => OnCharacterSelected(selectCharacterData));
        backButton.onClick.AddListener(OnClickBackButton);

        for (int i = 0; i < characterSelectButtons.Length; i++)
        {
            int index = i; // 클로저 문제 방지를 위한 지역 변수

            if (index < characterDataList.Count)
            {
                characterSelectButtons[i].onClick.AddListener(() =>
                {
                    selectCharacterData = characterDataList[index];
                    Debug.Log($"선택 캐릭터 이름: {selectCharacterData.Character_Name}");

                    // TODO: [ADD] UI에 캐릭터 정보 업데이트
                    UpdateCharacterInfoUI(selectCharacterData);
                });
            }
            else
            {
                // 버튼이 더 많을 때는 버튼을 비활성화하거나, 리스너를 비워두는 등 예외 처리
                characterSelectButtons[i].interactable = false; // 예: 비활성화 처리
                Debug.LogWarning($"CharacterData가 부족하여 {i + 1}번 버튼은 비활성화됩니다.");
            }
        }

        selectCharacterData = characterDataList[0]; // 디폴트 1번 캐릭터 선택 상태

        // TODO: characterDataList 의 데이터를 UI로 표시
    }

    private void OnCharacterSelected(CharacterData characterData)
    {
        // 선택한 캐릭터 정보 세팅
        characterSelectManager.CharacterSelect(characterData);

        // 목적지 씬 설정
        SceneTransitionData.NextScene = "Game Scene";

        // 로딩 씬으로 이동
        SceneManager.LoadScene("Loading Scene");
    }

    private void OnClickBackButton()
    { 
        // 목적지 씬 설정
        SceneTransitionData.NextScene = "Main Scene";

        // 로딩 씬으로 이동
        SceneManager.LoadScene("Loading Scene");
    }

    // TODO: [ADD] 선택된 캐릭터 데이터를 UI에 표시하는 함수
    private void UpdateCharacterInfoUI(CharacterData data)
    {
        characterNameText.text = data.Character_Name;
        characterInfoText.text = data.Character_Info;

        attackPowerText.text = $"+{data.Character_Attack_Power}";
        moveSpeedText.text = $"+{data.Character_Move_Speed}";
        attackSpeedText.text = $"+{data.Character_Attack_Speed}";
        healthText.text = $"+{data.Character_Health}";
        rangeText.text = $"+{data.Character_Range}";
    }
}
