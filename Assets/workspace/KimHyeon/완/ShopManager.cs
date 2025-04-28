using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public int currentStage { get; set; }

    GameProgressDataManager currentGameProgressDataManager; // 이번 회차 데이터를 참조할 변수

    ShopPanelController shopPanelController;

    public void Init(ShopPanelController shopPanelController)
    {
        this.shopPanelController = shopPanelController;

        this.shopPanelController.Init(this);
    }


    public void ShopOpen(GameProgressDataManager gameProgressDataManager)
    {
        currentGameProgressDataManager = gameProgressDataManager;

        // 상점 패널 열기        
        if (shopPanelController != null)
            shopPanelController.Open();


        // currentGameProgressData에 따라 자원, 현재 정보 표기
        // 상점 레벨에 따라 품목 결정
    }

    public void ShopClose()
    {
        // 상점 패널 닫기
        if (shopPanelController != null)
            shopPanelController.Close();

        GameManager.Instance.CloseShop();
    }


    // TODO 구매등으로 인한 currentGameProgressData 값 수정 함수 추가

    // 무기/아이템 구매 및 판매, 적 구매 및 판매, 무기 장착 및 적 배치, 팝업등 관리
}
