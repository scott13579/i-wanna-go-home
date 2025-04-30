using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.Serialization;

public class MainMenuButtonsController : MonoBehaviour {
    [Header("Buttons")]
    [SerializeField] private Button gameStartButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button myButton;
    [SerializeField] private Button mainShopButton;

    private RectTransform optionsPanelRect;
    private PopupPanelController optionsPanel;
    private RectTransform myPanelRect;
    private PopupPanelController myPanel;
    private RectTransform mainShopPanelRect;
    private PopupPanelController mainShopPanel;
    private RectTransform gameStartPanelRect;
    private PopupPanelController gameStartPanel;

    [SerializeField] private float slideDistance = 2000f;
    [SerializeField] private float duration = 0.3f;
    [SerializeField] private RectTransform mainMenuPanelRect;

    private Vector2 mainMenuPanelOriginalPos;
    
    public static MainMenuButtonsController Instance { get; private set; }

    private void Awake() {
        if (mainMenuPanelRect == null)
            Debug.LogError("MainMenuPanel RectTransform이 연결되지 않았습니다.");
        else
            mainMenuPanelOriginalPos = mainMenuPanelRect.anchoredPosition;
        
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // 중복 방지
            return;
        }

        Instance = this;
    }
    
    private void OnDestroy()
    {
        // 씬 전환 시 싱글톤 초기화
        if (Instance == this)
            Instance = null;
    }

    private void Start() {

        optionsPanelRect = UIManager.Instance.GetComponentFromPanel<RectTransform>(UIPanelType.OptionsPanel);
        if (optionsPanelRect == null) {
            Debug.LogError("UIManager에서 OptionsPanel을 찾을 수 없습니다.");
        } else {
            optionsPanel = optionsPanelRect.GetComponent<PopupPanelController>();
            if (optionsPanel == null)
                Debug.LogWarning("OptionsPanel에 PopupPanelController가 없습니다.");
        }
        
        myPanelRect = UIManager.Instance.GetComponentFromPanel<RectTransform>(UIPanelType.MyPanel);
        if (myPanelRect == null) {
            Debug.LogError("UIManager에서 MyPanel을 찾을 수 없습니다.");
        } else {
            myPanel = myPanelRect.GetComponent<PopupPanelController>();
        }

        mainShopPanelRect = UIManager.Instance.GetComponentFromPanel<RectTransform>(UIPanelType.MainShopPanel);
        if (mainShopPanelRect == null) {
            Debug.LogWarning("UIManager에서 MainShopPanel을 찾을 수 없습니다.");
        } else {
            mainShopPanel = mainShopPanelRect.GetComponent<PopupPanelController>();
        }

        gameStartPanelRect = UIManager.Instance.GetComponentFromPanel<RectTransform>(UIPanelType.GameStartPanel);
        if (gameStartPanelRect == null) {
            Debug.LogWarning("UIManager에서 GameStartPanel을 찾을 수 없습니다.");
        } else {
            gameStartPanel = gameStartPanelRect.GetComponent<PopupPanelController>();
        }

        gameStartButton.onClick.AddListener(OnGameStartClickedWithCamera);
        optionsButton.onClick.AddListener(OnOptionsClickedWithCamera);
        backButton.onClick.AddListener(OnClickBackButton);
        myButton.onClick.AddListener(OnMyClickedWithCamera);
        mainShopButton.onClick.AddListener(OnMainShopClickedWithCamera);
    }

    private void OnClickBackButton() {
        SceneTransitionData.NextScene = "Main Scene";
        SceneManager.LoadScene("Loading Scene");
    }

    private void OnNewGameClicked() {
        if (gameStartPanel == null) return;
        HideMainMenuPanelToLeft();
        gameStartPanel.gameObject.SetActive(true); // 애니메이션은 OnEnable에서 실행
    }
    

    private void OnOptionsClicked() {
        if (optionsPanel == null) return;
        HideMainMenuPanelToLeft();
        optionsPanel.gameObject.SetActive(true); // 애니메이션은 OnEnable에서 실행
    }

    private void OnMyClicked() {
        if (myPanel == null) return;
        HideMainMenuPanelToLeft();
        myPanel.gameObject.SetActive(true); // 애니메이션은 OnEnable에서 실행
    }

    private void OnMainShopClicked() {
        if (mainShopPanel == null) return;
        HideMainMenuPanelToLeft();
        mainShopPanel.gameObject.SetActive(true);
    }


    // 카메라이동 후 이벤트 호출
    private void OnGameStartClickedWithCamera() {
        var strategy = ScriptableObject.CreateInstance<CinematicCameraStrategy>();
        strategy.SetPath(MainSceneCameraController.Instance.GameStartPath);
        strategy.OnPathFinished = OnNewGameClicked;

        CameraManager.Instance.SetStrategy(strategy);
    }

    private void OnOptionsClickedWithCamera() {
        var strategy = ScriptableObject.CreateInstance<CinematicCameraStrategy>();
        strategy.SetPath(MainSceneCameraController.Instance.SettingPath);
        strategy.OnPathFinished = OnOptionsClicked;

        CameraManager.Instance.SetStrategy(strategy);
    }


    private void OnMyClickedWithCamera() {
        var strategy = ScriptableObject.CreateInstance<CinematicCameraStrategy>();
        strategy.SetPath(MainSceneCameraController.Instance.SettingPath);
        strategy.OnPathFinished = OnMyClicked;

        CameraManager.Instance.SetStrategy(strategy);
    }

    private void OnMainShopClickedWithCamera() {
        var strategy = ScriptableObject.CreateInstance<CinematicCameraStrategy>();
        strategy.SetPath(MainSceneCameraController.Instance.SettingPath);
        strategy.OnPathFinished = OnMainShopClicked;

        CameraManager.Instance.SetStrategy(strategy);
    }
    
    private void HideMainMenuPanelToLeft()
    {
        mainMenuPanelRect.DOAnchorPosX(-2000f, duration).SetEase(Ease.InOutCubic);
    }

    public void ShowMainMenuPanelFromRight()
    {
        mainMenuPanelRect.anchoredPosition = new Vector2(-1000f, 0);

        mainMenuPanelRect.DOAnchorPos(Vector2.zero, duration)
            .SetEase(Ease.InOutCubic)
            .OnComplete(() => Debug.Log("Tween 완료: 중앙 도달"));
    }
    
}
