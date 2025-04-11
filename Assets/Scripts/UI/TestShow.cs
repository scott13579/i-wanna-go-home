using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestShow : MonoBehaviour
{
    public void CallShop()
    {
        UIEvents.OnShowPanel?.Invoke(PanelType.Shop);
    }


    public void CallConfirm()
    {
        UIEvents.OnShowPanel?.Invoke(PanelType.Confirm);
    }

    public void CallEquip()
    {
        UIEvents.OnShowPanel?.Invoke(PanelType.Equip);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            CallShop();
        }

        else if (Input.GetKeyDown(KeyCode.W))
        {
            CallConfirm();
        }

        else if (Input.GetKeyDown(KeyCode.E))
        {
            CallEquip();
        }

    }
}
