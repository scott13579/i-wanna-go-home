using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TestConfirmPanel : PanelBase
{
    [SerializeField] private Text titleText;
    [SerializeField] private Text messageText;
    [SerializeField] private Button okButton;

    protected override void Start()
    {
        base.Start();


        // 패널 타입에 따른 추가 버튼 이벤트 설정
        SetButtonAction(okButton, () =>
        {
            Debug.Log("확인했습니다!");
            HideSelf();
        });
    }

    public override void Init()
    {
        titleText.text = "확인팝업";
        messageText.text = "확인팝업 설명";
    }
}
