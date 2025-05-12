using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class PopupPanelController : MonoBehaviour
{
    [SerializeField] private float scaleDuration = 0.25f;
    [SerializeField] private float easeOvershoot = 1.2f;

    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    private void OnEnable() => OpenPopup();

    private void OpenPopup()
    {
        // 초기 위치 및 크기 설정
        rectTransform.localScale = Vector3.zero;
        rectTransform.anchoredPosition = Vector2.zero;

        // 팝업 등장 애니메이션
        rectTransform.DOScale(Vector3.one, scaleDuration)
            .SetEase(Ease.OutBack, easeOvershoot);
    }

    private void ClosePopup()
    {
        // 팝업 퇴장 애니메이션
        rectTransform.DOScale(Vector3.zero, scaleDuration)
            .SetEase(Ease.InBack, easeOvershoot)
            .OnComplete(() => gameObject.SetActive(false));
    }
}