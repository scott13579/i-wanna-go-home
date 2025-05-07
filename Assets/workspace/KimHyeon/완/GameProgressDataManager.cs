using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;


[System.Serializable]
public class GameProgressData
{
    public int coin = 0;
    public int shopLevel = 1;
    public int stageDifficultyLevel = 0; // 승천 난이도 레벨
}


public class GameProgressDataManager
{
    // 런타임 캐릭터 정보를 저장할 SO 
    CharacterDataSO dynamicCharacterDataSO;
    // 플레이어 정보는 접근하기 용이하게 할당
    CharacterData currentCharacterData;
    
    #region 동적 데이터 : 인벤토리와 적 배치 SO (처음부터 게임 새로 시작 시 초기화)
    // 보유 아이템 데이터

    ItemDataSO inventoryItemDataSO;
    WeaponDataSO inventoryWeaponDataSO;
    EnemyDataSO inventoryEnemyDataSO;
    EnemyDataSO placedEnemyDataSO;
    EnemyDataSO DefaultEnemyDataSO;

    int weaponFullValue; // 보유 무기 최대 개수
    int enemyFullValue; // 보유 적 최대 개수

    #endregion


    #region 동적 데이터 : Json 방식 (처음부터 게임 새로 시작 시 초기화)

    GameProgressData data = new();
    
    #endregion


    public GameProgressDataManager() 
    {
        // SO 
        dynamicCharacterDataSO = Resources.Load<CharacterDataSO>("DynamicSO/DynamicCharacterDataSO");
        inventoryItemDataSO = Resources.Load<ItemDataSO>("DynamicSO/InventoryItemDataSO");
        inventoryWeaponDataSO = Resources.Load<WeaponDataSO>("DynamicSO/InventoryWeaponDataSO");
        inventoryEnemyDataSO = Resources.Load<EnemyDataSO>("DynamicSO/InventoryEnemyDataSO");
        placedEnemyDataSO = Resources.Load<EnemyDataSO>("DynamicSO/PlacedEnemyDataSO");
        DefaultEnemyDataSO = Resources.Load<EnemyDataSO>("DynamicSO/DefaultEnemyDataSO");

        weaponFullValue = 6;
        enemyFullValue = 10;

    }

    public async Task InitAsync()
    {
        await AllSOLoad();         // 비동기 SO 로드
        RunTimeDataLoadJson();     // Json 로드
    }


    #region SO 데이터 유지 관련 

    public async Task AllSOLoad()
    {
        // TODO 새로운 게임일때 초기화 하는부분 필요

        // 기존에 다이나믹 csv로 저장된 목록 로드해서 각 SO에 등록

        Debug.Log("다이나믹 데이터 로드 중..");
        await DataManager.Instance.LoadAllRuntimeDataFromCSVAsync();
        Debug.Log("다이나믹 데이터 로드 완료");
    }

    // 모든 동적 SO 데이터 저장 (변동시) ex) 아이템 구매 등
    public async Task AllSOSave()
    {
        // TODO 다이나믹 SO 변동 시 호출시키기
        
        // 게임중에 동적 SO 내용이 변경된다면 다이나믹 CSV로 내보내기

        Debug.Log("다이나믹 데이터 저장 중..");
        await DataManager.Instance.SaveAllRuntimeDataToCSVAsync();
        Debug.Log("다이나믹 데이터 저장 완료");
    }

    // 처음 부터 시작 시 모든 다이나믹 데이터 초기화
    public async Task ResetAllDynamicData()
    {
        await DataManager.Instance.ResetAllRuntimeDataAsync();

        dynamicCharacterDataSO.characterList.Clear();
        inventoryItemDataSO.itemList.Clear();
        inventoryWeaponDataSO.weaponList.Clear();
        inventoryEnemyDataSO.enemyList.Clear();
        placedEnemyDataSO.enemyList.Clear();

        data = new GameProgressData(); // 진행 데이터 초기화
        JsonDataHandler.Save(data, "gameProgressData");
    }


    #endregion

