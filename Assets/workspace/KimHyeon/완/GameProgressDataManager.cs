using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;


[System.Serializable]
public class GameProgressData
{
    public int coin = 500; // 플레이 중인 게임 재화
    public int shopLevel = 1; // 플레이 중인 게임 상점 레벨
    public int stageDifficultyLevel = 0; // 플레이 중인 게임 승천 레벨
    public int lastPlayedStage = 20; // 가장 최근 스테이지 저장 (스테이지 마다 변동)
    public float currentPlayerHP = 0;
    public int killCount = 0; // 가장 최근 스테이지 적 킬수 (스테이지 마다 초기화)
}


public class GameProgressDataManager
{
    // 런타임 캐릭터 정보를 저장할 SO 
    CharacterDataSO dynamicCharacterDataSO;
    // 플레이어 정보는 접근하기 용이하게 할당
    public CharacterData currentCharacterData;
    public int StageDifficultyLevel => data.stageDifficultyLevel;
    CharacterData selectedBaseCharacterData;

    #region 동적 데이터 : 인벤토리와 적 배치 SO (처음부터 게임 새로 시작 시 초기화)
    // 보유 아이템 데이터

    ItemDataSO inventoryItemDataSO;
    WeaponDataSO inventoryWeaponDataSO;
    EnemyDataSO inventoryEnemyDataSO;
    EnemyDataSO placedEnemyDataSO;
    EnemyDataSO DefaultEnemyDataSO;

    CharacterStats characterStats; //캐릭터 스탯을 적용하기위한 클래스

    int weaponFullValue; // 보유 무기 최대 개수
    int enemyFullValue; // 보유 적 최대 개수

    #endregion


    #region 동적 데이터 : Json 방식 (처음부터 게임 새로 시작 시 초기화)

    GameProgressData data = new();

    #endregion



    int coin;
    int killCount;
    int currentPlayerHp;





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

