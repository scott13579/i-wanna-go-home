using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using DG.Tweening;

public class OptionsPanelController : MonoBehaviour
{
    public GameObject soundPanel;
    public GameObject videoPanel;
    public GameObject gameplayPanel;
    public GameObject accessibilityPanel;

    [Header("버튼들")]
    public List<Button> menuButtons;

    [Header("색상")]
    private Color selectedButtonColor = new Color32(0x5D, 0x56, 0x6A, 0xFF); // #5D566A
    private Color unselectedButtonColor = Color.white;
    private Color selectedTextColor = Color.white;
    private Color unselectedTextColor = new Color32(0x5D, 0x56, 0x6A, 0xFF); // #5D566A


    void OnEnable()
    {
        ShowSoundPanel();
        HighlightButton(menuButtons[0]); // 디폴트: 첫 번째 버튼 (Sound)
    }

    public void ShowSoundPanel()
    {
        soundPanel.SetActive(true);
        videoPanel.SetActive(false);
        gameplayPanel.SetActive(false);
        accessibilityPanel.SetActive(false);
        HighlightButton(menuButtons[0]);
    }

    public void ShowVideoPanel()
    {
        soundPanel.SetActive(false);
        videoPanel.SetActive(true);
        gameplayPanel.SetActive(false);
        accessibilityPanel.SetActive(false);
        HighlightButton(menuButtons[1]);
    }

    public void ShowGameplayPanel()
    {
        soundPanel.SetActive(false);
        videoPanel.SetActive(false);
        gameplayPanel.SetActive(true);
        accessibilityPanel.SetActive(false);
        HighlightButton(menuButtons[2]);
    }

    public void ShowAccessibilityPanel()
    {
        soundPanel.SetActive(false);
        videoPanel.SetActive(false);
        gameplayPanel.SetActive(false);
        accessibilityPanel.SetActive(true);
        HighlightButton(menuButtons[3]);
    }
    
    public void ClosePanel()
    {
        HighlightButton(menuButtons[4]);

        string currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;

        if (currentScene == "Main Scene")
        {
            // 메인 씬 전용 연출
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

            EffectManager.Instance.PlayEffect("Main Camera.HeadLookAround");
        }
        else
        {
            // EndScene 같은 경우: 그냥 자신 비활성화만
            gameObject.SetActive(false);
        }
    }


    private void HighlightButton(Button selectedBtn)
    {
        foreach (var btn in menuButtons)
        {
            var image = btn.GetComponent<Image>();
            var text = btn.GetComponentInChildren<TextMeshProUGUI>();

            if (btn == selectedBtn)
            {
                image.color = selectedButtonColor;
                text.color = selectedTextColor;
            }
            else
            {
                image.color = unselectedButtonColor;
                text.color = unselectedTextColor;
            }
        }
    }
}