    #region 동적 데이터 : 플레이어 데이터 세팅
    // 캐릭터 데이터 원본 유지를 위해 다이나믹 SO로 별도 복사해서 사용
    public void SetCharacter(CharacterData characterData)
    {
        if (currentCharacterData == null) // 저장된 캐릭터 정보가 없을때
        {
            // SO 방식 캐릭터 정보 관리 생성
            CharacterData cloneData = new CharacterData
            {
                ID = characterData.ID,
                Character_Name = characterData.Character_Name,
                Character_Info = characterData.Character_Info,
                Character_Health = characterData.Character_Health,
                Character_Move_Speed = characterData.Character_Move_Speed,
                Character_Attack_Speed = characterData.Character_Attack_Speed,
                Character_Attack_Power = characterData.Character_Attack_Power,
                Character_Range = characterData.Character_Range,
                Character_Default_Weapon = characterData.Character_Default_Weapon
            };

            dynamicCharacterDataSO.characterList.Add(cloneData);
            currentCharacterData = dynamicCharacterDataSO.FindCharacter(cloneData.ID);

        }

    }

   

    #endregion

    #region 동적 플레이어 데이터 변동 관련 기능들


    
    public CharacterData LoadToDynamicCharacterData() // 캐릭터 정보 로드 (참조방식이라 리턴받아서 수정하면 바로 적용)
    {
        return currentCharacterData;
    }

    // currentCharacterData 직접 수정하는 방식으로 사용


    //public void TakeDamage(int damage) // 피해 받기
    //{
    //    currentHp = Mathf.Max(0, currentHp - damage);
    //}

    //public void Heal(int amount) // 회복
    //{
    //    currentHp = Mathf.Min(maxHp, currentHp + amount);
    //}

    //public void UpdateAttackPower(float attackPowerPlus) // 캐릭터 공격력 증가
    //{
    //    attackPower += attackPowerPlus;
    //}

    //public void SetMaxHp(int newMaxHp) // 최대 체력 증가
    //{
    //    maxHp = newMaxHp;
    //    currentHp = Mathf.Min(currentHp, maxHp); // 현재 HP가 maxHp를 초과하지 않도록 설정
    //}

    #endregion

    #region 동적 데이터 저장 기능들
    public void ItemCreate_In_Inventory(ItemData itemData)
    {
        // 아이템 amount 중첩 기능 추가
        var existing = inventoryItemDataSO.itemList.FirstOrDefault(i => i.ID == itemData.ID);
        if (existing != null)
        {
            // TODO amount 해더 추가후 -> existing.Amount += itemData.Amount; // Amount 프로퍼티가 있다면
        }
        else
        {
            // 아이템을 전용 인벤토리 SO에 추가
            ItemData cloneData = new ItemData
            {
                ID = itemData.ID,
                Item_Name = itemData.Item_Name,
                Item_Info = itemData.Item_Info,
                Item_Base_Price = itemData.Item_Base_Price,
                Item_Rarity = itemData.Item_Rarity,
                Item_Stat = itemData.Item_Stat,
                Item_Effect = itemData.Item_Effect
            };

            // ID == 0인 빈칸 찾아서 덮어쓰기
            bool inserted = false;
            for (int i = 0; i < inventoryItemDataSO.itemList.Count; i++)
            {
                if (inventoryItemDataSO.itemList[i].ID == 0)
                {
                    inventoryItemDataSO.itemList[i] = cloneData;
                    inserted = true;
                    break;
                }
            }

            if (!inserted)
            {
                inventoryItemDataSO.itemList.Add(cloneData);
            }
        }
    }
    

