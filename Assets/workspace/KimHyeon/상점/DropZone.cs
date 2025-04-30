using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DropZone : MonoBehaviour, IDropHandler
{
    ShopPanelController shopPanelController;

    ShopPanelController.DragContainer dragContainer;

    public void Init(ShopPanelController shopPanelController)
    {
        this.shopPanelController = shopPanelController;
        dragContainer = shopPanelController.dragContainer;
    }

    public void OnDrop(PointerEventData eventData)
    {
        Debug.Log("드랍");
    }
}
