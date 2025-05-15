using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndPanelController : MonoBehaviour
{
    [Header("층수/ 승천 /코인")]
    [SerializeField] private TMP_Text floorText;
    [SerializeField] private TMP_Text difficultyText;   // 예: "승천"
    [SerializeField] private TMP_Text coinText;
    
    [Header("UI Buttons")]
    [SerializeField] private Button restartButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private Button mainButton;
    
    [Header("Weapon Cell")]
    [SerializeField] private Transform weaponParentTransform;
    [SerializeField] private EndWeaponCell weaponCellPrefab;
    
    [Header("Item Cell")]
    [SerializeField] private Transform itemParentTransform;
    [SerializeField] private EndItemCell itemCellPrefab;
    
    [Header("Character Stats")]
    [SerializeField] private TMP_Text characterNameText;   // 캐릭터 이름 텍스트
    [SerializeField] private TMP_Text[] statTexts;
    // statTexts[0] = 체력
    // statTexts[1] = 회복속도
    // statTexts[2] = 이동속도
    // statTexts[3] = 공격속도
    // statTexts[4] = 공격력
    // statTexts[5] = 사거리
    
    private RectTransform optionsPanelRect;
    private PopupPanelController optionsPanel;
    private RectTransform popupPanelRect;
    private PopupPanelController popupPanel;
    private GameProgressDataManager gameProgressDataManager;

    private void Start()
    {
        // Panel
        optionsPanelRect = UIManager.Instance.GetComponentFromPanel<RectTransform>(UIPanelType.OptionsPanel);
        if (optionsPanelRect == null) {
            Debug.LogError("UIManager에서 OptionsPanel을 찾을 수 없습니다.");
        } else {
            optionsPanel = optionsPanelRect.GetComponent<PopupPanelController>();
            if (optionsPanel == null)
                Debug.LogWarning("OptionsPanel에 PopupPanelController가 없습니다.");
        }
        
        popupPanelRect = UIManager.Instance.GetComponentFromPanel<RectTransform>(UIPanelType.PopupPanel);
        if (popupPanelRect == null) {
            Debug.LogError("UIManager에서 PopupPanel을 찾을 수 없습니다.");
        } else {
            popupPanel = popupPanelRect.GetComponent<PopupPanelController>();
            if (popupPanel == null)
                Debug.LogWarning("popupPanel에 PopupPanelController가 없습니다.");
        }
        
        // Button
        restartButton.onClick.AddListener(OnRestartClicked);
        exitButton.onClick.AddListener(OnExitClicked);
        optionsButton.onClick.AddListener(OnOptionsClicked);
        mainButton.onClick.AddListener(OnMainClicked);
        
        // Data
        var progress = GameManager.Instance?.LoadGameProgressDataManager();
        if (progress == null)
        {
            Debug.LogError("[EndPanelController] GameProgressDataManager가 null입니다. 데이터가 날아간 상태입니다.");
            return;
        }

        InitEndGameResult();
    }
    
    // 층수 가져오기
    public void UpdateFloor()
    {
        if (gameProgressDataManager == null)
        {
            Debug.LogWarning("GameProgressDataManager가 할당되지 않았습니다.");
            return;
        }

        int stage = gameProgressDataManager.GetRecentSavedStageCount();
        floorText.text = $"{stage}층";
    }
    
    // 승천 가져오기
    public void UpdateDifficulty()
    {
        int level = StageManager.Instance.DifficultyLevel;
        difficultyText.text = $"{GetDifficultyText(level)}";
    }
    
    private string GetDifficultyText(int level)
    {
        return level switch
        {
            _ => $"입사{level}년차"
        };
    }
    
    // 코인, 골드, 돈 가져오기
    public void UpdateCoin()
    {
        int coin = GameManager.Instance.LoadGameProgressDataManager().GetCoin();
        coinText.text = coin.ToString();
    }
    
    public void SetDataManager(GameProgressDataManager manager)
    {
        gameProgressDataManager = manager;
    }

    
    public void InitEndGameResult()
    {
        ShowWeapons();
        ShowItems();
        ShowCharacterStats();
        UpdateFloor();
        UpdateDifficulty();
        UpdateCoin();
    }

    void ShowWeapons()
    {
        foreach (Transform child in weaponParentTransform) Destroy(child.gameObject);

        foreach (var weapon in DataManager.Instance.DynamicSoContainer.inventory_WeaponData.weaponList)
        {
            var cell = Instantiate(weaponCellPrefab, weaponParentTransform);
            cell.Setup(weapon);
        }
    }

    void ShowItems()
    {
        var itemSO = GameManager.Instance.LoadGameProgressDataManager().LoadToInventoryItemSO();
        if (itemSO == null || itemSO.itemList == null) return;

        foreach (Transform child in itemParentTransform)
            Destroy(child.gameObject);

        foreach (var item in itemSO.itemList)
        {
            var cell = Instantiate(itemCellPrefab, itemParentTransform);
            cell.Setup(item);
        }
    }

    void ShowCharacterStats()
    {
        var characterData = GameManager.Instance.LoadGameProgressDataManager().currentCharacterData;

        if (characterData == null)
        {
            Debug.LogWarning("[EndPanelController] currentCharacterData가 null입니다.");
            return;
        }

        // 캐릭터 이름 
        characterNameText.text = characterData.Character_Name ?? "이름 없음";

        // 캐릭터 스탯
        if (statTexts.Length < 6)
        {
            Debug.LogWarning("[EndPanelController] statTexts 배열 길이가 부족합니다. 최소 6개 필요.");
            return;
        }

        statTexts[0].text = $"체력 +{characterData.Character_Health:F1}";
        statTexts[1].text = $"회복속도 +{characterData.Character_HP_Regeneration:F1}";
        statTexts[2].text = $"이동속도 +{characterData.Character_Move_Speed:F1}";
        statTexts[3].text = $"공격속도 +{characterData.Character_Attack_Speed:F1}";
        statTexts[4].text = $"공격력 +{characterData.Character_Attack_Power:F1}";
        statTexts[5].text = $"사거리 +{characterData.Character_Range:F1}";
    }

    private void OnRestartClicked()
    {
        SceneLoader.Instance.LoadScene("Char Select Scene");
    }

    private void OnExitClicked()
    {
        var popup = UIManager.Instance.GetComponentFromPanel<ConfirmPopupPanelController>(UIPanelType.PopupPanel);
        if (popup != null)
        {
            popup.Show(
                title: "종료 확인",
                message: "정말 게임을 중단하고 메인 화면으로 돌아가시겠습니까?",
                onConfirm: () => {
                    SceneLoader.Instance.LoadScene("Main Scene");
                },
                onCancel: () => {
                    Debug.Log("취소됨");
                },
                confirmText: "예",
                cancelText: "아니요"
            );
        }
    }

    private void OnOptionsClicked()
    {
        if (optionsPanel == null) return;
        UIManager.Instance.ShowPanel(UIPanelType.OptionsPanel);
    }
    
    private void OnMainClicked()
    {
        SceneLoader.Instance.LoadScene("Main Scene");
    }
}