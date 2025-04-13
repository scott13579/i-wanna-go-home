using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TestEquipPanel : PanelBase
{
    [SerializeField] private Text titleText;
    [SerializeField] private Text messageText;
    [SerializeField] private Button plusButton;

    protected override void Start()
    {
        base.Start();

        // 패널 타입에 따른 추가 버튼 이벤트 설정
        SetButtonAction(plusButton, () =>
        {
            Debug.Log("장비 패널 추가 버튼 클릭!");
        });

    }

    public override void Init()
    {
        titleText.text = "장비";
        messageText.text = "장비 설명";
    }

}
