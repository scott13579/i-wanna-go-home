using UnityEngine;
using DG.Tweening;

public class SynergyPanelController : MonoBehaviour
{
    [SerializeField] private RectTransform panel;
    [SerializeField] private float slideDistance = 600f;
    [SerializeField] private float duration = 0.3f;

    private Vector2 originalPos;
    private bool isOpen = false;

    private void Start()
    {
        originalPos = panel.anchoredPosition;
        panel.anchoredPosition = originalPos + Vector2.right * slideDistance;

        FindObjectOfType<ShopUIManager>()?.RegisterSynergyPanel(this);
    }

    public void Toggle()
    {
        var target = isOpen ? originalPos + Vector2.right * slideDistance : originalPos;
        panel.DOAnchorPos(target, duration).SetEase(Ease.InOutCubic);
        isOpen = !isOpen;
    }
}