    public void WeaponCreate_In_Inventory(WeaponData weaponData)
    {
        // 무기를 전용 인벤토리 SO에 추가
        WeaponData cloneData = new WeaponData
        {
            ID = weaponData.ID,
            Weapon_Name = weaponData.Weapon_Name,
            Weapon_Info = weaponData.Weapon_Info,
            Weapon_Category = weaponData.Weapon_Category,
            Weapon_Subcategory = weaponData.Weapon_Subcategory,
            Weapon_Base_Price = weaponData.Weapon_Base_Price,
            Weapon_Rarity = weaponData.Weapon_Rarity,
            Weapon_Attack_Multiplier = weaponData.Weapon_Attack_Multiplier,
            Weapon_Attack_Speed_Multiplier = weaponData.Weapon_Attack_Speed_Multiplier,
            Weapon_Range_Multiplier = weaponData.Weapon_Range_Multiplier,
            Weapon_Effect = weaponData.Weapon_Effect
        };

        bool inserted = false;
        for (int i = 0; i < inventoryWeaponDataSO.weaponList.Count; i++)
        {
            if (inventoryWeaponDataSO.weaponList[i].ID == 0)
            {
                inventoryWeaponDataSO.weaponList[i] = cloneData;
                inserted = true;
                break;
            }
        }

        if (!inserted)
        {
            inventoryWeaponDataSO.weaponList.Add(cloneData);
        }
    }

    public void EnemyCreate_In_Inventory(EnemyData enemyData)
    {
        // 적을 전용 인벤토리 SO에 추가
        EnemyData cloneData = new EnemyData
        {
            ID = enemyData.ID,
            Enemy_Name = enemyData.Enemy_Name,
            Enemy_Info = enemyData.Enemy_Info,
            Enemy_Rarity = enemyData.Enemy_Rarity,
            Enemy_Price = enemyData.Enemy_Price,
            Enemy_Type = enemyData.Enemy_Type,
            Enemy_Trait = enemyData.Enemy_Trait,
            Enemy_Effect = enemyData.Enemy_Effect,
            Enemy_Health = enemyData.Enemy_Health,
            Enemy_Move_Speed = enemyData.Enemy_Move_Speed,
            Enemy_Attack_Power = enemyData.Enemy_Attack_Power,
            Enemy_Respawn_Interval = enemyData.Enemy_Respawn_Interval,
            Enemy_Gold_Drop = enemyData.Enemy_Gold_Drop,
            Enemy_Two_Star_Effect = enemyData.Enemy_Two_Star_Effect,
            Enemy_Three_Star_Effect = enemyData.Enemy_Three_Star_Effect
        };

        bool inserted = false;
        for (int i = 0; i < inventoryEnemyDataSO.enemyList.Count; i++)
        {
            if (inventoryEnemyDataSO.enemyList[i].ID == 0)
            {
                inventoryEnemyDataSO.enemyList[i] = cloneData;
                inserted = true;
                break;
            }
        }

        if (!inserted)
        {
            inventoryEnemyDataSO.enemyList.Add(cloneData);
        }
    }

    public void EnemyCreate_In_BattlePlaced(EnemyData enemyData)
    {
        // 적을 전용 적 배치공간 SO에 추가
        EnemyData cloneData = new EnemyData
        {
            ID = enemyData.ID,
            Enemy_Name = enemyData.Enemy_Name,
            Enemy_Info = enemyData.Enemy_Info,
            Enemy_Rarity = enemyData.Enemy_Rarity,
            Enemy_Price = enemyData.Enemy_Price,
            Enemy_Type = enemyData.Enemy_Type,
            Enemy_Trait = enemyData.Enemy_Trait,
            Enemy_Effect = enemyData.Enemy_Effect,
            Enemy_Health = enemyData.Enemy_Health,
            Enemy_Move_Speed = enemyData.Enemy_Move_Speed,
            Enemy_Attack_Power = enemyData.Enemy_Attack_Power,
            Enemy_Respawn_Interval = enemyData.Enemy_Respawn_Interval,
            Enemy_Gold_Drop = enemyData.Enemy_Gold_Drop,
            Enemy_Two_Star_Effect = enemyData.Enemy_Two_Star_Effect,
            Enemy_Three_Star_Effect = enemyData.Enemy_Three_Star_Effect
        };

        bool inserted = false;
        for (int i = 0; i < placedEnemyDataSO.enemyList.Count; i++)
        {
            if (placedEnemyDataSO.enemyList[i].ID == 0)
            {
                placedEnemyDataSO.enemyList[i] = cloneData;
                inserted = true;
                break;
            }
        }

        if (!inserted)
        {
            placedEnemyDataSO.enemyList.Add(cloneData);
        }
    }

