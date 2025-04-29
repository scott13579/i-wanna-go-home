using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using DG.Tweening;

public class MyPanelController : MonoBehaviour
{
    public GameObject myCharPanel;
    public GameObject acquisitionPanel;
    public GameObject enemyPanel;
    public GameObject achievementPanel;
    public GameObject etcPanel;
    
    [SerializeField] private CanvasGroup canvasGroup; // 투명도와 입력처리용
    [SerializeField] private float duration = 0.25f;
    
    [Header("버튼들")]
    public List<Button> menuButtons;

    [Header("색상")]
    private Color selectedButtonColor = new Color32(0x5D, 0x56, 0x6A, 0xFF); // #5D566A
    private Color unselectedButtonColor = Color.white;
    private Color selectedTextColor = Color.white;
    private Color unselectedTextColor = new Color32(0x5D, 0x56, 0x6A, 0xFF); // #5D566A
    
    private bool isOpen = false;


    void OnEnable()
    {
        ShowMyCharPanel();
        HighlightButton(menuButtons[0]); // 디폴트: 첫 번째 버튼 (Sound)
    }

    public void ShowMyCharPanel()
    {
        myCharPanel.SetActive(true);
        acquisitionPanel.SetActive(false);
        enemyPanel.SetActive(false);
        achievementPanel.SetActive(false);
        etcPanel.SetActive(false);
        HighlightButton(menuButtons[0]);
    }

    public void ShowAcquisitionPanel()
    {
        myCharPanel.SetActive(false);
        acquisitionPanel.SetActive(true);
        enemyPanel.SetActive(false);
        achievementPanel.SetActive(false);
        etcPanel.SetActive(false);
        HighlightButton(menuButtons[1]);
    }

    public void ShowEnemyPanel()
    {
        myCharPanel.SetActive(false);
        acquisitionPanel.SetActive(false);
        enemyPanel.SetActive(true);
        achievementPanel.SetActive(false);
        etcPanel.SetActive(false);
        HighlightButton(menuButtons[2]);
    }

    public void ShowAchievementPanel()
    {
        myCharPanel.SetActive(false);
        acquisitionPanel.SetActive(false);
        enemyPanel.SetActive(false);
        achievementPanel.SetActive(true);
        etcPanel.SetActive(false);
        HighlightButton(menuButtons[3]);
    }
    
    public void ShowEtcPanel()
    {
        myCharPanel.SetActive(false);
        acquisitionPanel.SetActive(false);
        enemyPanel.SetActive(false);
        achievementPanel.SetActive(false);
        etcPanel.SetActive(true); 
        HighlightButton(menuButtons[4]);
    }

    
    public void ClosePanel()
    {
        gameObject.SetActive(false);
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
    
    private void Awake()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        gameObject.SetActive(false); // 확실히 꺼두기
    }

    public void Open()
    {
        gameObject.SetActive(true);
        canvasGroup.DOFade(1f, duration);
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        isOpen = true;
    }

    public void Close()
    {
        canvasGroup.DOFade(0f, duration).OnComplete(() =>
        {
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            gameObject.SetActive(false);
        });
        isOpen = false;
    }

    public void Toggle()
    {
        if (isOpen) Close();
        else Open();
    }
}
