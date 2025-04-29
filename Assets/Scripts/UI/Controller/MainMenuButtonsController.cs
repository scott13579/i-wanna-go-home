using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;

public class MainMenuButtonsController : MonoBehaviour {
    [Header("Buttons")]
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button continueButton;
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
        if (myPanelRect == null)
        {
            Debug.LogError("UIManager에서 MyPanel을 찾을 수 없습니다.");
            return;
        }
        
        myPanel = myPanelRect.GetComponent<PopupPanelController>();
        if (myPanel == null)
        {
            Debug.LogWarning("MyPanel에 PopupPanelController가 없습니다.");
            return;
        }
        
        mainShopPanelRect = UIManager.Instance.GetComponentFromPanel<RectTransform>(UIPanelType.MainShopPanel);
        if (mainShopPanelRect == null)
        {
            Debug.LogWarning("UIManager에서 MainShopPanel을 찾을 수 없습니다.");
            return;
        }
        
        mainShopPanel = mainShopPanelRect.GetComponent<PopupPanelController>();
        if (mainShopPanel == null)
        {
            Debug.LogWarning("MainShopPanel에 PopupPanelController가 없습니다.");
            return;
        }
        

        // 버튼 리스너 등록
        newGameButton.onClick.AddListener(OnNewGameClickedWithCamera);
        continueButton.onClick.AddListener(OnContinueClickedWithCamera);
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
        SceneTransitionData.NextScene = "Char Select Scene";
        SceneManager.LoadScene("Loading Scene");
    }

    private void OnContinueClicked() {
        SceneTransitionData.NextScene = "Char Select Scene";
        SceneManager.LoadScene("Loading Scene");
    }

    private void OnOptionsClicked() {
        if (optionsPanel == null) {
            Debug.LogWarning("optionsPanel이 null입니다.");
            return;
        }

        optionsPanel.gameObject.SetActive(true); // 애니메이션은 OnEnable에서 실행
    }

    private void OnMyClicked()
    {
        if (myPanel == null)
        {
            Debug.LogWarning("myPanel이 null입니다.");
            return;
        }

        myPanel.gameObject.SetActive(true); // 애니메이션은 OnEnable에서 실행
    }

    private void OnMainShopClicked()
    {
        if (mainShopPanel == null)
        {
            Debug.LogWarning("mainShopPanel이 null입니다.");
            return;
        }
        
        mainShopPanel.gameObject.SetActive(true);
    }
    
    
    // 카메라이동 후 이벤트 호출
    private void OnNewGameClickedWithCamera() {
        MainSceneCameraController.Instance.ChangeStrategygameStartPath();

        // PlayCameraPathOrImmediately(OnNewGameClicked, MainSceneCameraController.Instance?.GameStartPathList);
    }

    private void OnContinueClickedWithCamera() {
        MainSceneCameraController.Instance.ChangeStrategygameStartPath();

        // PlayCameraPathOrImmediately(OnContinueClicked, CameraProductionController.Instance?.GameStartPathList);
    }

    private void OnOptionsClickedWithCamera() {
        MainSceneCameraController.Instance.ChangeStrategySettingPath();
        // PlayCameraPathOrImmediately(OnOptionsClicked, CameraProductionController.Instance?.SettingPathList);
    
    private void OnMyClickedWithCamera()
    {
        PlayCameraPathOrImmediately(OnMyClicked, CameraProductionController.Instance?.SettingPathList);
    }

    private void OnMainShopClickedWithCamera()
    {
        PlayCameraPathOrImmediately(OnMainShopClicked, CameraProductionController.Instance?.SettingPathList);
    }
    
    
    
    private void PlayCameraPathOrImmediately(System.Action callback, List<Transform> pathList)
    {
        CameraProductionController cameraController = FindObjectOfType<CameraProductionController>();
        if (cameraController != null && pathList != null && pathList.Count > 0)
        {
            // 경로가 있다면 카메라 이동 후 콜백 호출
            cameraController.OnPathFinished -= callback;
            cameraController.OnPathFinished += callback;

            cameraController.PlayPath(pathList);
        }
        else
        {
            // 경로가 없으면 즉시 콜백 호출
            Debug.Log("경로가 없어서 카메라 이동 없이 바로 콜백 실행");
            callback?.Invoke();
        }
    }



    // private void PlayCameraPathOrImmediately(System.Action callback, List<Transform> pathList)
    // {
    //     CameraProductionController cameraController = FindObjectOfType<CameraProductionController>();
    //     if (cameraController != null && pathList != null && pathList.Count > 0)
    //     {
    //         // 경로가 있다면 카메라 이동 후 콜백 호출
    //         cameraController.OnPathFinished -= callback;
    //         cameraController.OnPathFinished += callback;
    //
    //         cameraController.PlayPath(pathList);
    //     }
    //     else
    //     {
    //         // 경로가 없으면 즉시 콜백 호출
    //         Debug.Log("경로가 없어서 카메라 이동 없이 바로 콜백 실행");
    //         callback?.Invoke();
    //     }
    // }





}
