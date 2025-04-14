using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TestConfirmPanel : PanelBase
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private Button okButton;

    protected override void Start()
    {
        base.Start();


        // 패널 타입에 따른 추가 버튼 이벤트 설정
        SetButtonAction(okButton, () =>
        {
            Debug.Log("Confirm!");
            HideSelf();
        });
    }

    public override void Init()
    {
        titleText.text = "Confirm";
        descriptionText.text = "Confirm Description";
    }
}
