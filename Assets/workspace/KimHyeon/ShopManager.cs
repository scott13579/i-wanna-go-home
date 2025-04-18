using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public int currentStage { get; set; }

    GameProgressDataManager currentGameProgressDataManager; // 이번 회차 데이터를 참조할 변수

    public void ShopOpen(GameProgressDataManager gameProgressDataManager)
    {
        currentGameProgressDataManager = gameProgressDataManager;

        // currentGameProgressData에 따라 자원, 현재 정보 표기
    }

    public void ShopClose()
    {
        GameManager.Instance.CloseShop();
    }


    // TODO 구매등으로 인한 currentGameProgressData 값 수정 함수 추가
}
