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



    private void Start() {
        optionsPanelRect = UIManager.Instance.GetComponentFromPanel<RectTransform>(UIPanelType.OptionsPanel);
        if (optionsPanelRect == null) {
            Debug.LogError("UIManager에서 OptionsPanel을 찾을 수 없습니다.");
            return;
        }

        optionsPanel = optionsPanelRect.GetComponent<PopupPanelController>();
        if (optionsPanel == null) {
            Debug.LogWarning("OptionsPanel에 PopupPanelController가 없습니다.");
        }

        myPanelRect = UIManager.Instance.GetComponentFromPanel<RectTransform>(UIPanelType.MyPanel);
        if (myPanelRect == null) {
            Debug.LogError("UIManager에서 MyPanel을 찾을 수 없습니다.");
            return;
        }

        myPanel = myPanelRect.GetComponent<PopupPanelController>();
        if (myPanel == null) {
            Debug.LogWarning("MyPanel에 PopupPanelController가 없습니다.");
            return;
        }

        mainShopPanelRect = UIManager.Instance.GetComponentFromPanel<RectTransform>(UIPanelType.MainShopPanel);
        if (mainShopPanelRect == null) {
            Debug.LogWarning("UIManager에서 MainShopPanel을 찾을 수 없습니다.");
            return;
        }

        mainShopPanel = mainShopPanelRect.GetComponent<PopupPanelController>();
        if (mainShopPanel == null) {
            Debug.LogWarning("MainShopPanel에 PopupPanelController가 없습니다.");
            return;
        }
        
        gameStartPanelRect = UIManager.Instance.GetComponentFromPanel<RectTransform>(UIPanelType.GameStartPanel);
        if (gameStartPanel == null)
        {
            Debug.LogWarning("UIManager에서 GameStartPanel을 찾을 수 없습니다.");
            return;
        }
        
        gameStartPanel = gameStartPanelRect.GetComponent<PopupPanelController>();
        if (gameStartPanel == null)
        {
            Debug.LogWarning("GameStartPanel에 PopupPanelController가 없습니다.");
            return;
        }


        // 버튼 리스너 등록
        gameStartButton.onClick.AddListener(OnGameStartClickedWithCamera);
        optionsButton.onClick.AddListener(OnOptionsClickedWithCamera);
        backButton.onClick.AddListener(OnClickBackButton);
        myButton.onClick.AddListener(OnMyClickedWithCamera);
        mainShopButton.onClick.AddListener(OnMainShopClickedWithCamera);

        Debug.Log("OptionsPanel 정상 연결됨");
    }

    private void OnClickBackButton() {
        SceneTransitionData.NextScene = "Main Scene";
        SceneManager.LoadScene("Loading Scene");
    }

    private void OnNewGameClicked() {
        if (gameStartPanel == null) {
            Debug.LogWarning("gameStartPanel이 null입니다.");
            return;
        }

        gameStartPanel.gameObject.SetActive(true); // 애니메이션은 OnEnable에서 실행
    }
    

    private void OnOptionsClicked() {
        if (optionsPanel == null) {
            Debug.LogWarning("optionsPanel이 null입니다.");
            return;
        }

        optionsPanel.gameObject.SetActive(true); // 애니메이션은 OnEnable에서 실행
    }

    private void OnMyClicked() {
        if (myPanel == null) {
            Debug.LogWarning("myPanel이 null입니다.");
            return;
        }

        myPanel.gameObject.SetActive(true); // 애니메이션은 OnEnable에서 실행
    }

    private void OnMainShopClicked() {
        if (mainShopPanel == null) {
            Debug.LogWarning("mainShopPanel이 null입니다.");
            return;
        }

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
    
}
