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

        // 캐릭터 해금 여부 설정
        var unlockedNames = PlayerGlobalDataManager.Instance.GetUnlockedCharacterNames();
        Debug.Log($"해금된 캐릭터 목록: {string.Join(", ", unlockedNames)}");

        foreach (var data in characterDataList)
        {
            data.IsUnlocked = unlockedNames.Contains(data.Character_Name);
        }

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
                var characterData = characterDataList[index];
                var button = characterSelectButtons[i];
                var lockOverlay = button.transform.Find("LockOverlay");

                button.interactable = true; // 항상 클릭 가능하도록 설정

                if (characterData.IsUnlocked)
                {
                    if (lockOverlay != null) lockOverlay.gameObject.SetActive(false);

                    // 해금 캐릭터: 선택 & 정보 표시
                    button.onClick.AddListener(() =>
                    {
                        selectCharacterData = characterData;
                        Debug.Log($"[CharacterSelectController] 선택 캐릭터: {selectCharacterData.Character_Name}");
                        UpdateCharacterInfoUI(selectCharacterData);
                    });
                }
                else
                {
                    if (lockOverlay != null) lockOverlay.gameObject.SetActive(true);

                    // 잠긴 캐릭터: 팝업 출력
                    button.onClick.AddListener(() =>
                    {
                        Debug.Log($"[CharacterSelectController] 잠긴 캐릭터입니다: {characterData.Character_Name}");
                        Debug.Log($"해금 조건: {characterData.UnlockCondition}");

                        // 팝업 호출
                        var popup = UIManager.Instance.GetComponentFromPanel<UnlockPopupPanelController>(UIPanelType.UnlockPopupPanel);
                        if (popup != null)
                        {
                            popup.SetMessage(characterData.UnlockCondition);
                            UIManager.Instance.ShowPanel(UIPanelType.UnlockPopupPanel);
                        }
                        else
                        {
                            Debug.LogWarning("[CharacterSelectController] UnlockPopup 패널을 찾을 수 없습니다.");
                        }
                    });
                }
            }
            else
            {
                characterSelectButtons[i].interactable = false;
                Debug.LogWarning($"[CharacterSelectController] CharacterData 부족 - 버튼 비활성화 ({i})");
            }
        }

        Debug.Log($"[CharacterSelectController] characterDataList.Count: {characterDataList.Count}");

        // ✅ 기본 선택 캐릭터: 해금된 것 중 첫 번째
        var defaultUnlocked = characterDataList.Find(c => c.IsUnlocked);
        if (defaultUnlocked != null)
        {
            selectCharacterData = defaultUnlocked;
            UpdateCharacterInfoUI(selectCharacterData);
            Debug.Log($"[CharacterSelectController] 기본 캐릭터 설정: {selectCharacterData.Character_Name}");
        }
        else
        {
            Debug.LogWarning("[CharacterSelectController] 해금된 캐릭터가 없습니다.");
        }
    }

    private void OnCharacterSelected(CharacterData characterData)
    {
        GameManager.Instance.SetSelectedCharacter(characterData);
        SceneLoader.Instance.LoadScene("Game Scene");
    }

    private void OnClickBackButton()
    {
        SceneLoader.Instance.LoadScene("Main Scene");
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
