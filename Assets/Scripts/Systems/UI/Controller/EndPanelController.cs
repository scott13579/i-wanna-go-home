using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndPanelController : MonoBehaviour
{
    [SerializeField] private Button restartButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private Button mainButton;
    
    private RectTransform optionsPanelRect;
    private PopupPanelController optionsPanel;
    private RectTransform popupPanelRect;
    private PopupPanelController popupPanel;

    private void Start()
    {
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
        
        restartButton.onClick.AddListener(OnRestartClicked);
        exitButton.onClick.AddListener(OnExitClicked);
        optionsButton.onClick.AddListener(OnOptionsClicked);
        mainButton.onClick.AddListener(OnMainClicked);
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