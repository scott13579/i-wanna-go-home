using UnityEngine;
using DG.Tweening;

public class CloudFloat : MonoBehaviour
{
    public float floatAmount = 20f;   // 위아래 이동 범위 (픽셀 단위)
    public float floatDuration = 2f;  // 왕복 시간

    void Start()
    {
        // 시작 위치에서 Y축으로 floatAmount 만큼 위아래 반복 이동
        transform.DOLocalMoveY(transform.localPosition.y + floatAmount, floatDuration)
            .SetLoops(-1, LoopType.Yoyo)     // 무한 반복, 왕복 모드
            .SetEase(Ease.InOutSine);        // 부드러운 곡선 움직임
    }
}