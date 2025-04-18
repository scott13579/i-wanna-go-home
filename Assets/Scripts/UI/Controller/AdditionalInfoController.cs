using UnityEngine;
using DG.Tweening;

public class AdditionalInfoController : MonoBehaviour
{
    [SerializeField] private RectTransform panel;
    [SerializeField] private float slideDistance = 500f;
    [SerializeField] private float duration = 0.3f;

    private Vector2 originalPos;
    private bool isOpen = false;

    private void Start()
    {
        originalPos = panel.anchoredPosition;
        panel.anchoredPosition = originalPos + Vector2.up * slideDistance;

        FindObjectOfType<ShopUIManager>()?.RegisterAdditionalInfoPanel(this);
    }

    public void Toggle()
    {
        var target = isOpen ? originalPos + Vector2.up * slideDistance : originalPos;
        panel.DOAnchorPos(target, duration).SetEase(Ease.InOutCubic);
        isOpen = !isOpen;
    }
}