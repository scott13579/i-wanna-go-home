using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TestEquipPanel : PanelBase
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private Button plusButton;

    protected override void Start()
    {
        base.Start();

        // 패널 타입에 따른 추가 버튼 이벤트 설정
        SetButtonAction(plusButton, () =>
        {
            Debug.Log("Equip Button Click!");
        });

    }

    public override void Init()
    {
        titleText.text = "Equip";
        descriptionText.text = "Equip Description";
    }

}
