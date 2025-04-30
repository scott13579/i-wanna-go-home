using DG.Tweening;
using UnityEngine;

public class MainPanelController : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;      // MainPanel용
    [SerializeField] private Transform panelTransform;     // MainPanel용

    private GameObject mainMenuPanelObject;
    private RectTransform mainMenuTransform;

    private bool isTransitioning = false;

    private void Start()
    {
        mainMenuTransform = UIManager.Instance.GetComponentFromPanel<RectTransform>(UIPanelType.MainMenuPanel);

        if (mainMenuTransform == null)
        {
            Debug.LogError("UIManager에서 MainMenuPanel을 찾지 못했습니다.");
            return;
        }

        mainMenuPanelObject = mainMenuTransform.gameObject;
        mainMenuPanelObject.SetActive(false); // 시작 시 비활성화
    }

    private void Update()
    {
        if (isTransitioning) return;
        if (mainMenuPanelObject.activeSelf) return; // 이미 켜져 있으면 무시
        
        if (!isTransitioning && (Input.anyKeyDown || Input.GetMouseButtonDown(0) || Input.touchCount > 0))
        {
            Debug.Log("UI 애니메이션 시작");

            isTransitioning = true;

            // MainPanel 확대 + 페이드 아웃
            Sequence seq = DOTween.Sequence();
            seq.Join(panelTransform.DOScale(1.2f, 1.0f).SetEase(Ease.InOutSine));
            seq.Join(canvasGroup.DOFade(0f, 1.0f).SetEase(Ease.InOutSine));
            seq.OnComplete(() =>
            {
                panelTransform.gameObject.SetActive(false);

                // MainMenuPanel 활성화 및 확대 애니메이션
                mainMenuPanelObject.SetActive(true);
                mainMenuTransform.localScale = Vector3.zero;

                mainMenuTransform.DOScale(Vector3.one, 0.5f)
                    .SetEase(Ease.OutBack, 1.2f);
            });
        }
    }

}