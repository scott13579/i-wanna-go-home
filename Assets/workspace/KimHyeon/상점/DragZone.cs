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

    int targetIndex;

    GameObject dragObject; // 드래그 중 생성된 오브젝트를 저장

    public void Init(ShopPanelController shopPanelController)
    {
        this.shopPanelController = shopPanelController;
        dragContainer = shopPanelController.dragContainer;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // 이미지가 유효한지 확인
        if (this_Image == null || this_Image.sprite == null)
        {
            Debug.LogWarning("유효하지 않은 이미지입니다.");
            eventData.pointerDrag = null;
            return;
        }

        // 해당 이미지가 배열에 있는지 먼저 확인
        if (!shopPanelController.IsImageInArray(this_Image, sourceType))
        {
            Debug.LogError($"이미지 {this_Image.name}가 {sourceType} 배열에 존재하지 않습니다!");
            eventData.pointerDrag = null;
            return;
        }


       

        dragContainer.dragSprite = this_Image.sprite;
        (dragContainer.dragIndex, dragContainer.type) = shopPanelController.ImageToFindIndexAndType(sourceType, this_Image);
        dragContainer.soIndex = shopPanelController.GetItemInventorySOIndex(dragContainer.type, this_Image);


        // 잠긴칸 확인
        if (!shopPanelController.UnlockCellCheck(dragContainer.type, dragContainer.dragIndex))
            return;


        if (dragContainer.dragSprite != null)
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
        // 드래그중인 스프라이트를 표기
        if (dragContainer.dragSprite != null)
        {
            if (this_Image.sprite != null)
            {
                if (dragObject == null)
                {
                    // 드래그 중 보여줄 오브젝트 생성
                    dragObject = Instantiate(shopPanelController.GetDragPrefab(), shopPanelController.transform);
                    Image dragImage = dragObject.transform.GetChild(0).GetComponent<Image>();
                    dragImage.sprite = this_Image.sprite;

                    // 드래그 이미지는 클릭 안되도록
                    dragImage.raycastTarget = false;
                    dragObject.GetComponent<Image>().raycastTarget = false;

                    dragObject.name = "DragObject";
                }

                // 마우스를 따라다니게
                dragObject.transform.position = Input.mousePosition;
            }
        }
                  
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // 생성된 드래그 오브젝트 제거
        if (dragObject != null)
        {
            Debug.Log("드래그 끝, 드래그 컨테이너 초기화");
            Destroy(dragObject);
            dragObject = null;
        }

        dragContainer.Reset();

        if (this_Image.sprite != null)
            shopPanelController.ImageShow(this_Image);
    }



   
}
