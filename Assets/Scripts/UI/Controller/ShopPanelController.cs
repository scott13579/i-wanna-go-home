using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ShopPanelController : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup; // 투명도와 입력처리용
    [SerializeField] private float duration = 0.25f;

    private bool isOpen = false;

    ShopManager shopManager;
    [SerializeField] Button nextStageButton;


    [Header("정적 데이터")]
    [SerializeField] Image cell;

    [Header("동적 데이터")]
    [SerializeField] Image cell2;

    private void Awake()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        gameObject.SetActive(false); // 확실히 꺼두기
    }

    public void Init(ShopManager shopManager)
    {
        this.shopManager = shopManager;
        nextStageButton.onClick.RemoveAllListeners();
        nextStageButton.onClick.AddListener(() => shopManager.ShopClose());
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
