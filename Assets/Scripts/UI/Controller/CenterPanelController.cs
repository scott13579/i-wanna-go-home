using UnityEngine;
using DG.Tweening;

public class CenterPanelController : MonoBehaviour
{
    [SerializeField] private RectTransform panel;
    [SerializeField] private float slideDistance = 500f;
    [SerializeField] private float duration = 0.3f;

    private Vector2 originalPos;
    private bool isOpen = false;

    private void Start()
    {
        originalPos = panel.anchoredPosition;

        // 시작할 때 아래로 숨김
        panel.anchoredPosition = originalPos + Vector2.down * slideDistance;

        // ShopUIManager에 자기 자신 등록
        var manager = FindObjectOfType<ShopUIManager>();
        manager?.RegisterCenterPanel(this);
    }

    public void Toggle()
    {
        if (isOpen)
        {
            // 아래로 사라지기
            panel.DOAnchorPos(originalPos + Vector2.down * slideDistance, duration).SetEase(Ease.InOutCubic);
        }
        else
        {
            // 위로 등장
            panel.DOAnchorPos(originalPos, duration).SetEase(Ease.InOutCubic);
        }

        isOpen = !isOpen;
    }
}