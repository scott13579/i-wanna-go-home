using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DragZone : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    ShopPanelController shopPanelController;

    ShopPanelController.DragContainer dragContainer;

    public void Init(ShopPanelController shopPanelController)
    {
        this.shopPanelController = shopPanelController;
        dragContainer = shopPanelController.dragContainer;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        Debug.Log("드래그 시작");
    }

    public void OnDrag(PointerEventData eventData)
    {
        Debug.Log("드래그 중");
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Debug.Log("드래그 끝");
    }
}
