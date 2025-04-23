using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Test_InventoryDetailPopup : MonoBehaviour, IDetailPopup
{
    // 상세정보 프리팹에 부착
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descriptionText;

    public void SetData(object data)
    {
        if (data is ItemData itemData)
        {
            // nameText.text = itemData.Name;
            // descriptionText.text = itemData.Description;
        }
    }
}
