using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public class InventorySlot
{
    public ItemData item { get; private set; }
    public int amount { get; private set; }

    public InventorySlot(ItemData item, int amount)
    {
        this.item = item;
        this.amount = amount;
    }

    public void AddAmount(int value)
    {
        amount += value;
    }

    public void RemoveAmount(int value)
    {
        amount = Mathf.Max(0, amount - value); // 음수로 내려가지 않도록
    }
}

public class GameProgressData
{
    // 보유 아이템 데이터
    public int coin { get; private set; } // 재화
    public List<InventorySlot> inventoryItems { get; private set; } // 보유 아이템(가방)


    // 스테이지 데이터
    public int stageDifficultyLevel { get; private set; } // 승천 난이도 레벨
    public List<ItemData> allItemList = new();
    // 필요에 따라 추가 가능




    // 현재 선택된 캐릭터의 base 데이터
    public CharacterDataSO characterBaseData { get; private set; }

    // 현재 플레이 중인 실시간 데이터 (HP 등)
    public CharacterRuntimeData characterRuntimeData { get; private set; }

    public GameProgressData() 
    {
        coin = 0;
        inventoryItems = new List<InventorySlot>();


        stageDifficultyLevel = 0;

        allItemList = Resources.LoadAll<ItemData>("Items").ToList(); // 예: Resources/Items 폴더에 있는 모든 아이템 불러오기

    }

    // 캐릭터 선택 메서드 (Setter 역할)
    public void SetCharacter(CharacterDataSO selectedCharacter)
    {
        characterBaseData = selectedCharacter;
        characterRuntimeData = new CharacterRuntimeData(
            selectedCharacter.baseMaxHp,
            selectedCharacter.baseAttackPower
        );
    }


    ItemData FindItemByName(string itemKey)
    {
        return allItemList.Find(item => item.itemKey == itemKey);
    }


    public void AddCoin(int amount)
    {
        coin += amount;
    }

    public void AddItem(string itemKey, int amount)
    {
        if (amount <= 0)
        {
            Debug.LogWarning("아이템 수량은 1 이상이어야 합니다.");
            return;
        }

        var item = FindItemByName(itemKey);
        if (item == null)
        {
            Debug.LogWarning($"'{itemKey}'이라는 이름의 아이템을 찾을 수 없습니다.");
            return;
        }

        var slot = inventoryItems.Find(s => s.item == item);
        if (slot != null)
        {
            slot.AddAmount(amount);
        }
        else
        {
            inventoryItems.Add(new InventorySlot(item, amount));
        }
    }

    public void RemoveItem(string itemKey, int amount)
    {
        if (string.IsNullOrEmpty(itemKey) || amount <= 0)
        {
            Debug.LogWarning("유효하지 않은 아이템 이름 또는 수량입니다.");
            return;
        }

        var item = FindItemByName(itemKey);
        if (item == null)
        {
            Debug.LogWarning($"'{itemKey}'이라는 이름의 아이템을 찾을 수 없습니다.");
            return;
        }

        var slot = inventoryItems.Find(s => s.item == item);
        if (slot != null)
        {
            if (slot.amount < amount)
            {
                Debug.LogWarning("보유 수량보다 많은 수량을 제거하려고 합니다.");
                return;
            }

            slot.RemoveAmount(amount);

            if (slot.amount == 0)
            {
                inventoryItems.Remove(slot);
            }
        }
        else
        {
            Debug.LogWarning("해당 아이템이 존재하지 않습니다.");
        }
    }

    public void UseConsumable(string itemKey)
    {
        if (string.IsNullOrEmpty(itemKey))
        {
            Debug.LogWarning("아이템 이름이 비어 있습니다.");
            return;
        }

        var item = FindItemByName(itemKey) as ConsumableData;
        if (item == null)
        {
            Debug.LogWarning($"'{itemKey}'이라는 이름의 소모품을 찾을 수 없습니다.");
            return;
        }

        var slot = inventoryItems.Find(s => s.item == item);
        if (slot == null || slot.amount <= 0)
        {
            Debug.LogWarning("소모품이 인벤토리에 없습니다.");
            return;
        }

        characterRuntimeData.Heal(Mathf.RoundToInt(item.hpRestoreValue));
        slot.RemoveAmount(1);

        if (slot.amount == 0)
        {
            inventoryItems.Remove(slot);
        }

        //Debug.Log($"{item.itemKey}을(를) 사용하여 HP를 회복했습니다.");
    }
}



public class CharacterRuntimeData
{
    public int currentHp { get; private set; }
    public int maxHp { get; private set; }
    public float attackPower { get; private set; }

    public CharacterRuntimeData(int maxHp, float attackPower)
    {
        this.maxHp = maxHp;
        this.attackPower = attackPower;
        this.currentHp = maxHp;
    }

    public void TakeDamage(int damage) // 피해 받기
    {
        currentHp = Mathf.Max(0, currentHp - damage);
    }

    public void Heal(int amount) // 회복
    {
        currentHp = Mathf.Min(maxHp, currentHp + amount);
    }

    public void UpdateAttackPower(float attackPowerPlus) // 캐릭터 공격력 증가
    {
        attackPower += attackPowerPlus;
    }

    public void SetMaxHp(int newMaxHp) // 최대 체력 증가
    {
        maxHp = newMaxHp;
        currentHp = Mathf.Min(currentHp, maxHp); // 현재 HP가 maxHp를 초과하지 않도록 설정
    }
}



#region 아이템 ScriptableObject 방식 예시
public abstract class ItemData : ScriptableObject
{
    public string itemKey;
    public string itemName;
    public Sprite icon;
    public ItemType itemType;
}

public enum ItemType
{
    Weapon, // 무기
    Artifact, // 유물
    Consumable // 소모품
}



[CreateAssetMenu(menuName = "Item/Weapon")]
public class WeaponData : ItemData
{
    public float attackPowerRate;
    public float attackSpeedRate;
}

[CreateAssetMenu(menuName = "Item/Artifact")]
public class ArtifactData : ItemData
{
    public float attackPowerPlus;
    public float maxHpPlus;
}

[CreateAssetMenu(menuName = "Item/Consumable")]
public class ConsumableData : ItemData
{
    public float hpRestoreValue;    
}

#endregion

#region 캐릭터 ScriptableObject 방식 예시
[CreateAssetMenu(menuName = "Character/CharacterData")]
public class CharacterDataSO : ScriptableObject
{
    public string characterName;
    public int baseMaxHp;
    public float baseAttackPower;

    // 초기 능력치 외에도
    public Sprite portrait;
    public string description;

    // 필요하면 스킬이나 패시브 등도 넣을 수 있음
}

#endregion