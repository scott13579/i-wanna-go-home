using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ShopDetailPopShow : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    ShopPanelController shopPanelController;

    [SerializeField] ShopManager.SourceType sourceType;

    public void Init(ShopPanelController shopPanelController)
    {
        this.shopPanelController = shopPanelController;
    }

    public void Init(ShopPanelController shopPanelController, ShopManager.SourceType sourceType)
    {
        this.shopPanelController = shopPanelController;
        this.sourceType = sourceType;
    }

    

    // 드래그셀은 sourceType 타입에 따라 상세팝업 바로 보이기
    // 판매셀은 판매ID를 비교해서 무기인지 아이템인지 구분

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log($"마우스가 UI 위에 올라감{sourceType}, {shopPanelController}");
        // 여기에 기능 추가
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log($"마우스가 UI에서 벗어남{sourceType}");
        // 여기에 기능 추가
    }
}
