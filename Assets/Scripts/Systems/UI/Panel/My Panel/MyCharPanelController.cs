using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MyCharPanelController : MonoBehaviour
{
    [SerializeField] private Button mainShopButton;

    private void Start()
    {
        mainShopButton.onClick.AddListener(OnMainShopClicked);
    }
    
    private void OnMainShopClicked() {
        
        Debug.Log("OnMainShopClicked: 아직 미구현");
        //Todo: 상점패널 띄우기
        
    }
}
