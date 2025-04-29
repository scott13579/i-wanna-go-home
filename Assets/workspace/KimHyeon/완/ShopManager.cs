using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static ShopManager;

public class ShopManager : MonoBehaviour
{
    public int currentStage { get; set; }

    GameProgressDataManager currentGameProgressDataManager; // 이번 회차 데이터를 참조할 변수

    ShopPanelController shopPanelController;

    #region 상점 초기화 및 열고 닫기
    public void Init(GameProgressDataManager gameProgressDataManager, ShopPanelController shopPanelController, int stageLevel)
    {
        currentGameProgressDataManager = gameProgressDataManager;
        this.shopPanelController = shopPanelController;
        currentStage = stageLevel;



        // TODO currentGameProgressData에 따라 자원, 현재 정보 표기
        


        LoadBaseShopLists(); // 등장 가능 목록 설정

        // 실제 등장할 목록 설정
        selectedShowItemsList = ShopItemLoader.LoadShopBuyItemList(itemDatas, weaponDatas, shopPanelController.GetItemCellLength(), currentStage);
        selectedShowEnemysList = ShopItemLoader.LoadShopBuyEnemyList(enemyDatas, shopPanelController.GetEnemyCellLength(), currentStage);


        this.shopPanelController.Init(this);
    }


    public void ShopOpen()
    {
        // 상점 패널 열기        
        if (shopPanelController != null)
            shopPanelController.Open();
    }

    public void ShopClose()
    {
        // 상점 패널 닫기
        if (shopPanelController != null)
            shopPanelController.Close();

        GameManager.Instance.CloseShop();
    }

    #endregion


    #region 상점 패널 로드 관련

    // 정적 SO에서 아이템, 무기, 적 리스트 현재 스테이지에 맞춰서 로드하는 함수 -> 정적 SO에 접근해서 등록해야함
    [Header("상점 구매 가능 목록에 나올 수 있는 목록")]
    List<ItemData> itemDatas = new List<ItemData>();
    List<WeaponData> weaponDatas = new List<WeaponData>();
    List<EnemyData> enemyDatas = new List<EnemyData>();
    public enum ShopDataType { Item, Enemy } // 패널 선택용
    public enum SourceType { Item, Weapon, Enemy } // 저장 타입 구분용

    // 실제 등장 가능 목록 타입과 인덱스
    public List<(SourceType sourceType, int index)> selectedShowItemsList;
    public List<(SourceType sourceType, int index)> selectedShowEnemysList;

    // 동적 SO에서 무기, 아이템, 적, 적배치 로드하는 함수 -> 접근가능하게만?



    // 층수별 허용 레어도 규칙 - n층부터 n층까지 등장 가능한 키값(아이템=레어도)
    Dictionary<Func<int, bool>, List<int>> floorRarityRules = new Dictionary<Func<int, bool>, List<int>>()
{
    { floor => floor >= 20, new List<int> { 1 } },
    { floor => floor >= 16 && floor <= 19, new List<int> { 1, 2 } },
    { floor => floor >= 13 && floor <= 15, new List<int> { 1, 2, 3 } },
    { floor => floor <= 12, new List<int> { 1, 2, 3 } },
    // 추가 규칙 추가 작성 가능
};

    

    void LoadBaseShopLists() // 구매 가능 목록 리스트 로드
    {
        // 현재 층수에 맞는 레어도 찾기
        List<int> allowedRarities = new List<int>();
        foreach (var rule in floorRarityRules)
        {
            if (rule.Key(currentStage))
            {
                allowedRarities = rule.Value;
                break;
            }
        }

        if (allowedRarities.Count == 0)
        {
            Debug.LogWarning($"No rarity rule matched for floor {currentStage}");
        }

        // 레어도 조건에 맞는 것들만 추가
        itemDatas = DataManager.Instance.SoContainer.itemData.itemList
             .Where(item => allowedRarities.Contains(item.Item_Rarity))
             .ToList();
        Debug.Log($"아이템 등장 가능 목록 개수: {itemDatas.Count}, 0번 아이템 아이디: {itemDatas[0].ID}");

        weaponDatas = DataManager.Instance.SoContainer.weaponData.weaponList
             .Where(weapon => allowedRarities.Contains(weapon.Weapon_Rarity))
             .ToList();
        Debug.Log($"무기 등장 가능 목록 개수: {weaponDatas.Count}, 0번 무기 아이디: {weaponDatas[0].ID}");


        enemyDatas = DataManager.Instance.SoContainer.enemyData.enemyList
             .Where(enemy => allowedRarities.Contains(enemy.Enemy_Rarity))
             .ToList();
        Debug.Log($"적 등장 가능 목록 개수: {enemyDatas.Count}, 0번 적 아이디: {enemyDatas[0].ID}");

    }

    public ItemData GetShowItemData(int index)
    {
        return itemDatas[index];
    }

    public WeaponData GetShowWeaponData(int index)
    {
        return weaponDatas[index];
    }

    public EnemyData GetShowEnemyData(int index)
    {
        return enemyDatas[index];
    }

    // 아이템, 무기, 적을 공통적으로 처리할 수 있는 메서드 (공통화)
    public object GetShowData(ShopManager.SourceType sourceType, int index)
    {
        switch (sourceType)
        {
            case ShopManager.SourceType.Item:
                return GetShowItemData(index);
            case ShopManager.SourceType.Weapon:
                return GetShowWeaponData(index);
            case ShopManager.SourceType.Enemy:
                return GetShowEnemyData(index);
            default:
                return null; // 예외 처리
        }
    }


    #endregion




    // TODO 구매등으로 인한 currentGameProgressData 값 수정 함수 추가

    // 무기/아이템 구매 및 판매, 적 구매 및 판매, 무기 장착 및 적 배치, 팝업등 관리
}
