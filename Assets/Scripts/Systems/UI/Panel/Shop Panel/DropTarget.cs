using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DropTarget : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        if (DraggableItem.currentDraggingItem != null)
        {
            GameObject draggedObject = DraggableItem.currentDraggingItem.gameObject;

            // 드래그한 Item Cell_00의 첫 번째 이미지
            Image draggedFirstImage = draggedObject.GetComponent<Image>();

            // 드래그한 Item Cell_00의 하위 첫 번째 자식 이미지
            Image draggedSecondImage = null;
            if (draggedObject.transform.childCount > 0)
            {
                Transform child = draggedObject.transform.GetChild(0);
                draggedSecondImage = child.GetComponent<Image>();
            }

            // 드롭된 Item Cell 내부 구조
            Transform itemCell00 = null; // Item Cell 하위의 Item Cell_00
            Image targetFirstImage = null;

            if (transform.childCount > 0)
            {
                itemCell00 = transform.GetChild(0); // Item Cell → Item Cell_00
                if (itemCell00 != null)
                {
                    targetFirstImage = itemCell00.GetComponent<Image>();
                }
            }

            // Item Cell_00의 하위 이미지 (Item Cell 하위 -> 하위)
            Image targetSecondImage = null;
            if (itemCell00 != null && itemCell00.childCount > 0)
            {
                Transform secondChild = itemCell00.GetChild(0);
                if (secondChild != null)
                {
                    targetSecondImage = secondChild.GetComponent<Image>();
                }
            }

            // 같은 슬롯으로 드롭했는지 체크
            bool isSameSlot = (DraggableItem.originSlot == this.transform);

            if (isSameSlot)
            {
                //  같은 슬롯에 드롭 → 원본 복구
                if (draggedFirstImage != null)
                    draggedFirstImage.enabled = true;

                if (draggedSecondImage != null)
                    draggedSecondImage.enabled = true;

                Debug.Log(" 같은 슬롯에 드롭해서 원본 복구 완료!");
                return;
            }

            //  다른 슬롯에 드롭 → 서로 교환
            if (draggedFirstImage != null && targetFirstImage != null)
            {
                Sprite tempSprite = targetFirstImage.sprite;
                bool tempEnabled = targetFirstImage.enabled;

                targetFirstImage.sprite = draggedFirstImage.sprite;
                targetFirstImage.enabled = draggedFirstImage.enabled;

                draggedFirstImage.sprite = tempSprite;
                draggedFirstImage.enabled = tempEnabled;
            }

            if (draggedSecondImage != null && targetSecondImage != null)
            {
                Sprite tempSpriteChild = targetSecondImage.sprite;
                bool tempEnabledChild = targetSecondImage.enabled;

                targetSecondImage.sprite = draggedSecondImage.sprite;
                targetSecondImage.enabled = draggedSecondImage.enabled;

                draggedSecondImage.sprite = tempSpriteChild;
                draggedSecondImage.enabled = tempEnabledChild;
            }

            //  드롭된 Item Cell_00 오브젝트 활성화
            if (itemCell00 != null)
            {
                itemCell00.gameObject.SetActive(true);
            }
            
            // 드래그 원본의 Item Cell_00 오브젝트 비활성화
            Transform draggedSlot = draggedObject.transform.parent;
            Transform draggedItemCell00 = null;
            if (draggedSlot != null && draggedSlot.childCount > 0)
            {
                draggedItemCell00 = draggedSlot.GetChild(0); // 슬롯 하위의 Item Cell_00
            }

            if (draggedItemCell00 != null)
            {
                draggedItemCell00.gameObject.SetActive(false);
            }
            
            if (DraggableItem.currentDraggingItem != null)
            {
                if (DraggableItem.currentDraggingItem.dragInstance != null)
                {
                    Destroy(DraggableItem.currentDraggingItem.dragInstance);
                    DraggableItem.currentDraggingItem.dragInstance = null;
                    DraggableItem.currentDraggingItem.dragRectTransform = null;
                }
            }

            Debug.Log(" 다른 슬롯에 드롭해서 서로 스프라이트 교환 완료!");
            
            DraggableItem.currentDraggingItem.NotifyDropSuccess();

        }
    }
}