        coin = 0;
        killCount = 0;
    }

    public async Task InitAsync()
    {
        await AllSOLoad();         // 비동기 SO 로드
        RunTimeDataLoadJson();     // Json 로드
    }


    #region SO 데이터 유지 관련 

    public async Task AllSOLoad()
    {
        // 기존에 다이나믹 csv로 저장된 목록 로드해서 각 SO에 등록

        Debug.Log("다이나믹 데이터 로드 중..");
        await DataManager.Instance.LoadAllRuntimeDataFromCSVAsync();
        Debug.Log("<color=cyan>다이나믹 데이터 로드 완료</color>");
    }

    // 모든 동적 SO 데이터 저장 (변동시) ex) 아이템 구매 등
    public async Task AllSOSave()
    {
        // 게임중에 동적 SO 내용이 변경된다면 다이나믹 CSV로 내보내기

        Debug.Log("다이나믹 데이터 저장 중..");
        await DataManager.Instance.SaveAllRuntimeDataToCSVAsync();
        Debug.Log("<color=cyan>다이나믹 데이터 저장 완료</color>");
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
                Character_Default_Weapon_ID = characterData.Character_Default_Weapon_ID
            };

            dynamicCharacterDataSO.characterList.Add(cloneData);

            CharacterData cloneData2 = new CharacterData
            {
                ID = characterData.ID,
                Character_Name = characterData.Character_Name,
                Character_Info = characterData.Character_Info,
                Character_Health = characterData.Character_Health,
                Character_Move_Speed = characterData.Character_Move_Speed,
                Character_Attack_Speed = characterData.Character_Attack_Speed,
                Character_Attack_Power = characterData.Character_Attack_Power,
                Character_Range = characterData.Character_Range,
                Character_Default_Weapon_ID = characterData.Character_Default_Weapon_ID
            };
            dynamicCharacterDataSO.characterList.Add(cloneData2);
            currentCharacterData = dynamicCharacterDataSO.characterList[0];
            selectedBaseCharacterData = dynamicCharacterDataSO.characterList[1];

            characterStats = new CharacterStats(currentCharacterData);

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
        // 아이템 amount 중첩 기능
        var existing = inventoryItemDataSO.itemList.FirstOrDefault(i => i.ID == itemData.ID);
        if (existing != null)
        {
             existing.Item_Amount++;
        }
        else
        {
            // 아이템을 전용 인벤토리 SO에 추가
            ItemData cloneData = new ItemData(itemData);

            // ID == 0인 빈칸 찾아서 덮어쓰기
            bool inserted = false;
            for (int i = 0; i < inventoryItemDataSO.itemList.Count; i++)
            {
                if (inventoryItemDataSO.itemList[i].ID == 0)
                {
                    inventoryItemDataSO.itemList[i] = cloneData;
                    inventoryItemDataSO.itemList[i].Item_Amount++;
                    inserted = true;
                    break;
                }
            }

            if (!inserted)
            {
                inventoryItemDataSO.itemList.Add(cloneData);
                cloneData.Item_Amount++;
            }
        }
    }
    

    public void WeaponCreate_In_Inventory(WeaponData weaponData)
    {
        // 무기를 전용 인벤토리 SO에 추가
        WeaponData cloneData = new WeaponData(weaponData);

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
        EnemyData cloneData = new EnemyData(enemyData);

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
        EnemyData cloneData = new EnemyData(enemyData);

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
        EnemyData cloneData = new EnemyData(enemyData);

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
            if (enemyDataList[i].ID > 4000 && enemyDataList[i].ID < 4100)
            {
                EnemyData e = enemyDataList[i];
                int r = e.Enemy_Rarity;
                if (!byRarity.ContainsKey(r))
                    byRarity[r] = new List<EnemyData>();
                byRarity[r].Add(e);
            }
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
            //Debug.Log($"선택된 적: {choice.Enemy_Name} (Rarity {pickedRarity})");
            EnemyCreate_In_DefaultEnemy(choice);
        }
    }
    
    #endregion

    #region 동적 데이터 제거 기능들

    public void RemoveItemFromInventory(int index)
    {
        if (index < 0 || index >= inventoryItemDataSO.itemList.Count) return;

        //inventoryItemDataSO.itemList.RemoveAt(index);

        if (inventoryItemDataSO.itemList[index].Item_Amount > 1)
        {
            inventoryItemDataSO.itemList[index].Item_Amount--;
        }
        else
        {
            inventoryItemDataSO.itemList.RemoveAt(index);
        }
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

    #region 동적 데이터 인벤 빈칸 추가

    public void RemoveWeaponFromInventoryToEmpty(int index)
    {
        if (index < 0 || index >= inventoryWeaponDataSO.weaponList.Count) return;

        inventoryWeaponDataSO.weaponList[index] = new WeaponData();
    }

    public void RemoveEnemyFromInventoryToEmpty(int index)
    {
        if (index < 0 || index >= inventoryEnemyDataSO.enemyList.Count) return;

        inventoryEnemyDataSO.enemyList[index] = new EnemyData();
    }

    public void RemoveEnemyFromPlacedToEmpty(int index)
    {
        if (index < 0 || index >= placedEnemyDataSO.enemyList.Count) return;

        placedEnemyDataSO.enemyList[index] = new EnemyData();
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

    public CharacterStats LoadToCharacterStats()
    {
        return characterStats;
    }


    public bool InventoryFullCheck_Weapon()
    {
        return GetWeaponInventoryCount() >= weaponFullValue;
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

    public int GetWeaponInventoryCount()
    {
        int filledCount = 0;
        foreach (var weapon in inventoryWeaponDataSO.weaponList)
        {
            if (weapon.ID != 0)
                filledCount++;
        }
        return filledCount;
    }


    #endregion




    #region Json 동적 데이터 관련

    public void StageJsonSave()
    {
        data.coin += coin;
        data.killCount += killCount;

        JsonDataHandler.Save(data, "gameProgressData");

        coin = 0;
        killCount = 0;
        //currentPlayerHp = (int)GetCurrentPlayerHP();
    }

    public void ShopLevelUp() // 상점 레벨업
    {
        data.shopLevel++;
        if (data.shopLevel > ShopItemLoader.maxShopLevel) // 예외처리
            data.shopLevel = ShopItemLoader.maxShopLevel;
        JsonDataHandler.Save(data, "gameProgressData");
    }

    public void AddCoin(int amount) // 코인 증가 (스테이지 상점 재화)
    {
        coin++;
        
        TryUpdateCoinUI();
    }

    public void RemoveCoin(int amount) // 코인 감소 (스테이지 상점 재화)
    {
        data.coin -= amount;
        Debug.Log($"남은 코인: {data.coin}");
        if(data.coin < 0)  // 예외처리
            data.coin = 0;
        JsonDataHandler.Save(data, "gameProgressData");
        TryUpdateCoinUI();
    }
    
    private void TryUpdateCoinUI()
    {
        if (UIManager.Instance != null && UIManager.Instance.CoinUI != null)
        {
            //Debug.Log("Coin UI Controller 연결");
            UIManager.Instance.CoinUI.UpdateCoin();
        }
        else
        {
            //Debug.Log("Coin UI Controller 연결 실패");
        }
    }

    public void LastPlayedStageRecord(int stage) // 마지막으로 플레이한 스테이지 기록 (이어하기용)
    {
        data.lastPlayedStage = stage;
        JsonDataHandler.Save(data, "gameProgressData");
    }

    public void KillCountPlus() // 스테이지 킬수 증가
    {
        killCount++;
    }

    public void KillCountReset() // 스테이지 킬수 리셋 (스테이지 종료 시)
    {
        data.killCount = 0;
        JsonDataHandler.Save(data, "gameProgressData");
    }

    public void AddCurrentPlayerHP(int amount) // 플레이어 현재 체력 증가
    {
        data.currentPlayerHP += amount;
        JsonDataHandler.Save(data, "gameProgressData");
    }

    public void RemoveCurrentPlayerHP(int amount) // 플레이어 현재 체력 감소
    {
        data.currentPlayerHP -= amount;
        if (data.currentPlayerHP < 0)  // 예외처리
            data.currentPlayerHP = 0;
        JsonDataHandler.Save(data, "gameProgressData");
    }

    public void SetCurrentPlayerHP(float amount) // 플레이어 현재 체력 수정
    {
        data.currentPlayerHP = amount;
        JsonDataHandler.Save(data, "gameProgressData");
    }


    public int GetShopLevel() { RunTimeDataLoadJson(); return data.shopLevel; } // 상점 레벨 확인


    public int GetCoin() { RunTimeDataLoadJson();  return data.coin; } // 코인 확인

    public int GetStageCoin() { return coin; } // 스테이지 코인 확인

    public int GetDifficulty() { RunTimeDataLoadJson(); return data.stageDifficultyLevel;  } 

    public float GetCurrentPlayerHP() { RunTimeDataLoadJson();  return data.currentPlayerHP; }


    public int GetRecentSavedStageCount() { RunTimeDataLoadJson(); return data.lastPlayedStage; } // 플레이한 가장 마지막 스테이지 확인 (이어하기용)


    public int GetKillCount() { RunTimeDataLoadJson(); return data.killCount; } // 킬 카운트 확인





    void RunTimeDataLoadJson() // 동적 데이터 로드
    {
        data = JsonDataHandler.Load<GameProgressData>("gameProgressData");
    }


    #endregion










    [Header("상점 잠금 관련")]
    public List<(ShopManager.SourceType sourceType, int index)> lockedItems = new();
    public List<(ShopManager.SourceType sourceType, int index)> lockedEnemys = new();
    public bool itemLockCheck;
    public bool enemyLockCheck;



}


