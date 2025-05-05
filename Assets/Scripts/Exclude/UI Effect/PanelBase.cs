using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PanelBase : MonoBehaviour
{
    public UIPanelType panelType;

    [SerializeField] Button closeButton;

    protected virtual void Start()
    {
        // 팝업 닫기 공통 자동 설정
        SetButtonAction(closeButton, HideSelf);
    }

    // 버튼과 함수를 받아서 클릭이벤트 새로 할당하는 함수
    public void SetButtonAction(Button button, UnityEngine.Events.UnityAction action)
    {
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(action);
    }

    public void HideSelf()
    {
        UIEvents.OnHidePanel?.Invoke(this);
    }

    public virtual void Init() { }
}
