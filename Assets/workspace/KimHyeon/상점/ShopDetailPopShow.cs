using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShopDetailPopShow : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    ShopPanelController shopPanelController;

    public enum DetailType { ShopTop, ShopDown, WeaponInventory, ItemInventory, EnemyInventory, EnemyPlaced } // 참조 위치 판단용

    // 팝업 타입을 위한 변수
    [SerializeField] ShopManager.SourceType sourceType;
    [SerializeField] DetailType detailType; 

    [SerializeField] int index; // 정보 접근을 위한 인덱스 저장


    // 팝업 클릭을 위해
    [SerializeField] RectTransform popupRect; // 팝업 RectTransform 참조 필요 (인스펙터에서 할당)
    RectTransform thisRect; // 현재 셀의 RectTransform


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

    /*
   ShopTop : Item -> 아이템 상세팝업 [상점 상단 정적패널 인덱스 참조]
   ShopTop : Weapon -> 무기 상세팝업(판매 비활성화) [상점 상단 정적패널 인덱스 참조]
   ShopDown : Enemy -> 적 상세팝업(판매 비활성화) [상점 하단 정적패널 인덱스 참조]
   WeaponInventory : Weapon -> 무기 상세팝업(판매 활성화) [무기 인벤 인덱스 참조]
   ItemInventory : Item -> 아이템 상세팝업 [아이템 인벤 인덱스 참조]
   EnemyInventory : Enemy -> 적 상세팝업(판매 활성화) [적 인벤 인덱스 참조]
   EnemyPlaced : Enemy -> 적 상세팝업(판매 활성화) [적 배치 인덱스 참조]
   */

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log($"팝업 타입: {detailType}, 내용 타입: {sourceType}, 인덱스: {index}");
        shopPanelController.DetailPopShow(detailType, sourceType, index);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log($"마우스가 UI에서 벗어남");
        shopPanelController.DetailPopHide();
        // 여기에 기능 추가 -> 팝업에 이동예정?
    }
}
