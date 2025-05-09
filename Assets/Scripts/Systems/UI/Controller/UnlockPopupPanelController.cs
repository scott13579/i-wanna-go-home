using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class UnlockPopupPanelController : MonoBehaviour
{
    [SerializeField] private CanvasGroup backgroundGroup;     // UnlockPopupPanel
    [SerializeField] private RectTransform popupTransform;    // Popup
    [SerializeField] private TMP_Text messageText;            // Text (TMP)
    [SerializeField] private Button closeButton;              // 🔺 닫기 버튼

    [Header("Animation")]
    [SerializeField] private float fadeDuration = 0.25f;
    [SerializeField] private float popupScaleDuration = 0.3f;
    [SerializeField] private float popupOvershoot = 1.2f;

    private void Awake()
    {
        backgroundGroup.alpha = 0;
        backgroundGroup.interactable = false;
        backgroundGroup.blocksRaycasts = false;

        popupTransform.localScale = Vector3.zero;

        if (closeButton != null)
            closeButton.onClick.AddListener(Close);
    }

    private void OnEnable()
    {
        PlayOpenAnimation();
    }

    public void SetMessage(string message)
    {
        messageText.text = message;
    }

    public void Close()
    {
        PlayCloseAnimation();
    }

    private void PlayOpenAnimation()
    {
        backgroundGroup.DOFade(1f, fadeDuration).OnStart(() =>
        {
            backgroundGroup.interactable = true;
            backgroundGroup.blocksRaycasts = true;
        });

        popupTransform.localScale = Vector3.zero;
        popupTransform.DOScale(Vector3.one, popupScaleDuration)
            .SetEase(Ease.OutBack, popupOvershoot);
    }

    private void PlayCloseAnimation()
    {
        popupTransform.DOScale(Vector3.zero, popupScaleDuration)
            .SetEase(Ease.InBack, popupOvershoot)
            .OnComplete(() =>
            {
                backgroundGroup.DOFade(0f, fadeDuration).OnComplete(() =>
                {
                    backgroundGroup.interactable = false;
                    backgroundGroup.blocksRaycasts = false;
                    gameObject.SetActive(false);
                });
            });
    }
}
