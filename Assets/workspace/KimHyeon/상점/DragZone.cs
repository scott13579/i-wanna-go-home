using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static ShopManager;

public class DragZone : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    ShopPanelController shopPanelController;

    DragContainer dragContainer;

    [SerializeField] ShopManager.SourceType sourceType;
    [SerializeField] Image this_Image;
    

    public void Init(ShopPanelController shopPanelController)
    {
        this.shopPanelController = shopPanelController;
        dragContainer = shopPanelController.dragContainer;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        dragContainer.dragSprite = this_Image.sprite;
        (dragContainer.dragIndex, dragContainer.type) = shopPanelController.ImageToFindIndexAndType(sourceType, this_Image);
        dragContainer.soIndex = shopPanelController.GetItemInventorySOIndex(dragContainer.type, this_Image);

        if(dragContainer.dragSprite != null)
        {
            Debug.Log(
          $"드래그 시작 셀 인덱스: <color=cyan>{dragContainer.dragIndex}</color>, " +
          $"타입: {dragContainer.type}, " +
          $"SO 접근 인덱스: <color=cyan>{dragContainer.soIndex}</color>");
        }
      

    }

    public void OnDrag(PointerEventData eventData)
    {
        
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Debug.Log("드래그 끝, 드래그 컨테이너 초기화");
        dragContainer.Reset();
    }


}
