using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class GameStartPanelController : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button backButton;
    

    private void Start()
    {
        newGameButton.onClick.AddListener(OnNewGameClicked);
        continueButton.onClick.AddListener(OnContinueClicked);
        backButton.onClick.AddListener(OnBackClicked);
    }
    
    private void OnNewGameClicked() {
        SceneLoader.Instance.LoadScene("Char Select Scene");
    }

    private void OnContinueClicked() {
        SceneLoader.Instance.LoadScene("Char Select Scene");
    }

    private void OnBackClicked()
    {
        // gameObject.SetActive(false);
        // 카메라 경로 지정: 현재는 이렇게 쓰지만 나중에 개선 여지 있음
        var strategy = ScriptableObject.CreateInstance<CinematicCameraStrategy>();
        strategy.SetPath(new List<Transform>(){MainSceneCameraController.Instance.InitPosition});
        strategy.OnPathFinished = OnNewGameClicked;
        CameraManager.Instance.SetStrategy(strategy, new List<Transform>());
        
        // 고개 움직이는 애니메이션 
        EffectManager.Instance.PlayEffect("Main Camera.HeadLookAround");
        
        MainSceneCameraController.Instance.MoveToInitialCameraPosition();
        var mainMenu = FindObjectOfType<MainMenuButtonsController>();
        if (mainMenu != null)
        {
            mainMenu.ShowMainMenuPanelFromRight();
        }
        else
        {
            Debug.LogWarning("MainMenuButtonsController를 찾지 못했습니다.");
        }
    }
    
}
