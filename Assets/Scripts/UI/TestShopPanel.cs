using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TestShopPanel : PanelBase
{
    [SerializeField] private Text titleText;
    [SerializeField] private Text messageText;
    [SerializeField] private Button buyButton;

    protected override void Start()
    {
        base.Start();

        // 패널 타입에 따른 추가 버튼 이벤트 설정
        SetButtonAction(buyButton, ()=>
        {
            Debug.Log("아이템 구매!"); 
        });
       
    }

    public override void Init()
    {
        titleText.text = "상점";
        messageText.text = "상점 설명";
    }

   
     
}
