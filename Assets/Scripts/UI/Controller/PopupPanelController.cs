using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class PopupPanelController : MonoBehaviour
{
    [SerializeField] private float slideDistance = 2000f;
    [SerializeField] private float duration = 0.3f;

    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }
    
    public void ClosePopup()
    {
        rectTransform.DOAnchorPos(new Vector2(0, -slideDistance), duration)
            .SetEase(Ease.InBack, overshoot: 1.0f); // 퇴장 시 튕김 적게
    }
}