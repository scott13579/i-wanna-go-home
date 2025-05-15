using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;
using Systems.UI.Controller;
using UnityEngine.Serialization;

public class MainMenuButtonsController : MonoBehaviour {
    [Header("Buttons")]
    [SerializeField] private Button gameStartButton;
    [SerializeField] private Button optionsButton;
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
    
    private void Awake() {
        if (mainMenuPanelRect == null)
            Debug.LogError("MainMenuPanel RectTransform이 연결되지 않았습니다.");
        else
            mainMenuPanelOriginalPos = mainMenuPanelRect.anchoredPosition;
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
        myButton.onClick.AddListener(OnMyClickedWithCamera);
        mainShopButton.onClick.AddListener(OnMainShopClickedWithCamera);
    }

    private void OnNewGameClicked() {
        if (gameStartPanel == null) return;
        HideMainMenuPanelToLeft();
    }
    

    private void OnOptionsClicked() {
        if (optionsPanel == null) return;
        HideMainMenuPanelToLeft();
    }

    private void OnMyClicked() {
        if (myPanel == null) return;
        HideMainMenuPanelToLeft();
    }

    private void OnMainShopClicked() {
        if (mainShopPanel == null) return;
        HideMainMenuPanelToLeft();
    }


    private void OnGameStartClickedWithCamera() {
        HideMainMenuPanelToLeft();
        EffectManager.Instance.StopEffect("Main Camera.HeadLookAround");

        var strategy = ScriptableObject.CreateInstance<CinematicCameraStrategy>();
        strategy.SetPath(MainSceneCameraController.Instance.GameStartPath);
        strategy.OnPathFinished = OnNewGameClicked;

        CameraManager.Instance.SetStrategy(strategy, new List<Transform>());
    }

    private void OnOptionsClickedWithCamera() {
        HideMainMenuPanelToLeft();
        EffectManager.Instance.StopEffect("Main Camera.HeadLookAround");

        var strategy = ScriptableObject.CreateInstance<CinematicCameraStrategy>();
        strategy.SetPath(MainSceneCameraController.Instance.OptionPath);
        strategy.OnPathFinished = OnOptionsClicked;

        CameraManager.Instance.SetStrategy(strategy, new List<Transform>());
    }

    private void OnMyClickedWithCamera() {
        HideMainMenuPanelToLeft();
        EffectManager.Instance.StopEffect("Main Camera.HeadLookAround");

        var strategy = ScriptableObject.CreateInstance<CinematicCameraStrategy>();
        strategy.SetPath(MainSceneCameraController.Instance.MyPath);
        strategy.OnPathFinished = OnMyClicked;

        CameraManager.Instance.SetStrategy(strategy, new List<Transform>());
    }

    private void OnMainShopClickedWithCamera() {
        HideMainMenuPanelToLeft();
        EffectManager.Instance.StopEffect("Main Camera.HeadLookAround");

        var strategy = ScriptableObject.CreateInstance<CinematicCameraStrategy>();
        strategy.SetPath(MainSceneCameraController.Instance.ShopPath);
        strategy.OnPathFinished = OnMainShopClicked;

        CameraManager.Instance.SetStrategy(strategy, new List<Transform>());
    }
    
    private void HideMainMenuPanelToLeft()
    {
        mainMenuPanelRect.DOAnchorPosX(-2000f, duration).SetEase(Ease.InOutCubic);
        UIManager.Instance.GetComponentFromPanel<LogoPanelController>(UIPanelType.Logo).Hide();
    }

    public void ShowMainMenuPanelFromRight()
    {
        mainMenuPanelRect.anchoredPosition = new Vector2(-1000f, 0);
        UIManager.Instance.GetComponentFromPanel<LogoPanelController>(UIPanelType.Logo).Show();

        mainMenuPanelRect.DOAnchorPos(Vector2.zero, duration)
            .SetEase(Ease.InOutCubic)
            .OnComplete(() => Debug.Log("Tween 완료: 중앙 도달"));
    }
    
}
