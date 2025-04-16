// using UnityEngine;
// using DG.Tweening;
//
// public class ShopUIController : MonoBehaviour
// {
//     [Header("패널")]
//     [SerializeField] private RectTransform itemShopPanel;
//     [SerializeField] private RectTransform monsterShopPanel;
//
//     [Header("이동값")]
//     [SerializeField] private float slideOffset = 1250f; // 움직일 거리
//     [SerializeField] private float animationDuration = 0.3f;
//
//     private bool isItemShopOpen = false;
//     private bool isMonsterShopOpen = false;
//
//     private Vector2 itemShopOriginalPos;
//     private Vector2 monsterShopOriginalPos;
//
//     private void Start()
//     {
//         itemShopOriginalPos = itemShopPanel.anchoredPosition;
//         monsterShopOriginalPos = monsterShopPanel.anchoredPosition;
//
//         // 시작 시 닫힌 위치로 이동
//         itemShopPanel.anchoredPosition = itemShopOriginalPos + Vector2.left * slideOffset;
//         monsterShopPanel.anchoredPosition = monsterShopOriginalPos + Vector2.right * slideOffset;
//     }
//
//     public void OnClickItemShopOpenCloseButton()
//     {
//         if (isItemShopOpen)
//         {
//             itemShopPanel.DOAnchorPos(itemShopOriginalPos + Vector2.left * slideOffset, animationDuration).SetEase(Ease.InOutCubic);
//         }
//         else
//         {
//             itemShopPanel.DOAnchorPos(itemShopOriginalPos, animationDuration).SetEase(Ease.InOutCubic);
//         }
//
//         isItemShopOpen = !isItemShopOpen;
//     }
//
//     public void OnClickMonsterShopOpenCloseButton()
//     {
//         if (isMonsterShopOpen)
//         {
//             monsterShopPanel.DOAnchorPos(monsterShopOriginalPos + Vector2.right * slideOffset, animationDuration).SetEase(Ease.InOutCubic);
//         }
//         else
//         {
//             monsterShopPanel.DOAnchorPos(monsterShopOriginalPos, animationDuration).SetEase(Ease.InOutCubic);
//         }
//
//         isMonsterShopOpen = !isMonsterShopOpen;
//     }
// }