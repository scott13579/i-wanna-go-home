using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public class GameProgressDataManager
{
    // DynamicCharacterData dynamicCharacterData;

    #region 보유 아이템 데이터
    // 보유 아이템 데이터
    public int coin { get; private set; } // 재화
    public List<ItemData> inventoryItems { get; private set; } = new(); // 보유 아이템
    public List<WeaponData> inventoryWeappons { get; private set; } = new(); // 보유 무기
    public List<EnemyData> inventoryMonsters { get; private set; } = new(); // 보유 적

    public List<EnemyData> placedEnemyDatas { get; private set; } = new(); // 배치한 적 데이터

    #endregion

    #region 회차 변동 데이터
    public int shopLevel { get; private set; } // 상점 레벨

    public int stageDifficultyLevel { get; private set; } // 승천 난이도 레벨

    #endregion


    // 스테이지 데이터
    //public List<ItemData> allItemList = new();
    //public List<MonsterData> allMonsterList = new();
    // 필요에 따라 추가 가능




   

    // 현재 플레이 중인 실시간 데이터 (HP 등)
    public CharacterRuntimeData characterRuntimeData { get; private set; }

    public GameProgressDataManager() 
    {
        coin = 0;
        shopLevel = 0;
        


        stageDifficultyLevel = 0;

        // TODO 다이나믹 so캐릭터 정보가 저장되있다면 currentCharacterData에 로드, 런타임 데이터 등록
    }

    // 캐릭터 데이터 원본 유지를 위해 다이나믹 SO로 별도 복사해서 사용
    public void SetCharacter(CharacterData characterData)
    {
        //dynamicCharacterData.LoadFrom(characterData); // 복사본에 데이터 저장

        //characterRuntimeData = new CharacterRuntimeData(
        //    dynamicCharacterData.characterName,
        //    dynamicCharacterData.health,
        //    dynamicCharacterData.attackPower
        //);
    }


    //ItemData FindItemByName(string itemKey) // 아이템 찾기
    //{
    //    return allItemList.Find(item => item.itemKey == itemKey);
    //}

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


