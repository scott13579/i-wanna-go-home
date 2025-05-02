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

        shopPanelController.ImageHide(this_Image);
    }

    public void OnDrag(PointerEventData eventData)
    {
        // 드래그중인 스프라이트를 표기할 
        //shopPanelController.GetDragPrefab() 를 인스티에이트해서 해당오브젝트의 0번자식의 이미지컴포넌트.sprite의 값을 this_Image.sprite로 지정
        //    생성된 오브젝트는 마우스를 따라다니고 raycast target은 꺼야돼

    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Debug.Log("드래그 끝, 드래그 컨테이너 초기화");
        dragContainer.Reset();

        if (this_Image.sprite != null)
            shopPanelController.ImageShow(this_Image);
    }



   
}
