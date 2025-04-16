using DG.Tweening;
using UnityEngine;

public class StatusPanelController : MonoBehaviour
{
    [Header("Panel Slide")]
    [SerializeField] private RectTransform panel;         // 패널의 RectTransform
    [SerializeField] private float panelSlideDistance = 460f;  // 왼쪽으로 이동할 거리
    [SerializeField] private float panelSlideduration = 0.3f;
    
    [Header("Info Panel Slide")]
    [SerializeField] private RectTransform basicStatsPanel;
    [SerializeField] private RectTransform detailStatsPanel;
    [SerializeField] private CanvasGroup basicCanvasGroup;
    [SerializeField] private CanvasGroup detailCanvasGroup;
    [SerializeField] private float infoPanelSlideDistance = 450f;
    [SerializeField] private float infoPanelSlideDuration = 0.3f;
    

    private Vector2 originalPos;
    private bool isOpen = false;

    private bool showingBasic = true;

    private void Start()
    {
        originalPos = panel.anchoredPosition;
        var manager = FindObjectOfType<ShopUIManager>();
        manager?.RegisterStatusPanel(this);
        // 시작 시 왼쪽으로 숨기기
        panel.anchoredPosition = originalPos + Vector2.left * panelSlideDistance;
        
        
        basicStatsPanel.anchoredPosition = Vector2.zero;
        detailStatsPanel.anchoredPosition = new Vector2(infoPanelSlideDistance, 0);

        basicCanvasGroup.alpha = 1f;
        detailCanvasGroup.alpha = 0f;

        basicCanvasGroup.interactable = true;
        detailCanvasGroup.interactable = false;

        detailStatsPanel.gameObject.SetActive(true); // 미리 켜두자 (슬라이드용)
    }

    public void ShowDetailStats()
    {
        if (!showingBasic) return;

        // Detail 활성화 및 준비
        detailStatsPanel.gameObject.SetActive(true);
        detailStatsPanel.anchoredPosition = new Vector2(infoPanelSlideDistance, 0);
        detailCanvasGroup.alpha = 0f;

        // Basic → 왼쪽으로 이동 + 페이드 아웃
        basicStatsPanel.DOAnchorPos(new Vector2(-infoPanelSlideDistance, 0), infoPanelSlideDuration).SetEase(Ease.InOutCubic);
        basicCanvasGroup.DOFade(0f, infoPanelSlideDuration);

        // Detail → 중앙으로 이동 + 페이드 인
        detailStatsPanel.DOAnchorPos(Vector2.zero, infoPanelSlideDuration).SetEase(Ease.InOutCubic);
        detailCanvasGroup.DOFade(1f, infoPanelSlideDuration);

        // 상호작용 제어
        basicCanvasGroup.interactable = false;
        detailCanvasGroup.interactable = true;

        showingBasic = false;
    }

    public void ShowBasicStats()
    {
        if (showingBasic) return;

        // Basic 다시 오른쪽으로 준비
        basicStatsPanel.anchoredPosition = new Vector2(-infoPanelSlideDistance, 0);
        basicStatsPanel.gameObject.SetActive(true);
        basicCanvasGroup.alpha = 0f;

        // Detail → 오른쪽으로 나감 + 페이드 아웃
        detailStatsPanel.DOAnchorPos(new Vector2(infoPanelSlideDistance, 0), infoPanelSlideDuration).SetEase(Ease.InOutCubic);
        detailCanvasGroup.DOFade(0f, infoPanelSlideDuration);

        // Basic → 중앙으로 들어옴 + 페이드 인
        basicStatsPanel.DOAnchorPos(Vector2.zero, infoPanelSlideDuration).SetEase(Ease.InOutCubic);
        basicCanvasGroup.DOFade(1f, infoPanelSlideDuration);

        // 상호작용 제어
        detailCanvasGroup.interactable = false;
        basicCanvasGroup.interactable = true;

        showingBasic = true;
    }
    
    public void Toggle()
    {
        if (isOpen)
        {
            // 왼쪽으로 슬라이드 아웃
            panel.DOAnchorPos(originalPos + Vector2.left * panelSlideDistance, panelSlideduration).SetEase(Ease.InOutCubic);
        }
        else
        {
            // 원래 자리로 슬라이드 인
            panel.DOAnchorPos(originalPos, panelSlideduration).SetEase(Ease.InOutCubic);
        }

        isOpen = !isOpen;
    }
}
