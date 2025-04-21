using UnityEngine;
using DG.Tweening;

public class AdditionalInfoController : MonoBehaviour
{
    
    // 1. Controller라는 이름 삭제 -> Interface로 변경
    // 2. Panel 상속 -> Interface로 상속하는 구조
    // 3. Animation등의 기능을 포함할시 Interface로 상속
    // example: Addi...troller -> AdditionalInfoPanel : MonoBehaviour, IUIController, IUIPanel, IAnimation
    // 4. Animation 기능에 대해서 -> 전략 패턴 Strategy 고려 - 애니메이션 방식 변경: 
    //  - 창이 나올때는 슬라이드, 닫을때는 페이드 아웃 기능 구현 가능. - 급한건 X "고려사항"
    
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