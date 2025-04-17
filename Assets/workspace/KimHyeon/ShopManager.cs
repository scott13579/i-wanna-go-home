using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public int currentStage { get; set; }


    public void ShopOpen(GameProgressData gameProgressData)
    {

    }

    public void ShopClose()
    {
        GameManager.Instance.CloseShop();
    }
}
