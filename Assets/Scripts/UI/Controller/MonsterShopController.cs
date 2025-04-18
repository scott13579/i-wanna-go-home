using UnityEngine;
using DG.Tweening;

public class MonsterShopController : MonoBehaviour
{
    [SerializeField] private RectTransform panel;
    [SerializeField] private float slideOffset = 1200f;
    [SerializeField] private float animationDuration = 0.3f;

    private Vector2 originalPos;
    private bool isOpen = false;

    private void Start()
    {
        originalPos = panel.anchoredPosition;
        panel.anchoredPosition = originalPos + Vector2.right * slideOffset;

        var manager = FindObjectOfType<ShopUIManager>();
        manager?.RegisterMonsterShop(this);
    }

    public void Toggle()
    {
        var targetPos = isOpen ? originalPos + Vector2.right * slideOffset : originalPos;
        panel.DOAnchorPos(targetPos, animationDuration).SetEase(Ease.InOutCubic);
        isOpen = !isOpen;
    }
}