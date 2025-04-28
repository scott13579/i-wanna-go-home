using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;

public class MainMenuButtonsController : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button optionsButton;

    private RectTransform optionsPanelRect;
    private PopupPanelController optionsPanel;

    [SerializeField] private float slideDistance = 2000f;
    [SerializeField] private float duration = 0.3f;

    private void Start()
    {
        optionsPanelRect = UIManager.Instance.GetComponentFromPanel<RectTransform>(UIPanelType.OptionsPanel);
        if (optionsPanelRect == null)
        {
            Debug.LogError("UIManager에서 OptionsPanel을 찾을 수 없습니다.");
            return;
        }

        optionsPanel = optionsPanelRect.GetComponent<PopupPanelController>();
        if (optionsPanel == null)
        {
            Debug.LogWarning("OptionsPanel에 PopupPanelController가 없습니다.");
        }

        // 버튼 리스너 등록
        newGameButton.onClick.AddListener(OnNewGameClicked);
        continueButton.onClick.AddListener(OnContinueClicked);
        optionsButton.onClick.AddListener(OnOptionsClicked);

        Debug.Log("OptionsPanel 정상 연결됨");
    }

    private void OnNewGameClicked()
    {
        SceneTransitionData.NextScene = "Char Select Scene";
        SceneManager.LoadScene("Loading Scene");
    }

    private void OnContinueClicked()
    {
        SceneTransitionData.NextScene = "Char Select Scene";
        SceneManager.LoadScene("Loading Scene");
    }

    private void OnOptionsClicked()
    {
        if (optionsPanel == null)
        {
            Debug.LogWarning("optionsPanel이 null입니다.");
            return;
        }

        optionsPanel.gameObject.SetActive(true); // 애니메이션은 OnEnable에서 실행
    }
}