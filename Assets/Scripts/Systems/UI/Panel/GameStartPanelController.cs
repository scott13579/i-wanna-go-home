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
        SceneTransitionData.NextScene = "Char Select Scene";
        SceneManager.LoadScene("Loading Scene");
    }

    private void OnContinueClicked() {
        SceneTransitionData.NextScene = "Char Select Scene";
        SceneManager.LoadScene("Loading Scene");
    }

    private void OnBackClicked()
    {
        gameObject.SetActive(false);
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
