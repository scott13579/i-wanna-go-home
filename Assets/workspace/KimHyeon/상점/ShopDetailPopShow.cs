using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ShopDetailPopShow : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log($"마우스가 UI 위에 올라감{gameObject.name}");
        // 여기에 기능 추가
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log($"마우스가 UI에서 벗어남{gameObject.name}");
        // 여기에 기능 추가
    }
}
