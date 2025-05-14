using UnityEngine;
using UnityEngine.UI;

public class PauseMenuController : MonoBehaviour
{
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private Button mainButton;
    [SerializeField] private Button exitButton;

    private RectTransform optionsPanelRect;
    private PopupPanelController optionsPanel;

    private void Start()
    {
        resumeButton.onClick.AddListener(OnResumeClicked);
        restartButton.onClick.AddListener(OnRestartClicked);
        optionsButton.onClick.AddListener(OnOptionsClicked);
        mainButton.onClick.AddListener(OnMainClicked);
        exitButton.onClick.AddListener(OnExitClicked);

        optionsPanelRect = UIManager.Instance.GetComponentFromPanel<RectTransform>(UIPanelType.OptionsPanel);
        if (optionsPanelRect != null)
        {
            optionsPanel = optionsPanelRect.GetComponent<PopupPanelController>();
        }
    }

    private void OnResumeClicked()
    {
        GameManager.Instance.TogglePause();
    }

    private void OnRestartClicked()
    {
        ResumeTimeAndLoadScene("Char Select Scene");
    }

    private void OnMainClicked()
    {
        ResumeTimeAndLoadScene("Main Scene");
    }

    private void OnOptionsClicked()
    {
        if (optionsPanel != null)
            UIManager.Instance.ShowPanel(UIPanelType.OptionsPanel);
    }

    private void OnExitClicked()
    {
        var popup = UIManager.Instance.GetComponentFromPanel<ConfirmPopupPanelController>(UIPanelType.PopupPanel);
        if (popup != null)
        {
            popup.Show(
                title: "종료 확인",
                message: "정말 게임을 중단하고 메인 화면으로 돌아가시겠습니까?",
                onConfirm: () => ResumeTimeAndLoadScene("Main Scene"),
                onCancel: () => Debug.Log("취소됨"),
                confirmText: "예",
                cancelText: "아니요"
            );
        }
    }

    private void ResumeTimeAndLoadScene(string sceneName)
    {
        // 반드시 timeScale을 복구한 다음 씬 이동
        if (GameManager.Instance.currentState == GameManager.GameState.Paused)
        {
            Time.timeScale = 1f;
        }
        
        GameManager.Instance.ThisGameIsOver(); // GameObject 파괴 및 null 처리

        SceneLoader.Instance.LoadScene(sceneName);
    }
}
