using System;
using DG.Tweening;
using UnityEngine;

namespace Systems.UI.Controller
{
    public class LogoPanelController : MonoBehaviour
    {
        private RectTransform rectTransform;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
        }

        public void Hide()
        {
            // 오른쪽 바깥으로 밀어냄 (앵커 기준)
            rectTransform.DOAnchorPosX(500f, .3f).SetEase(Ease.InOutCubic);
        }

        public void Show()
        {
            // 화면에 약간 들어오게끔 오른쪽 벽에서 살짝 왼쪽으로 (-100f)
            rectTransform.DOAnchorPosX(0, .3f).SetEase(Ease.OutBack);
        }
    }
}