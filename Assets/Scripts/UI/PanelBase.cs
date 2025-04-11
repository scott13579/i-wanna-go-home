using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PanelBase : MonoBehaviour
{
    public PanelType panelType;

    [SerializeField] Button closeButton;

    private void Start()
    {
        // ÆË¾÷ ´Ý±â ÀÚµ¿ ¼³Á¤
        closeButton.onClick.RemoveAllListeners();
        closeButton.onClick.AddListener(HideSelf);
    }


    public void HideSelf()
    {
        UIEvents.OnHidePanel?.Invoke(this);
    }

    public virtual void Init() { }
}
