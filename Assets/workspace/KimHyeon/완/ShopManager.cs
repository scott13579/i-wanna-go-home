using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    [Header("상점 구매 가능 목록에 나올 수 있는 후보")]
    List<ItemData> itemDatas = new List<ItemData>();
    List<WeaponData> weaponDatas = new List<WeaponData>();
    List<EnemyData> enemyDatas = new List<EnemyData>();

    [Header("상점 구매 가능 목록에 나올 수 있는 후보(수량 제한)")]
    List<EnemyData> enemyDatas_Limit = new List<EnemyData>();

    [Header("상점 구매 가능 목록에 실제로 나올 후보의 인덱스")]
    public List<(SourceType sourceType, int index)> selectedShowItemsList;
    public List<(SourceType sourceType, int index)> selectedShowEnemysList;
    // 판매 패널 빈슬롯 용도
    public static readonly (SourceType sourceType, int index) EmptySlot = (SourceType.None, -1);


    [Header("동적 SO 참조용")]
    ItemDataSO inventory_ItemDataSO;
    WeaponDataSO inventory_WeaponDataSO;
    EnemyDataSO inventory_EnemyDataSO;
    EnemyDataSO placed_EnemyDataSO;
    EnemyDataSO default_EnemyDataSO;

    public int currentStage { get; set; }

    GameProgressDataManager currentGameProgressDataManager; // 이번 회차 데이터를 참조할 변수

    ShopPanelController shopPanelController;

    int rerollNeedCoin;
    int shopLevelUpPrice;
    int weaponNeedCountHave_To_StarUpgrade; // 무기 승급에 필요한 현재 보유 개수 ex) 2개 모이면 승급시 1, 3개 모이면 승급시 2
    int enemyNeedCountHave_To_StarUpgrade; // 적 승급에 필요한 현재 보유 개수


    #region 상점 초기화 및 열고 닫기
    public void Init(GameProgressDataManager gameProgressDataManager, ShopPanelController shopPanelController, int stageLevel)
    {
        currentGameProgressDataManager = gameProgressDataManager;
        this.shopPanelController = shopPanelController;
        currentStage = stageLevel;
        rerollNeedCoin = 2;
        shopLevelUpPrice = GetShopLevelUpPrice();
        weaponNeedCountHave_To_StarUpgrade = 1;
        enemyNeedCountHave_To_StarUpgrade = 2;

        


        LoadBaseShopLists_Top(); // 등장 가능 목록 설정 (상단 무기 & 아이템)
        LoadBaseShopLists_Bottom(); // 등장 가능 목록 설정 (하단 적)

        #region 상점 판매 목록 로드
        // TODO (보류)selectedShowItemsList, selectedShowEnemysList를 Json으로 저장된게 있으면 로드해서 그걸로 사용

        #endregion

        ShopGoodsInit();    // 상점 판매 목록 생성 및 저장



        currentGameProgressDataManager.GetEnemiesForLevel(); // 디폴트 적 SO 등록

        LoadDynamicInfo(); // 인벤토리, 적 배치 정보 등 변하는 정보 로드

        this.shopPanelController.Init(this, gameProgressDataManager);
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

    public void ShopDestroy()
    {
        itemDatas.Clear();
        weaponDatas.Clear();
        enemyDatas.Clear();
        enemyDatas_Limit.Clear();
        selectedShowItemsList.Clear();
        selectedShowEnemysList.Clear();
    }

    public void ShopGoodsInit(SourceType sourceType = SourceType.None)  // 판매 목록 통합 생성과 개별 생성(리롤용)
    {
        if (sourceType == SourceType.None)
        {
            // 아이템 잠금 중이라면 이전 목록 유지
            if (currentGameProgressDataManager.itemLockCheck && currentGameProgressDataManager.lockedItems.Count > 0)
            {
                LockTopLoaded(); // 잠금 목록 로드 & 채우기
            }

            else
            {
                selectedShowItemsList = ShopItemLoader.LoadShopBuyItemList(
                    itemDatas, weaponDatas,
                    shopPanelController.GetItemCellLength(),
                    currentStage);
            }

            // 적 잠금 중이라면 이전 목록 유지
            if (currentGameProgressDataManager.enemyLockCheck && currentGameProgressDataManager.lockedEnemys.Count > 0)
            {
                LockBottomLoaded(); // 잠금 목록 로드 & 채우기
            }

            else
            {
                selectedShowEnemysList = ShopItemLoader.LoadShopBuyEnemyList(
                    enemyDatas_Limit,
                    shopPanelController.GetEnemyCellLength(),
                    currentGameProgressDataManager.GetShopLevel());
            }

        }

        else if(sourceType == SourceType.Item)
        {
            selectedShowItemsList = ShopItemLoader.LoadShopBuyItemList(itemDatas, weaponDatas, shopPanelController.GetItemCellLength(), currentStage);
        }

        else if (sourceType == SourceType.Enemy)
        {
            selectedShowEnemysList = ShopItemLoader.LoadShopBuyEnemyList(enemyDatas_Limit, shopPanelController.GetEnemyCellLength(), currentGameProgressDataManager.GetShopLevel());
        }

        // TODO (보류)selectedShowItemsList, selectedShowEnemysList를 Json으로 저장 (로드한거 없으면)
    }

    void LockTopLoaded()
    {
        Debug.Log($"<color=yellow>상단 잠금 로드</color>");
        int slotCount = currentGameProgressDataManager.lockedItems.Count;

        // 슬롯 수만큼 새로 뽑음
        var freshList = ShopItemLoader.LoadShopBuyItemList(
            itemDatas, weaponDatas,
            slotCount,
            currentStage
        );

        var mergedList = new List<(SourceType sourceType, int index)>();

        for (int i = 0; i < slotCount; i++)
        {
            // 빈 칸이면 새로 뽑은 것 사용, 아니면 기존 잠금값 유지
            if (currentGameProgressDataManager.lockedItems[i].index == -1)
            {
                mergedList.Add(freshList[i]);
            }
            else
            {
                mergedList.Add(currentGameProgressDataManager.lockedItems[i]);
            }
        }

        selectedShowItemsList = mergedList;
    }

    void LockBottomLoaded()
    {
        Debug.Log($"<color=yellow>하단 잠금 로드</color>");
        int slotCount = currentGameProgressDataManager.lockedEnemys.Count;

        // 슬롯 수만큼 새로 뽑음
        var freshList = ShopItemLoader.LoadShopBuyEnemyList(
            enemyDatas_Limit,
            slotCount,
            currentGameProgressDataManager.GetShopLevel()
        );

        var mergedList = new List<(SourceType sourceType, int index)>();

        for (int i = 0; i < slotCount; i++)
        {
            // 빈 칸이면 새로 뽑은 것 사용, 아니면 기존 잠금값 유지
            if (currentGameProgressDataManager.lockedEnemys[i].index == -1)
            {
                mergedList.Add(freshList[i]);
            }
            else
            {
                mergedList.Add(currentGameProgressDataManager.lockedEnemys[i]);
            }
        }

        selectedShowEnemysList = mergedList;
    }

    #endregion


    #region 상점 패널 로드 관련

    // 정적 SO에서 아이템, 무기, 적 리스트 현재 스테이지에 맞춰서 로드하는 함수 -> 정적 SO에 접근해서 등록해야함

    // public enum ShopDataType { Item, Enemy } // 패널 선택용
    public enum SourceType { Item, Weapon, Enemy, None} // 저장 타입 구분용
   


    // 층수별 허용 레어도 규칙 - n층부터 n층까지 등장 가능한 아이템 희귀도
    Dictionary<Func<int, bool>, List<int>> floorRarityRules = new Dictionary<Func<int, bool>, List<int>>()
{
    { floor => floor >= 20, new List<int> { 1 } },
    { floor => floor >= 16 && floor <= 19, new List<int> { 1, 2 } },
    { floor => floor >= 13 && floor <= 15, new List<int> { 1, 2, 3 } },
    { floor => floor <= 12, new List<int> { 1, 2, 3 } },
    // 추가 규칙 추가 작성 가능
};

    // 적 희귀도별 구매 가능한 최대 개수
    Dictionary<int, int> enemyBuyAbleMaxCount = new Dictionary<int, int>()
    {
        {1,15 },
        {2,15 },
        {3,15 },
        {4,15 },
        {5,15 }
    };

    public int GetRerollPrice()
    {
        return rerollNeedCoin;
    }

    public int GetShopLevelUpPrice()
    {
        shopLevelUpPrice= ShopItemLoader.maxShopLevel + currentGameProgressDataManager.GetShopLevel() - 1;
        return shopLevelUpPrice;
    }


    public void ItemListLock()
    {
        if (currentGameProgressDataManager.itemLockCheck)
        {
            currentGameProgressDataManager.lockedItems = new List<(SourceType sourceType, int index)>(selectedShowItemsList);
        }

        else
        {
            // 잠금 목록 초기화
            currentGameProgressDataManager.lockedItems.Clear();
        }
    }

    public void EnemyListLock()
    {
        if (currentGameProgressDataManager.enemyLockCheck)
        {
            currentGameProgressDataManager.lockedEnemys = new List<(SourceType sourceType, int index)>(selectedShowEnemysList);
        }

        else
        {
            // 잠금 목록 초기화
            currentGameProgressDataManager.lockedEnemys.Clear();
        }
    }



    void LoadBaseShopLists_Top() // 구매 가능 목록 리스트 로드
    {
            // 현재 층수에 맞는 레어도 찾기
            List<int> allowedRarities_Floor = new List<int>();
        foreach (var rule in floorRarityRules)
        {
            if (rule.Key(currentStage))
            {
                allowedRarities_Floor = rule.Value;
                break;
            }
        }
      
        if (allowedRarities_Floor.Count == 0)
        {
            Debug.LogWarning($"No rarity rule matched for floor {currentStage}");
        }
               

        // 레어도 조건에 맞는 것들만 추가
        itemDatas = DataManager.Instance.SoContainer.itemData.itemList
             .Where(item => allowedRarities_Floor.Contains(item.Item_Rarity))
             .ToList();
        Debug.Log($"아이템 등장 가능 목록 개수: {itemDatas.Count}, 0번 아이템 아이디 확인 체크: {itemDatas[0].ID}");

        weaponDatas = DataManager.Instance.SoContainer.weaponData.weaponList
             .Where(weapon => allowedRarities_Floor.Contains(weapon.Weapon_Rarity))
             .ToList();
        Debug.Log($"무기 등장 가능 목록 개수: {weaponDatas.Count}, 0번 무기 아이디 확인 체크: {weaponDatas[0].ID}");        
    }

    void LoadBaseShopLists_Bottom() // 구매 가능 목록 리스트 로드
    {
        int currentShopLevel = currentGameProgressDataManager.GetShopLevel();

        //  rarityChances 기반으로 등장 가능한 희귀도 도출
        List<int> allowedRarities_ShopLevel = ShopItemLoader.GetAvailableRaritiesFromChanceTable(currentShopLevel);

        if (allowedRarities_ShopLevel.Count == 0)
        {
            Debug.LogWarning($"[상점 레벨 {currentShopLevel}] 등장 가능한 희귀도가 없습니다.");
        }


        // 1. 초기 적 데이터 구성: 백의 자리가 0인 적만 추가
        enemyDatas = DataManager.Instance.SoContainer.enemyData.enemyList
            .Where(enemy => allowedRarities_ShopLevel.Contains(enemy.Enemy_Rarity))
            .ToList();

        enemyDatas_Limit.Clear();
        foreach (var enemy in enemyDatas)
        {
            int rarity = enemy.Enemy_Rarity;
            int hundredsDigit = (enemy.ID / 100) % 10;

            if (hundredsDigit != 0) continue; // 백의 자리가 0만 추가

            if (enemyBuyAbleMaxCount.TryGetValue(rarity, out int maxCount))
            {
                if (enemy.Enemy_StarLevel == 1)
                {
                    for (int i = 0; i < maxCount; i++)
                    {
                        enemyDatas_Limit.Add(enemy);
                    }
                }
            }
        }

        // 2. 보유 및 배치된 적 수집
        var ownedEnemies = currentGameProgressDataManager.LoadToInventoryEnemySO().enemyList;
        var placedEnemies = currentGameProgressDataManager.LoadToPlacedEnemySO().enemyList;
        var allOwned = ownedEnemies.Concat(placedEnemies).Where(e => e.ID != 0).ToList();

        // 3. 보유 개체를 종류별로 정리
        var groupedByKind = allOwned.GroupBy(e => GetKindID(e.ID));

        // 4. 제거 로직
        RemoveOwnedEnemiesFromLimitList(allOwned);
    }

    void RemoveOwnedEnemiesFromLimitList(List<EnemyData> allOwned)
    {
        var groupedByKind = allOwned.GroupBy(e => GetKindID(e.ID));

        foreach (var group in groupedByKind) 
        {
            int rawKindID = group.Key;
            int kindID = GetKindID(rawKindID);

            // 해당 종류의 최고 성급 ID 구하기
            int highStarID = GetHighestStarID(SourceType.Enemy, kindID);

            HashSet<int> lockedIndexes = new HashSet<int>();

            if (currentGameProgressDataManager.enemyLockCheck)
            {
                Debug.Log($"잠금 상태 로드: 최고 등급 ID: <color=yellow>{highStarID}</color>");
                // lockedEnemys 리스트에서 Enemy 타입의 index만 추출
                foreach (var locked in currentGameProgressDataManager.lockedEnemys)
                {
                    if (locked.sourceType == SourceType.Enemy)
                    {
                        lockedIndexes.Add(locked.index);
                    }
                }
            }



            // 최고 성급 보유 중이면 전체 제거 → 빈 데이터로 대체
            if (highStarID != 0 && CheckID_StarLevelUpNeedCount(SourceType.Enemy, highStarID, 1))
            {
                for (int i = 0; i < enemyDatas_Limit.Count; i++)
                {
                    if (GetKindID(enemyDatas_Limit[i].ID) == kindID)
                    {
                        Debug.Log($"제거될 하위성급 값: <color=yellow>{enemyDatas_Limit[i].ID}</color>, 인덱스: {i}");
                        // 잠금 인덱스면 건너뜀
                        if (lockedIndexes.Contains(i))
                        {
                            Debug.Log($"{i}인덱스 건너뛰기");
                            continue;
                        }

                        else
                        {
                            enemyDatas_Limit[i] = new EnemyData();
                        }

                    }
                }


            }
            else
            {
                // 최고 성급 미보유 → 가중치 기반 수량 제거
                int totalWeight = 0;
                foreach (var enemy in group)
                {
                    int hundreds = (enemy.ID / 100) % 10;
                    int weight = (int)Mathf.Pow(3, hundreds); // 3의 n승
                    totalWeight += weight;
                }

                // 해당 종류를 백의 자리가 0인 것들로부터만 제거 (빈 데이터로 대체)
                for (int i = enemyDatas_Limit.Count - 1; i >= 0 && totalWeight > 0; i--)
                {
                    if (GetKindID(enemyDatas_Limit[i].ID) == kindID && ((enemyDatas_Limit[i].ID / 100) % 10) == 0)
                    {
                        // 잠금 인덱스는 건너뛰기
                        if (lockedIndexes.Contains(i))
                        {
                            Debug.Log($"{i}인덱스 건너뛰기");
                            continue;
                        }

                        enemyDatas_Limit[i] = new EnemyData();
                        totalWeight--;
                    }
                }
            }
        }
    }

    


    void LoadDynamicInfo() // 최신 동적 SO 상태 로드
    {
        inventory_ItemDataSO = currentGameProgressDataManager.LoadToInventoryItemSO(); // 아이템 인벤토리
        inventory_WeaponDataSO = currentGameProgressDataManager.LoadToInventoryWeaponSO(); // 무기 인벤토리
        inventory_EnemyDataSO = currentGameProgressDataManager.LoadToInventoryEnemySO(); // 적 인벤토리
        placed_EnemyDataSO = currentGameProgressDataManager.LoadToPlacedEnemySO(); // 적 배치        
        default_EnemyDataSO = currentGameProgressDataManager.LoadToDefaultEnemyDataSO(); // 디폴트 적 배치
    }


    void GetRemainEnemyInfo()
    {
        var grouped = enemyDatas_Limit
     .GroupBy(enemy => new { enemy.Enemy_Rarity, enemy.ID })
     .ToDictionary(g => g.Key, g => g.Count());

        foreach (var pair in grouped)
        {
            if(pair.Key.ID != 0)
            {
                Debug.Log($"희귀도 <color=white>{pair.Key.Enemy_Rarity}</color>, ID {pair.Key.ID}의 남은 수: <color=white>{pair.Value}</color>");
            }
          
        }
    }

    #endregion

    #region 스프라이트 로드 관련

    // 스프라이트 찾기
    public Sprite LoadSprite(SourceType sourceType, int id)
    {
        string type = null;

        switch (sourceType)
        {
            case SourceType.Item:
                type = "Item";
                break;
            case SourceType.Weapon:
                type = "Weapon";
                break;
            case SourceType.Enemy:
                type = "Enemy";
                break;
        }

        Sprite sprite = Resources.Load<Sprite>($"Sprites/{type}/{id}");

        if (sprite == null && id != 0)
        {
            Debug.LogWarning($"스프라이트를 찾을 수 없습니다: Sprites/{type}/{id}");
        }

        return sprite;
    }

    
    public (Sprite, Color32) LoadRaritySpriteAndColor(int rarity)
    {
        string type = null;
        Color32 color = new Color32(255, 255, 255, 255);

        switch (rarity)
        {
            case 1:
                type = "Rarity_1";
                color = new Color32(255, 255, 255, 255);
                break;
            case 2:
                type = "Rarity_2";
                color = new Color32(128, 255, 128, 255);
                break;
            case 3:
                type = "Rarity_3";
                color = new Color32(64, 128, 255, 255);
                break;
            case 4:
                type = "Rarity_4";
                color = new Color32(170, 85, 255, 255);
                break;
            case 5:
                type = "Rarity_5";
                color = new Color32(255, 128, 0, 255);
                break;
        }

        Sprite sprite = Resources.Load<Sprite>($"Sprites/RarityBackPanel/{type}");

        if (sprite == null)
        {
            Debug.LogWarning($"스프라이트를 찾을 수 없습니다: Sprites/RarityBackPanel/{type}");
        }

        return (sprite, color);
    }


    public Sprite LoadStarGradeSprite(SourceType sourceType, int id)
    {
        int starLevel = GetStarGradeFromID(id) + 1;
        
        string type = null;

        switch (sourceType)
        {
            case SourceType.Weapon:
                switch (starLevel)
                {
                    case 1:
                        type = "Weapon_Star_1";
                        break;
                    case 2:
                        type = "Weapon_Star_2";
                        break;
                    case 3:
                        type = "Weapon_Star_3";
                        break;
                    case 4:
                        type = "Weapon_Star_4";
                        break;
                    case 5:
                        type = "Weapon_Star_5";
                        break;
                }
                break;
            case SourceType.Enemy:
                switch (starLevel)
                {
                    case 1:
                        type = "Enemy_Star_1";
                        break;
                    case 2:
                        type = "Enemy_Star_2";
                        break;
                    case 3:
                        type = "Enemy_Star_3";
                        break;
                }
                break;
        }

        

        Sprite sprite = Resources.Load<Sprite>($"Sprites/StarLevel/{type}");

        if (sprite == null && id != 0)
        {
            Debug.LogWarning($"스프라이트를 찾을 수 없습니다: Sprites/StarLevel/{type}");
        }

        if(id == 0)
        {
            sprite = Resources.Load<Sprite>($"Sprites/StarLevel/Default");
        }

        return sprite;
    }


    public void SetRaritySpriteAndColor(int rarity, Image image = null, TMP_Text text = null)
    {
        (Sprite sprite, Color32 Color) gradeEffect = LoadRaritySpriteAndColor(rarity);

        if(image  != null)
            image.sprite = gradeEffect.sprite;
        if(text != null)
            text.color = gradeEffect.Color;
    }


    public void ImageShow(Image image)
    {
        if (image != null)
            image.color = new Color32(255, 255, 255, 255);
        else
            Debug.LogWarning($"{image}가 없습니다");
    }

    public void ImageHide(Image image)
    {
        if (image != null)
            image.color = new Color32(255, 255, 255, 0);
        else
            Debug.LogWarning($"{image}가 없습니다");
    }

    public void TextShow(TMP_Text text)
    {
        if (text != null)
            text.color = new Color32(255, 255, 255, 255);
    }

    public void TextHide(TMP_Text text)
    {
        if (text != null)
            text.color = new Color32(255, 255, 255, 0);
    }


    #endregion


    #region 정적, 동적 SO 접근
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
        //Debug.Log($"적 수량제한 후보 리스트 인덱스: {index}, 현재 수량제한 후보 카운트: {enemyDatas_Limit.Count}");
        return enemyDatas_Limit[index];
    }


    // 동적 SO 각 상태 읽기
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

    public List<EnemyData> GetDefaultList_Enemy()
    {
        return default_EnemyDataSO.enemyList;
    }
    #endregion


    #region 상점 구매 조건
    public bool BuyCoinCheck((SourceType sourceType, int index) item) // 골드 소지
    {
        bool coinCheck = true;

        switch (item.sourceType)
        {
            case SourceType.Item:
                if (itemDatas[item.index].Item_Base_Price > currentGameProgressDataManager.GetCoin())
                    coinCheck = false;
                break;

            case SourceType.Weapon:
                if (weaponDatas[item.index].Weapon_Base_Price > currentGameProgressDataManager.GetCoin())
                    coinCheck = false;
                break;

            case SourceType.Enemy:
                if (enemyDatas_Limit[item.index].Enemy_Price > currentGameProgressDataManager.GetCoin())
                    coinCheck = false;
                break;
        }

        return coinCheck;
    }

    public bool RerollCoinCheck() // 골드 소지
    {
        bool coinCheck = true;

        if (rerollNeedCoin > currentGameProgressDataManager.GetCoin())
            coinCheck = false;

        return coinCheck;
    }

    public bool BuyInventoryEmptyCheck((SourceType sourceType, int index) item) // 인벤 빈칸 확인
    {
        bool emptyCheck = true;

        switch (item.sourceType)
        {
            case SourceType.Weapon:
                if (currentGameProgressDataManager.InventoryFullCheck_Weapon())
                    emptyCheck = false;

                if (currentGameProgressDataManager.GetWeaponInventoryCount() - 1 >= GetUnlockWeaponInventoryIndex())
                    emptyCheck = false;

                break;

            case SourceType.Enemy:
                if (currentGameProgressDataManager.InventoryFullCheck_Enemy())
                    emptyCheck = false;
                break;
        }

        return emptyCheck;
    }
    #endregion


    #region 상점 구매 로직

    public void ShopBuyButton_Item(int index)
    {
        var selected = selectedShowItemsList[index];

        switch (selected.sourceType)
        {
            case SourceType.Item:
                ItemData itemData = GetShowItemData(selected.index);
                Debug.Log($"구매한 아이템 ID: {itemData.ID}");
                
                currentGameProgressDataManager.RemoveCoin((int)itemData.Item_Base_Price); // 코인 감소

                ItemBuy(itemData, index);
                break;

            case SourceType.Weapon:
                WeaponData weaponData = GetShowWeaponData(selected.index);

                Debug.Log($"구매한 무기 ID: {weaponData.ID}");

                currentGameProgressDataManager.RemoveCoin((int)weaponData.Weapon_Base_Price); // 코인 감소

                int highestStarID = TryPromoteToHighestID(SourceType.Weapon, weaponData.ID, weaponNeedCountHave_To_StarUpgrade);

                Debug.Log($"승급된 무기 ID: {highestStarID} (구매한 ID 동일 시 일반 구매)");
                
                WeaponBuy(DataManager.Instance.SoContainer.weaponData.FindWeapon(highestStarID), index);
                break;

            default:
                Debug.LogWarning("빈 슬롯 입니다.");
                break;
        }
    }


    public void ShopBuyButton_Enemy(EnemyData enemyData, int index)
    {
        Debug.Log($"구매한 적 ID: {enemyData.ID}");

        currentGameProgressDataManager.RemoveCoin((int)enemyData.Enemy_Price); // 코인 감소

        int highestStarID = TryPromoteToHighestID(SourceType.Enemy, enemyData.ID, enemyNeedCountHave_To_StarUpgrade);

        Debug.Log($"승급된 적 ID: {highestStarID} (구매한 ID 동일 시 일반 구매)");

        EnemyBuy(DataManager.Instance.SoContainer.enemyData.FindEnemy(highestStarID), index);       
    }

    public void OnClick_ShopBuyButton_Item(int index)
    {
        if (index < selectedShowItemsList.Count)
        {
            if (selectedShowItemsList[index] != EmptySlot)
            {
                var selected = selectedShowItemsList[index];

                switch (selected.sourceType)
                {
                    case SourceType.Item:
                        ItemData itemData = GetShowItemData(selected.index);

                        if (BuyCoinCheck(selectedShowItemsList[index]))
                        {
                            if (BuyInventoryEmptyCheck(selectedShowItemsList[index]))
                            {
                                ShopBuyButton_Item(index);
                            }

                            else
                            {
                                Debug.Log("구매 조건 불만족 (인벤 부족)");
                            }
                        }

                        else
                        {
                            Debug.Log("구매 조건 불만족 (골드 부족)");
                        }

                        break;

                    case SourceType.Weapon:
                        WeaponData weaponData = GetShowWeaponData(selected.index);

                        // 코인 체크 & 인벤 빈칸 체크
                        if (BuyCoinCheck(selectedShowItemsList[index]))
                        {
                            if (BuyInventoryEmptyCheck(selectedShowItemsList[index]))
                            {
                                ShopBuyButton_Item(index);
                            }

                            else
                            {
                                int upgradeNeedCount = GetWeaponUpgradeNeedCount();
                                bool canUpgrade = CheckID_StarLevelUpNeedCount(SourceType.Weapon, weaponData.ID, upgradeNeedCount);

                                if (canUpgrade)
                                {
                                    // 실제 구매
                                    ShopBuyButton_Item(index);
                                }

                                else
                                {
                                    Debug.Log("구매 조건 불만족 (인벤 부족)");
                                }
                            }
                        }

                        else
                        {
                            Debug.Log("구매 조건 불만족 (골드 부족)");
                        }
                        break;

                    default:
                        Debug.LogWarning("빈 슬롯 입니다.");
                        break;
                }
            }

            else
            {
                Debug.LogWarning("빈 슬롯 입니다.");
            }
        }
    }

    public void OnClick_ShopBuyButton_Enemy(int index)
    {
        if (index < selectedShowEnemysList.Count)
        {
            if (selectedShowEnemysList[index] != EmptySlot)
            {
                EnemyData enemyData = GetShowEnemyData(selectedShowEnemysList[index].index);

                if (BuyCoinCheck(selectedShowEnemysList[index]))
                {
                    if (BuyInventoryEmptyCheck(selectedShowEnemysList[index]))
                    {
                        // 실제 구매
                        ShopBuyButton_Enemy(enemyData, index);

                    }

                    else
                    {
                        int upgradeNeedCount = GetEnemyUpgradeNeedCount();
                        bool canUpgrade = CheckID_StarLevelUpNeedCount(SourceType.Enemy, enemyData.ID, upgradeNeedCount);

                        if (canUpgrade)
                        {
                            // 실제 구매
                            ShopBuyButton_Enemy(enemyData, index);
                        }

                        else
                        {
                            Debug.Log("구매 조건 불만족 (인벤 부족)");
                        }
                    }
                }

                else
                {
                    Debug.Log("구매 조건 불만족 (골드 부족)");
                }
            }

            else
            {
                Debug.LogWarning("빈 슬롯 입니다.");
            }


           
        }
    }


    public int GetWeaponUpgradeNeedCount()
    {
        return weaponNeedCountHave_To_StarUpgrade;
    }

    public int GetEnemyUpgradeNeedCount()
    {
        return enemyNeedCountHave_To_StarUpgrade;
    }

    // 실제 구매 동작
    public void ItemBuy(ItemData itemData, int index)
    {
        currentGameProgressDataManager.ItemCreate_In_Inventory(itemData);

        currentGameProgressDataManager.LoadToCharacterStats().ApplyItemEffect(itemData);

        selectedShowItemsList[index] = EmptySlot;
    }

    public void WeaponBuy(WeaponData weaponData, int index)
    {
        currentGameProgressDataManager.WeaponCreate_In_Inventory(weaponData);

        selectedShowItemsList[index] = EmptySlot;
    }

    public void EnemyBuy(EnemyData enemyData, int index)
    {
        if (BuyInventoryEmptyCheck(selectedShowEnemysList[index])) // 일반적인 구매
            currentGameProgressDataManager.EnemyCreate_In_Inventory(enemyData); 
        else // 구매 승급시 인벤 없을때 즉시 배치
            currentGameProgressDataManager.EnemyCreate_In_BattlePlaced(enemyData);


        enemyDatas_Limit[selectedShowEnemysList[index].index] = new EnemyData();

        selectedShowEnemysList[index] = EmptySlot;

        // 최고 성급 하위 적 제거
        RemoveLowerEnemiesOfMaxStarForBought(enemyData);

        GetRemainEnemyInfo();
    }

    // 최고 성급 하위 적 제거
    private void RemoveLowerEnemiesOfMaxStarForBought(EnemyData boughtEnemy)
    {
        int boughtKindID = GetKindID(boughtEnemy.ID);
        int boughtHighestID = GetHighestStarID(SourceType.Enemy, boughtKindID);

        bool isBoughtHighestStar = (boughtEnemy.ID == boughtHighestID);

        if (!isBoughtHighestStar)
        {
            return; // 구매한 적이 최고 성급이 아니면 아무것도 제거하지 않음
        }

        HashSet<int> usedIndices = new HashSet<int>();
        foreach (var slot in selectedShowEnemysList)
        {
            usedIndices.Add(slot.index);
        }

        HashSet<int> lockedIndexes = new HashSet<int>();
        foreach (var locked in currentGameProgressDataManager.lockedEnemys)
        {
            if (locked.sourceType == SourceType.Enemy)
            {
                lockedIndexes.Add(locked.index);
            }
        }

        for (int i = 0; i < enemyDatas_Limit.Count; i++)
        {
            if (usedIndices.Contains(i) || lockedIndexes.Contains(i))
            {
                // 선택된 인덱스나 잠금된 인덱스는 건너뜁니다.
                continue;
            }

            EnemyData data = enemyDatas_Limit[i];
            if (data.ID == 0) continue; // 빈 슬롯이면 건너뜀

            int kindID = GetKindID(data.ID);
            if (kindID == boughtKindID && (data.ID / 100) % 10 == 0) // 백의 자리 == 0인 경우
            {
                enemyDatas_Limit[i] = new EnemyData(); // 해당 적을 빈 슬롯으로 교체
            }
        }
    }
    
    #endregion

    #region 상점 리롤 로직
    public void RerollGoods(SourceType sourceType)
    {
        switch (sourceType)
        {
            case SourceType.Item:
                if (RerollCoinCheck())
                {
                    //RemoveLowerEnemiesOfMaxStar();

                    ShopGoodsInit(sourceType);

                    currentGameProgressDataManager.RemoveCoin(rerollNeedCoin);

                    Debug.Log("상단 품목 리롤");
                }


                break;

            case SourceType.Enemy:
                if (RerollCoinCheck())
                {
                    LoadBaseShopLists_Bottom(); // 품목 재설정

                    RemoveLowerEnemiesOfMaxStar();

                    ShopGoodsInit(sourceType);

                    currentGameProgressDataManager.RemoveCoin(rerollNeedCoin);

                    Debug.Log("하단 품목 리롤");
                }


                break;
        }

    }


    private void RemoveLowerEnemiesOfMaxStar()
    {
        HashSet<int> checkedKindIDs = new HashSet<int>();

        // enemyDatas_Limit에서 모든 kindID 전수조사 (중복 제거)
        for (int i = 0; i < enemyDatas_Limit.Count; i++)
        {
            EnemyData data = enemyDatas_Limit[i];
            if (data.ID == 0) continue; // 빈 슬롯은 건너뜀

            int kindID = GetKindID(data.ID);
            checkedKindIDs.Add(kindID);
        }

        // kindID별로 하위 적 제거
        foreach (int kindID in checkedKindIDs)
        {
            // 해당 kindID의 최고 성급 ID 구하기
            int highestStarID = GetHighestStarID(SourceType.Enemy, kindID);

            // 보유한 적들에서 최고 성급을 보유했는지 체크
            bool hasHighestStar = currentGameProgressDataManager.LoadToInventoryEnemySO().enemyList
                .Any(e => e.ID == highestStarID) ||
                currentGameProgressDataManager.LoadToPlacedEnemySO().enemyList
                .Any(e => e.ID == highestStarID);

            // 최고 성급을 보유한 적이 있으면, 해당 kindID의 1성 하위 적들을 모두 빈칸으로 전환
            if (hasHighestStar)
            {
                for (int j = 0; j < enemyDatas_Limit.Count; j++)
                {
                    EnemyData data = enemyDatas_Limit[j];
                    if (GetKindID(data.ID) == kindID && (data.ID / 100) % 10 == 0) // 1성 하위 적을 찾음
                    {
                        enemyDatas_Limit[j] = new EnemyData(); // 해당 적을 빈 슬롯으로 교체
                    }
                }
            }
        }
    }

    #endregion

    #region 상점 판매 로직

    public void InventoryWeaponSell(WeaponData weaponData, int index)
    {
        // 판매가 획득
        currentGameProgressDataManager.AddCoin(GetSellPrice(SourceType.Weapon, weaponData.ID));

        // 무기 제거
        currentGameProgressDataManager.RemoveWeaponFromInventoryToEmpty(index);
    }

    public void InventoryEnemySell(EnemyData enemyData, int index)
    {
        // 판매가 획득
        currentGameProgressDataManager.AddCoin(GetSellPrice(SourceType.Enemy, enemyData.ID));

        // 적 제거
        currentGameProgressDataManager.RemoveEnemyFromInventoryToEmpty(index);

        // 적 수량 재조정
        AddBackEnemyToLimitList(enemyData);

        // 로그
        GetRemainEnemyInfo();
    }

    public void PlacedEnemySell(EnemyData enemyData, int index)
    {
        // 판매가 획득
        currentGameProgressDataManager.AddCoin(GetSellPrice(SourceType.Enemy, enemyData.ID));

        // 적 제거
        currentGameProgressDataManager.RemoveEnemyFromPlacedToEmpty(index);

        // 적 수량 재조정
        AddBackEnemyToLimitList(enemyData);

        // 로그
        GetRemainEnemyInfo();
    }

    // 판매로 인한 적 수량 조정
    private void AddBackEnemyToLimitList(EnemyData soldEnemy)
    {
        int kindID = GetKindID(soldEnemy.ID);
        int rarity = soldEnemy.Enemy_Rarity;

        // 기본 적 찾기: 같은 kindID, 백의 자리 0, 성급 1
        EnemyData? baseEnemy = DataManager.Instance.SoContainer.enemyData.enemyList
            .FirstOrDefault(e =>
                GetKindID(e.ID) == kindID &&
                (e.ID / 100) % 10 == 0 &&
                e.Enemy_StarLevel == 1);

        if (baseEnemy == null)
        {
            Debug.LogWarning($"기본 적을 찾을 수 없습니다: kindID={kindID}");
            return;
        }

        Debug.Log($"충전될 기본 적<color=cyan>{baseEnemy}</color>");

        // kindID에 해당하는 최고 성급을 찾기
        int highestStarID = GetHighestStarID(SourceType.Enemy, kindID);
        int highestStarLevel = GetStarGradeFromID(highestStarID);  // 이게 진짜 성급!

        Debug.Log($"최고 성급 <color=cyan>{highestStarID}</color>");

        int maxCount;
        if (enemyBuyAbleMaxCount.TryGetValue(rarity, out maxCount))
        {
            int addCount = 0;

            // 최고 성급인 경우 최대 수량만큼 채운다
            if (soldEnemy.ID == highestStarID)
            {
                addCount = maxCount;
            }
            else
            {
                addCount = (int)Mathf.Pow(3, soldEnemy.Enemy_StarLevel - 1);
            }

            // 현재 리스트에서 해당 kindID인 1성 적의 개수 세기
            int currentCount = enemyDatas_Limit.Count(e =>
                GetKindID(e.ID) == kindID &&
                (e.ID / 100) % 10 == 0 &&
                e.Enemy_StarLevel == 1);

            // 최대 수량을 초과하지 않도록 계산
            int availableSpace = maxCount - currentCount;  // 추가 가능한 공간 계산
            addCount = Mathf.Min(addCount, availableSpace);  // 최대 수량 이상으로 추가되지 않도록

            // 빈 자리를 찾아서 추가
            for (int i = 0; i < addCount; i++)
            {
                int emptyIndex = enemyDatas_Limit.FindIndex(e => e.ID == 0);
                if (emptyIndex >= 0)
                {
                    enemyDatas_Limit[emptyIndex] = baseEnemy;
                }
                else
                {
                    // 빈 자리가 없으면 그냥 추가
                    enemyDatas_Limit.Add(baseEnemy);
                }
            }
        }
        else
        {
            Debug.LogWarning($"최대 수량 정보가 없습니다: rarity={rarity}");
        }
    }

    public int GetSellPrice(SourceType sourceType, int id) // 판매가 획득 TODO 판매가 공식 조정 필요
    {
        switch (sourceType)
        {
            case SourceType.Weapon:
                WeaponData weaponData = DataManager.Instance.SoContainer.weaponData.FindWeapon(id);
                int starWeaponGrade = GetStarGradeFromID(id);

                switch (starWeaponGrade)
                {
                    case 0: // 1성
                    case 1: // 2성
                    case 2: // 3성
                    case 3: // 4성
                    case 4: // 5성
                        return (int)weaponData.Weapon_Base_Price;
                        
                    default:
                        Debug.LogError($"잘못된 ID: {id}");
                        break;
                }
                break;

            case SourceType.Enemy:
                EnemyData enemyData = DataManager.Instance.SoContainer.enemyData.FindEnemy(id);
                int starEnemyGrade = GetStarGradeFromID(enemyData.ID);

                switch (starEnemyGrade)
                {
                    case 0: // 1성
                    case 1: // 2성
                    case 2: // 3성
                        return (int)enemyData.Enemy_Price;

                    default:
                        Debug.LogError($"잘못된 ID: {id}");
                        break;
                }
                break;
        }

        Debug.LogError("판매가 오류");
        return 0;
    }


    #endregion

    #region 상점 잠금 로직
    public void ShopTopLockActive(bool lockActive)
    {
        currentGameProgressDataManager.itemLockCheck = lockActive;
    }

    public void ShopBottomLockActive(bool lockActive)
    {
        currentGameProgressDataManager.enemyLockCheck = lockActive;
    }
    #endregion

    

    #region 성급 관련

    // 해당 ID가 상위 성급이 있는지 판별, 보유 개수 판별해서 상위 ID를 반환하는 통합 함수
    public int TryPromoteToHighestID(SourceType sourceType, int startID, int needCount)
    {
        int currentID = startID;

        while (true)
        {
            // 1. 상위 성급 ID가 존재하는지 확인
            int nextID = GetID_CheckHighStar(sourceType, currentID);
            if (nextID == 0)
            {
                // 상위 성급 없음 → 종료
                break;
            }

            // 2. 현재 ID가 needCount 이상 보유 중인지 확인
            if (!CheckID_StarLevelUpNeedCount(sourceType, currentID, needCount))
            {
                // 수량 부족 → 종료
                break;
            }

            // 3. 조건 만족 → 현재 ID 전부 제거
            RemoveSameIndex(sourceType, currentID);

            // 4. 다음 ID로 이동
            currentID = nextID;
        }

        return currentID;
    }


    // 성급 업그레이드 조건 체크 (품목 로드후 해당 ID에 따라 효과용?)
    public bool CanPromoteToHigherStar(SourceType sourceType, int id, int needCount)
    {
        // 1. 상위 성급 ID 찾기
        int higherStarID = GetID_CheckHighStar(sourceType, id);
        if (higherStarID == 0)
        {
            // 상위 성급이 없음
            return false;
        }

        // 2. 현재 ID 보유 수량 확인
        bool hasEnough = CheckID_StarLevelUpNeedCount(sourceType, id, needCount);
        return hasEnough;
    }







    // 해당 ID 성급 얻기
    int GetStarGradeFromID(int id)
    {
        return (id / 100) % 10;
    }

    // 해당 ID 동일 종류 판별용
    int GetKindID(int id)
    {
        int thousands = (id / 1000) * 1000;
        int tensAndOnes = id % 100;
        return thousands + tensAndOnes;
    }

    // 해당 ID 상위 성급 존재 ID 반환 (없으면 0)
    int GetID_CheckHighStar(SourceType sourceType, int id)
    {
        int starLevel = GetStarGradeFromID(id);
        int kindID = GetKindID(id);

        switch (sourceType)
        {
            case SourceType.Weapon:
                var weapons = DataManager.Instance.SoContainer.weaponData.weaponList;
                foreach (var weapon in weapons)
                {
                    if (GetKindID(weapon.ID) == kindID &&
                        GetStarGradeFromID(weapon.ID) > starLevel)
                    {
                        return weapon.ID;
                    }
                }
                break;

            case SourceType.Enemy:
                var enemies = DataManager.Instance.SoContainer.enemyData.enemyList;
                foreach (var enemy in enemies)
                {
                    if (GetKindID(enemy.ID) == kindID &&
                        GetStarGradeFromID(enemy.ID) > starLevel)
                    {
                        return enemy.ID;
                    }
                }
                break;
        }

        return 0;
    }

    // 해당 ID가 인벤 or 인벤+배치에 haveCount개 이상 가지고 있는지 판별
    bool CheckID_StarLevelUpNeedCount(SourceType sourceType, int id, int haveCount)
    {
        int count = 0;

        switch (sourceType)
        {
            case SourceType.Weapon:
                var weapons = currentGameProgressDataManager.LoadToInventoryWeaponSO().weaponList;
                count = weapons.Count(w => w.ID == id);
                break;

            case SourceType.Enemy:
                var enemies = currentGameProgressDataManager.LoadToInventoryEnemySO().enemyList;
                var placedenemies = currentGameProgressDataManager.LoadToPlacedEnemySO().enemyList;

                count = enemies.Concat(placedenemies).Count(e => e.ID == id);
                break;
        }

        return count >= haveCount;
    }

    void RemoveSameIndex(SourceType sourceType, int id)
    {
        switch (sourceType)
        {
            case SourceType.Weapon:

                var weapons = currentGameProgressDataManager.LoadToInventoryWeaponSO().weaponList;
                for (int i = weapons.Count - 1; i >= 0; i--)
                {
                    if (weapons[i].ID == id)
                    {
                        currentGameProgressDataManager.RemoveWeaponFromInventoryToEmpty(i);
                    }
                }
                break;

            case SourceType.Enemy:
                var enemies = currentGameProgressDataManager.LoadToInventoryEnemySO().enemyList;
                var placedenemies = currentGameProgressDataManager.LoadToPlacedEnemySO().enemyList;

                for (int i = enemies.Count - 1; i >= 0; i--)
                {
                    if (enemies[i].ID == id)
                    {
                        currentGameProgressDataManager.RemoveEnemyFromInventoryToEmpty(i);
                    }
                }

                for (int i = placedenemies.Count - 1; i >= 0; i--)
                {
                    if (placedenemies[i].ID == id)
                    {
                        currentGameProgressDataManager.RemoveEnemyFromPlacedToEmpty(i);
                    }
                }               

                break;
        }
    }



    int GetHighestStarID(SourceType sourceType, int kindID)
    {
        if (sourceType == SourceType.Enemy)
        {
            return DataManager.Instance.SoContainer.enemyData.enemyList
                .Where(e => GetKindID(e.ID) == kindID)
                .OrderByDescending(e => GetStarGradeFromID(e.ID))
                .Select(e => e.ID)
                .FirstOrDefault();
        }
        else // SourceType.Weapon
        {
            return DataManager.Instance.SoContainer.weaponData.weaponList
                .Where(w => GetKindID(w.ID) == kindID)
                .OrderByDescending(w => GetStarGradeFromID(w.ID))
                .Select(w => w.ID)
                .FirstOrDefault();
        }
    }




    #endregion


    #region 상점 레벨업 관련
    public void OnClick_ShopLevelUp()
    {
        if (currentGameProgressDataManager.GetShopLevel() < ShopItemLoader.maxShopLevel)
        {
            shopLevelUpPrice = GetShopLevelUpPrice();

            if (currentGameProgressDataManager.GetCoin() >= shopLevelUpPrice)
            {
                currentGameProgressDataManager.RemoveCoin(shopLevelUpPrice); // 코인 감소

                currentGameProgressDataManager.ShopLevelUp(); // 레벨업               
            }

            else
            {
                Debug.Log("골드 부족");
            }
        }

        else
        {
            Debug.Log("최대 레벨 도달");
        }
    }

    public int GetUnlockWeaponInventoryIndex()
    {
        int unlockIndex = 0; // 기본 해금 칸 (0부터 unlockIndex인덱스 까지 확인하는용)

        unlockIndex = unlockIndex + (currentGameProgressDataManager.GetShopLevel() / 2);

        return unlockIndex;
    }

    public int GetUnlockPlacedEnemyIndex()
    {
        int unlockIndex = 0; // 기본 해금 칸 (0부터 unlockIndex인덱스 까지 확인하는용)

        unlockIndex = unlockIndex + currentGameProgressDataManager.GetShopLevel() - 1;

        return unlockIndex;
    }

    #endregion

    
    

}
