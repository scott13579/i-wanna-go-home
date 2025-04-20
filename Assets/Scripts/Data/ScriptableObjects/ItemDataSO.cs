using UnityEngine;
using System.Collections.Generic;

// 아이템 데이터를 관리하는 ScriptableObject 클래스
[CreateAssetMenu(fileName = "ItemData", menuName = "ScriptableObjects/ItemData")]
public class ItemDataSO : ScriptableObject
{
    public List<ItemData> itemList = new List<ItemData>();

    // ID로 아이템을 찾는 메서드
    public ItemData FindItem(int id)
    {
        if (itemList == null)
        {
            Debug.LogWarning("[ItemDataSO] Item list is null when trying to find item with ID: " + id);
            return null;
        }
        
        return itemList.Find(item => item.ID == id);
    }
}