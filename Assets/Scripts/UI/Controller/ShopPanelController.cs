using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopPanelController : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup; // 투명도와 입력처리용
    [SerializeField] private float duration = 0.25f;

    private bool isOpen = false;

    ShopManager shopManager;
    [SerializeField] Button nextStageButton;

    // 상점 매니저에서 로드된 SO들을 출력해주는 함수
    [Header("정적 데이터")]
    [SerializeField] Image[] itemCell_ImageArray;
    [SerializeField] Image[] enemyCell_ImageArray;

    [Header("동적 데이터")]
    [SerializeField] Image cell2;

    private void Awake()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        gameObject.SetActive(false); // 확실히 꺼두기
    }

    public int GetItemCellLength()
    {
        return itemCell_ImageArray.Length; 
    }

    public int GetEnemyCellLength()
    {
        return enemyCell_ImageArray.Length;
    }

    public void Init(ShopManager shopManager)
    {
        this.shopManager = shopManager;
        nextStageButton.onClick.RemoveAllListeners();
        nextStageButton.onClick.AddListener(() => shopManager.ShopClose());

        for(int i=0; i< itemCell_ImageArray.Length; i++)
        {
            switch (shopManager.selectedShowItemsList[i].sourceType)
            {
                case ShopManager.SourceType.Item:
                    Debug.Log($"상단 패널 {i}번 목록 아이템 ID: {shopManager.GetShowItemData(shopManager.selectedShowItemsList[i].index).ID}");
                    break;

                case ShopManager.SourceType.Weapon:
                    Debug.Log($"상단 패널 {i}번 목록 무기 ID: {shopManager.GetShowWeaponData(shopManager.selectedShowItemsList[i].index).ID}");
                    break;

                case ShopManager.SourceType.Enemy:
                    Debug.Log($"적 패널 {i}번 목록 적 ID: {shopManager.GetShowEnemyData(shopManager.selectedShowEnemysList[i].index).ID}");
                    break;
            }         
        }
        

    }

    public void Open()
    {
        gameObject.SetActive(true);
        canvasGroup.DOFade(1f, duration);
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        isOpen = true;
    }

    public void Close()
    {
        canvasGroup.DOFade(0f, duration).OnComplete(() =>
        {
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            gameObject.SetActive(false);
        });
        isOpen = false;
    }

    public void Toggle()
    {
        if (isOpen) Close();
        else Open();
    }
}
