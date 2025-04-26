using UnityEngine;
using UnityEngine.EventSystems;

public class DropTarget : MonoBehaviour, IDropHandler
{
    public Transform contentParent;

    public void OnDrop(PointerEventData eventData)
    {
        if (DraggableItem.currentDraggedItem != null)
        {
            GameObject newItem = Instantiate(DraggableItem.currentDraggedItem, contentParent);
            newItem.transform.localScale = Vector3.one;

            Debug.Log(" 드롭 완료: " + newItem.name);
        }
    }
}