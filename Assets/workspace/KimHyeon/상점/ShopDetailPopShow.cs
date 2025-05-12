using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShopDetailPopShow : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    ShopPanelController shopPanelController;

    public enum DetailType { ShopTop, ShopDown, WeaponInventory, ItemInventory, EnemyInventory, EnemyPlaced } // 참조 위치 판단용

    // 팝업 타입을 위한 변수
    [SerializeField] ShopManager.SourceType sourceType;
    [SerializeField] DetailType detailType; 

    [SerializeField] int index; // 정보 접근을 위한 인덱스 저장


   

    public void Init(ShopPanelController shopPanelController, int index)
    {
        this.shopPanelController = shopPanelController;
        this.index = index;
    }

    public void Init(ShopPanelController shopPanelController, int index, DetailType detailType, ShopManager.SourceType sourceType)
    {
        this.shopPanelController = shopPanelController;
        this.detailType = detailType;
        this.sourceType = sourceType;
        this.index = index;
    }

    public void IndexFix(int index)
    {
        this.index = index;
    }


    // 드래그셀은 sourceType 타입에 따라 상세팝업 바로 보이기
    // 판매셀은 판매ID를 비교해서 무기인지 아이템인지 구분


    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log($"팝업 타입: {detailType}, 내용 타입: {sourceType}, 인덱스: {index}");
        shopPanelController.DetailPopShow(detailType, sourceType, index);

        //if (hoverCoroutine != null)
        //    StopCoroutine(hoverCoroutine);

        //hoverCoroutine = StartCoroutine(DelayedShowPopup());
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if(!shopPanelController.GetStayDetailPopStay()) // 클릭 안한 상태
        {
            shopPanelController.DetailPopHide();
        }
      
        //if (hoverCoroutine != null)
        //    StopCoroutine(hoverCoroutine);

        //shopPanelController.PopUpActive(false);
        //shopPanelController.StopCheckMouseExit();
        //shopPanelController.StartCheckMouseExit(thisRect);


    }

    public void OnPointerClick(PointerEventData eventData) // 판매를 위한 셀 클릭
    {
        if(detailType == DetailType.WeaponInventory || detailType == DetailType.EnemyInventory || detailType == DetailType.EnemyPlaced)
        {
            shopPanelController.SetDetailPopStayClick(true);
            shopPanelController.SetAutoHideActive(false);
        }
  
    }



    // 팝업 클릭을 위해
    //RectTransform popupRect;
    //RectTransform thisRect; // 현재 셀의 RectTransform


    //Coroutine hoverCoroutine;



    //void Awake()
    //{
    //    thisRect = GetComponent<RectTransform>();
    //}

    //public void SetPopRectTransform(RectTransform rectTransform)
    //{
    //    popupRect = rectTransform;
    //}

    //IEnumerator DelayedShowPopup()
    //{
    //    yield return new WaitForSeconds(0.2f);

    //    Debug.Log($"팝업 타입: {detailType}, 내용 타입: {sourceType}, 인덱스: {index}");
    //    shopPanelController.DetailPopShow(detailType, sourceType, index);
    //    //if (RectTransformUtility.RectangleContainsScreenPoint(thisRect, Input.mousePosition))
    //    //{
    //    //    //shopPanelController.PopUpActive(true);
    //    //    Debug.Log($"팝업 타입: {detailType}, 내용 타입: {sourceType}, 인덱스: {index}");
    //    //    popupRect = shopPanelController.DetailPopShow(detailType, sourceType, index);
    //    //}

    //    hoverCoroutine = null;
    //}
}
