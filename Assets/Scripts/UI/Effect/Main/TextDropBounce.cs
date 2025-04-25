using TMPro;
using UnityEngine;
using DG.Tweening;

public class TextDropBounce : MonoBehaviour
{
    [SerializeField] private RectTransform textRectTransform;
    public float dropDuration = 0.6f;
    public float bounceDistance = 30f;
    public float bounceDuration = 0.2f;

    private Vector2 originalPos;

    void Start()
    {
        // 현재 위치 저장
        originalPos = textRectTransform.anchoredPosition;

        // 시작 위치: 화면 밖 위쪽으로 이동
        Vector2 startPos = originalPos + new Vector2(0, 1000f); // or Screen.height
        textRectTransform.anchoredPosition = startPos;

        // DOTween 시퀀스
        Sequence seq = DOTween.Sequence();

        // 1단계: 내려오기
        seq.Append(textRectTransform.DOAnchorPos(originalPos, dropDuration).SetEase(Ease.OutCubic));

        // 2단계: 위로 튕기기
        seq.Append(textRectTransform.DOAnchorPos(originalPos + new Vector2(0, bounceDistance), bounceDuration).SetEase(Ease.OutQuad));

        // 3단계: 다시 제자리
        seq.Append(textRectTransform.DOAnchorPos(originalPos, bounceDuration).SetEase(Ease.InQuad));
    }
}