    public void EnemyCreate_In_DefaultEnemy(EnemyData enemyData)
    {
        // 적을 전용 적 배치공간 SO에 추가
        EnemyData cloneData = new EnemyData
        {
            ID = enemyData.ID,
            Enemy_Name = enemyData.Enemy_Name,
            Enemy_Info = enemyData.Enemy_Info,
            Enemy_Rarity = enemyData.Enemy_Rarity,
            Enemy_Price = enemyData.Enemy_Price,
            Enemy_Type = enemyData.Enemy_Type,
            Enemy_Trait = enemyData.Enemy_Trait,
            Enemy_Effect = enemyData.Enemy_Effect,
            Enemy_Health = enemyData.Enemy_Health,
            Enemy_Move_Speed = enemyData.Enemy_Move_Speed,
            Enemy_Attack_Power = enemyData.Enemy_Attack_Power,
            Enemy_Respawn_Interval = enemyData.Enemy_Respawn_Interval,
            Enemy_Gold_Drop = enemyData.Enemy_Gold_Drop,
            Enemy_Two_Star_Effect = enemyData.Enemy_Two_Star_Effect,
            Enemy_Three_Star_Effect = enemyData.Enemy_Three_Star_Effect
        };

        DefaultEnemyDataSO.enemyList.Add(cloneData);
    }
   
    
    /// <summary>
    /// shopLevel에 따라 몬스터를 랜덤 뽑아 DefaultEnemyDataSO.enemyList에 추가합니다.
    /// LINQ 없이 전부 for/foreach로만 구현.
    /// </summary>
    public void GetEnemiesForLevel()
    {
        // 1) 레벨 클램프
        data.shopLevel = Mathf.Clamp(data.shopLevel, 1, 10);

        // 2) 개수: 3
        int count = 3;

        // 3) enemyDataList 가져오기
        List<EnemyData> enemyDataList = DataManager.Instance.SoContainer.enemyData.enemyList;
        
        // 4) RemoveDefaultEnemy 초기화
        for (int i = DefaultEnemyDataSO.enemyList.Count - 1; i >= 0; i--)
            RemoveDefaultEnemy(i);

        // 5) 레어도별 후보 풀 생성
        var byRarity = new Dictionary<int, List<EnemyData>>();
        for (int i = 0; i < enemyDataList.Count; i++)
        {
            EnemyData e = enemyDataList[i];
            int r = e.Enemy_Rarity;
            if (!byRarity.ContainsKey(r))
                byRarity[r] = new List<EnemyData>();
            byRarity[r].Add(e);
        }

        // 6) 뽑힌 몹 ID 기록용 (풀 제거용)
        var selectedIds = new HashSet<int>();

        // 7) count번 반복
        for (int i = 0; i < count; i++)
        {
            // 4-1) 희귀도 뽑기 (Weighted Random)
            float roll = Random.value;
            float cum = 0f;
            int pickedRarity = 5; // 기본값
            for (int r = 1; r <= 5; r++)
            {
                cum += ShopItemLoader.rarityChances[data.shopLevel - 1, r - 1];
                if (roll < cum)
                {
                    pickedRarity = r;
                    break;
                }
            }

            // 4-2) 해당 레어도 후보 풀 가져오기
            List<EnemyData> pool;
            if (byRarity.ContainsKey(pickedRarity))
                pool = byRarity[pickedRarity];
            else
                pool = null;

            // 4-3) 뽑아야 할 적이 남아 있는지 체크
            if (pool == null || pool.Count == 0)
            {
                Debug.Log($"희귀도{pickedRarity} 풀에 남은 적이 없습니다.");
                i--;            // 이 횟수는 건너뛰고
                continue;      // for문의 다음 루프로
            }

            // 4-4) 이미 선택된 ID 제거
            int removed = pool.RemoveAll(e => selectedIds.Contains(e.ID));
            if (pool.Count == 0)
            {
                Debug.Log($"희귀도{pickedRarity} 중복제거 후 풀 소진.");
                i--;
                continue;
            }

            // 4-5) 랜덤으로 한 마리 고르고, 풀에서 영구 제거
            int idx = Random.Range(0, pool.Count);
            EnemyData choice = pool[idx];
            pool.RemoveAt(idx);

            // 4-6) 기록 및 생성 호출
            selectedIds.Add(choice.ID);
            Debug.Log($"선택된 적: {choice.Enemy_Name} (Rarity {pickedRarity})");
            EnemyCreate_In_DefaultEnemy(choice);
        }
    }
    
