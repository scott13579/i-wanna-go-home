using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryItemUI : MonoBehaviour, IDetailDataProvider
{
    public ItemData itemData;

    public object GetDetailData()
    {
        Debug.Log("임시 아이템 정보 저장");
        // itemData.Name = "Test1";
        // itemData.Description = "TTT";
        return itemData;
    }
}