using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static ShopManager;

public class ShopManager : MonoBehaviour
{
    [Header("상점 구매 가능 목록에 나올 수 있는 후보")]
    List<ItemData> itemDatas = new List<ItemData>();
    List<WeaponData> weaponDatas = new List<WeaponData>();
    List<EnemyData> enemyDatas = new List<EnemyData>();

    [Header("상점 구매 가능 목록에 실제로 나올 후보의 인덱스")]
    public List<(SourceType sourceType, int index)> selectedShowItemsList;
    public List<(SourceType sourceType, int index)> selectedShowEnemysList;

    [Header("동적 SO 참조용")]
    ItemDataSO inventory_ItemDataSO;
    WeaponDataSO inventory_WeaponDataSO;
    EnemyDataSO inventory_EnemyDataSO;
    EnemyDataSO placed_EnemyDataSO;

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

        LoadDynamicInfo(); // 인벤토리, 적 배치 정보 등 변하는 정보 로드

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
   
    public enum ShopDataType { Item, Enemy } // 패널 선택용
    public enum SourceType { Item, Weapon, Enemy } // 저장 타입 구분용


    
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
    public object GetShowData((SourceType sourceType, int index) item)
    {
        switch (item.sourceType)
        {
            case ShopManager.SourceType.Item:
                return GetShowItemData(item.index);
            case ShopManager.SourceType.Weapon:
                return GetShowWeaponData(item.index);
            case ShopManager.SourceType.Enemy:
                return GetShowEnemyData(item.index);
            default:
                return null; // 예외 처리
        }
    }


    // 아이템, 무기, 적의 이름을 반환하는 메서드
    public string GetItemName((SourceType sourceType, int index) item)
    {
        switch (item.sourceType)
        {
            case ShopManager.SourceType.Item:
                return GetShowItemData(item.index).Item_Name;
            case ShopManager.SourceType.Weapon:
                return GetShowWeaponData(item.index).Weapon_Name;
            default:
                return "Unknown"; // 예외 처리
        }
    }

    public int GetItemImageId((SourceType sourceType, int index) item)
    {
        switch (item.sourceType)
        {
            case ShopManager.SourceType.Item:
                return GetShowItemData(item.index).ID;
            case ShopManager.SourceType.Weapon:
                return GetShowWeaponData(item.index).ID;
            default:
                return 0;
        }
    }

    // Resources에서 스프라이트 로드
    public Sprite LoadSpriteFromResources(string path)
    {
        var sprite = Resources.Load<Sprite>(path);
        if (sprite == null)
            Debug.LogWarning($"Sprite not found at path: {path}");
        return sprite;
    }

    #endregion


    void LoadDynamicInfo() // 최신 동적 SO 상태 로드
    {
        inventory_ItemDataSO = currentGameProgressDataManager.LoadToInventoryItemSO(); // 아이템 인벤토리
        inventory_WeaponDataSO = currentGameProgressDataManager.LoadToInventoryWeaponSO(); // 무기 인벤토리
        inventory_EnemyDataSO = currentGameProgressDataManager.LoadToInventoryEnemySO(); // 적 인벤토리
        placed_EnemyDataSO = currentGameProgressDataManager.LoadToPlacedEnemySO(); // 적 배치        
    }

    // 각 상태 읽기
    public List<ItemData> GetInventoryList_Item()
    {
        return inventory_ItemDataSO.itemList;
    }

    public List<WeaponData> GetInventoryList_Weapon()
    {
        return inventory_WeaponDataSO.weaponList;
    }

    public List<EnemyData> GetInventoryList_Enemy()
    {
        return inventory_EnemyDataSO.enemyList;
    }

    public List<EnemyData> GetPlacedList_Enemy()
    {
        return placed_EnemyDataSO.enemyList;
    }

    // 패널에는 상점에서 해당 인덱스 값을 기반으로 가능 리스트에 접근해서 각 데이터를 읽을 수 있음.
    // 해당 데이터를 깊은 복사해서 동적 SO에 추가해야함 -> 구매 기능(아이템 버튼 클릭), 구매 후 정적 SO 재로드 ,빈칸 확인

    // 동적 SO의 셀을 드래그 & 드랍 시 인덱스를 기반으로 동적 SO에서 바꿔치기 후 재로드하는 방식






    // TODO 구매등으로 인한 currentGameProgressData 값 수정 함수 추가

    // 무기/아이템 구매 및 판매, 적 구매 및 판매, 무기 장착 및 적 배치, 팝업등 관리
}