    #endregion

    #region 동적 데이터 제거 기능들

    public void RemoveItemFromInventory(int index)
    {
        if (index < 0 || index >= inventoryItemDataSO.itemList.Count) return;

        inventoryItemDataSO.itemList.RemoveAt(index);

        //// TODO amount 해더 생기면 대체
        //if (inventoryItemDataSO.itemList[index].Item_Stat.amount > 1)
        //{
        //    inventoryItemDataSO.itemList[index].Item_Stat.amount--;
        //}
        //else
        //{
        //    inventoryItemDataSO.itemList.RemoveAt(index);
        //}
    }

    public void RemoveWeaponFromInventory(int index)
    {
        if (index < 0 || index >= inventoryWeaponDataSO.weaponList.Count) return;

        inventoryWeaponDataSO.weaponList.RemoveAt(index);
    }

    public void RemoveEnemyFromInventory(int index)
    {
        if (index < 0 || index >= inventoryEnemyDataSO.enemyList.Count) return;

        inventoryEnemyDataSO.enemyList.RemoveAt(index);
    }

    public void RemovePlacedEnemy(int index)
    {
        if (index < 0 || index >= placedEnemyDataSO.enemyList.Count) return;

        placedEnemyDataSO.enemyList.RemoveAt(index);
    }
    
    public void RemoveDefaultEnemy(int index)
    {
        if (index < 0 || index >= DefaultEnemyDataSO.enemyList.Count)
        {
            return;
        }

        DefaultEnemyDataSO.enemyList.RemoveAt(index);
    }

    #endregion


    #region 동적 데이터 로드 기능들

    public ItemDataSO LoadToInventoryItemSO()
    {
        return inventoryItemDataSO;
    }

    public WeaponDataSO LoadToInventoryWeaponSO()
    {
        return inventoryWeaponDataSO;
    }

    public EnemyDataSO LoadToInventoryEnemySO()
    {
        return inventoryEnemyDataSO;
    }

    public EnemyDataSO LoadToPlacedEnemySO()
    {
        return placedEnemyDataSO;
    }
    
    public EnemyDataSO LoadToDefaultEnemyDataSO()
    {
        return DefaultEnemyDataSO;
    }

    public bool InventoryFullCheck_Weapon()
    {
        int filledCount = 0;
        foreach (var weapon in inventoryWeaponDataSO.weaponList)
        {
            if (weapon.ID != 0)
                filledCount++;
        }
        return filledCount >= weaponFullValue;
    }

    public bool InventoryFullCheck_Enemy()
    {
        int filledCount = 0;
        foreach (var enemy in inventoryEnemyDataSO.enemyList)
        {
            if (enemy.ID != 0)
                filledCount++;
        }
        return filledCount >= enemyFullValue;
    }

    #endregion




    #region Json 동적 데이터 관련

    public void ShopLevelUp()
    {
        // 상점 레벨업
        data.shopLevel++;
        JsonDataHandler.Save(data, "gameProgressData");
    }


    public void AddCoin(int amount)
    {
        data.coin += amount;
        JsonDataHandler.Save(data, "gameProgressData");
    }

    public int GetCoin() { RunTimeDataLoadJson();  return data.coin; }

    public int GetShopLevel() { RunTimeDataLoadJson(); return data.shopLevel; }

    void RunTimeDataLoadJson()
    {
        data = JsonDataHandler.Load<GameProgressData>("gameProgressData");
    }


    #endregion
}


