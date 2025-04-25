using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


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



    #endregion


    #region 동적 데이터 : Json 방식 (처음부터 게임 새로 시작 시 초기화)
    public int coin { get; private set; } // 재화
       
    public int shopLevel { get; private set; } // 상점 레벨

    public int stageDifficultyLevel { get; private set; } // 승천 난이도 레벨

    #endregion


    public GameProgressDataManager() 
    {
        // SO 
        dynamicCharacterDataSO = Resources.Load<CharacterDataSO>("DynamicSO/DynamicCharacterDataSO");
        inventoryItemDataSO = Resources.Load<ItemDataSO>("DynamicSO/InventoryItemDataSO");
        inventoryWeaponDataSO = Resources.Load<WeaponDataSO>("DynamicSO/InventoryWeaponDataSO");
        inventoryEnemyDataSO = Resources.Load<EnemyDataSO>("DynamicSO/InventoryEnemyDataSO");
        placedEnemyDataSO = Resources.Load<EnemyDataSO>("DynamicSO/PlacedEnemyDataSO");

        // 다이나믹 so캐릭터 정보가 저장되있다면 currentCharacterData에 로드, 런타임 데이터 등록
        AllSOInfoLoad();



        // Json
        coin = 0;
        shopLevel = 0;
        stageDifficultyLevel = 0;

    }


    #region SO 데이터 유지 관련 

    public void AllSOInfoLoad()
    {
        // TODO 새로운 게임이 아니라면 기존에 다이나믹 csv로 저장된 목록 불러오기
        
        // 로드해서 각 SO에 등록

    }

    // 모든 동적 SO 데이터 저장 (변동시) ex) 아이템 구매 등
    public void AllSOInfoSave()
    {
        // TODO 게임중에 동적 SO 내용이 변경된다면 다이나믹 CSV로 내보내기
    }

    // TODO (처음 부터 시작 시 초기화 하는 기능 필요)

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

        inventoryItemDataSO.itemList.Add(cloneData);
    }
    // TODO 아이템 amount 중첩 기능 추가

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

        inventoryWeaponDataSO.weaponList.Add(cloneData);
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

        inventoryEnemyDataSO.enemyList.Add(cloneData);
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

        placedEnemyDataSO.enemyList.Add(cloneData);
    }

    // TODO 제거 기능 추가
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

    #endregion

    public void ShopLevelUp()
    {
        // 상점 레벨업
    }


    public void AddCoin(int amount)
    {
        coin += amount;
    }

    public void AddItem(string itemKey, int amount) // 인벤에 특정 아이템 추가
    {
        //if (amount <= 0)
        //{
        //    Debug.LogWarning("아이템 수량은 1 이상이어야 합니다.");
        //    return;
        //}

        //var item = FindItemByName(itemKey);
        //if (item == null)
        //{
        //    Debug.LogWarning($"'{itemKey}'이라는 이름의 아이템을 찾을 수 없습니다.");
        //    return;
        //}

        //var slot = inventoryItems.Find(s => s.item == item);
        //if (slot != null)
        //{
        //    slot.AddAmount(amount);
        //}
        //else
        //{
        //    inventoryItems.Add(new InventorySlot(item, amount));
        //}
    }

    public void RemoveItem(string itemKey, int amount) // 인벤에서 특정 아이템 버리기
    {
        //if (string.IsNullOrEmpty(itemKey) || amount <= 0)
        //{
        //    Debug.LogWarning("유효하지 않은 아이템 이름 또는 수량입니다.");
        //    return;
        //}

        //var item = FindItemByName(itemKey);
        //if (item == null)
        //{
        //    Debug.LogWarning($"'{itemKey}'이라는 이름의 아이템을 찾을 수 없습니다.");
        //    return;
        //}

        //var slot = inventoryItems.Find(s => s.item == item);
        //if (slot != null)
        //{
        //    if (slot.amount < amount)
        //    {
        //        Debug.LogWarning("보유 수량보다 많은 수량을 제거하려고 합니다.");
        //        return;
        //    }

        //    slot.RemoveAmount(amount);

        //    if (slot.amount == 0)
        //    {
        //        inventoryItems.Remove(slot);
        //    }
        //}
        //else
        //{
        //    Debug.LogWarning("해당 아이템이 존재하지 않습니다.");
        //}
    }

    public void UseConsumable(string itemKey) // 소모품 사용
    {
        //if (string.IsNullOrEmpty(itemKey))
        //{
        //    Debug.LogWarning("아이템 이름이 비어 있습니다.");
        //    return;
        //}

        //var item = FindItemByName(itemKey) as ConsumableData;
        //if (item == null)
        //{
        //    Debug.LogWarning($"'{itemKey}'이라는 이름의 소모품을 찾을 수 없습니다.");
        //    return;
        //}

        //var slot = inventoryItems.Find(s => s.item == item);
        //if (slot == null || slot.amount <= 0)
        //{
        //    Debug.LogWarning("소모품이 인벤토리에 없습니다.");
        //    return;
        //}

        //characterRuntimeData.Heal(Mathf.RoundToInt(item.hpRestoreValue));
        //slot.RemoveAmount(1);

        //if (slot.amount == 0)
        //{
        //    inventoryItems.Remove(slot);
        //}

        //Debug.Log($"{item.itemKey}을(를) 사용하여 HP를 회복했습니다.");
    }
}


