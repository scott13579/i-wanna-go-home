using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class ButtonBlink : MonoBehaviour
{
    public Graphic targetGraphic; // Button, Image, Text 등 모두 가능
    public float fadeDuration = 0.5f;

    void Start()
    {
        // 알파값을 서서히 0 → 1 반복
        targetGraphic.DOFade(0f, fadeDuration)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine); // 스무스한 느낌
    }
}