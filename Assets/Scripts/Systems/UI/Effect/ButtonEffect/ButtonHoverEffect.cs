using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

public class ButtonHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private RectTransform rectTransform;
    private Vector2 originalPos;
    private Vector3 originalScale;
    private Tween moveTween, scaleTween;

    [SerializeField] private float hoverOffsetX = 20f;
    [SerializeField] private float scaleAmount = 1.05f;
    [SerializeField] private float duration = 0.15f;

    private bool initialized = false;

    private void Init()
    {
        if (initialized) return;

        rectTransform = GetComponent<RectTransform>();
        originalPos = rectTransform.anchoredPosition;
        originalScale = rectTransform.localScale;

        initialized = true;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Init(); // 안전하게 최초 1회만 위치 기억

        moveTween?.Kill();
        scaleTween?.Kill();

        moveTween = rectTransform.DOAnchorPosX(originalPos.x + hoverOffsetX, duration).SetEase(Ease.OutCubic);
        scaleTween = rectTransform.DOScale(originalScale * scaleAmount, duration).SetEase(Ease.OutBack);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Init(); // 재확인

        moveTween?.Kill();
        scaleTween?.Kill();

        moveTween = rectTransform.DOAnchorPosX(originalPos.x, duration).SetEase(Ease.OutCubic);
        scaleTween = rectTransform.DOScale(originalScale, duration).SetEase(Ease.OutBack);
    }
}