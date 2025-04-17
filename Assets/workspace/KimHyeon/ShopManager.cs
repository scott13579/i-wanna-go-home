using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public int currentStage { get; set; }


    public void ShopOpen(GameProgressData gameProgressData)
    {
        // 프로그래스에 따라 자원, 현재 정보 표기 등
    }

    public void ShopClose()
    {
        GameManager.Instance.CloseShop();
    }
}
