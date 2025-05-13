using System;
using UnityEngine;
using UnityEngine.Serialization;


public interface IGameData
{
    // int ID;
    // string Name;
    // string Description;
}

// TODO: [ADD Header-Weapon]
[System.Serializable]
public class WeaponData
{
    public int ID;
    public string Weapon_Name;
    public int Weapon_StarLevel;
    public string Weapon_Info;

    public string Weapon_Category;
    public string Weapon_Subcategory;
    public float Weapon_Base_Price;
    public int Weapon_Rarity;
    public float Weapon_Attack_Multiplier;
    public float Weapon_Attack_Speed_Multiplier;
    public float Weapon_Range_Multiplier;
    public string Weapon_Effect;

    public WeaponData() { }

    public WeaponData(WeaponData source)
    {
        if (source == null) return;

        ID = source.ID;
        Weapon_Name = source.Weapon_Name;
        Weapon_StarLevel = source.Weapon_StarLevel;
        Weapon_Info = source.Weapon_Info;
        
        Weapon_Category = source.Weapon_Category;
        Weapon_Subcategory = source.Weapon_Subcategory;
        Weapon_Base_Price = source.Weapon_Base_Price;
        Weapon_Rarity = source.Weapon_Rarity;
        Weapon_Attack_Multiplier = source.Weapon_Attack_Multiplier;
        Weapon_Attack_Speed_Multiplier = source.Weapon_Attack_Speed_Multiplier;
        Weapon_Range_Multiplier = source.Weapon_Range_Multiplier;
        Weapon_Effect = source.Weapon_Effect;
    }
}

// TODO: [ADD Header-Item]
[System.Serializable]
public class ItemData
{
    public int ID;
    public string Item_Name;
    public string Item_Info;

    public float Item_Base_Price;
    public int Item_Rarity;
    public int Item_Amount;
    public string Item_Stat;
    public string Item_Effect;
    
    public ItemData() { }

    public ItemData(ItemData source)
    {
        if (source == null) return;

        ID = source.ID;
        Item_Name = source.Item_Name;
        Item_Info = source.Item_Info;
        
        Item_Base_Price = source.Item_Base_Price;
        Item_Rarity = source.Item_Rarity;
        Item_Amount = source.Item_Amount;
        Item_Stat = source.Item_Stat;
        Item_Effect = source.Item_Effect;
    }
}

// TODO: [ADD Header-Character]
[System.Serializable]
public class CharacterData
{
    public int ID;
    public string Character_Name;
    public string Character_Info;
    
    public float Character_Health;
    public float Character_HP_Regeneration;
    public float Character_Move_Speed;
    public float Character_Attack_Speed;
    public float Character_Attack_Power;
    public float Character_Range;
    public int Character_Default_Weapon_ID;
    
    [System.NonSerialized] public bool IsUnlocked;       // 런타임에서만 사용됨 (저장 X)
    public string UnlockCondition;                       // 잠금 캐릭터 조건 설명 (UI 표시용)
    
    public CharacterData() { }

    public CharacterData(CharacterData source)
    {
        if (source == null) return;

        ID = source.ID;
        Character_Name = source.Character_Name;
        Character_Info = source.Character_Info;
        
        Character_Health = source.Character_Health;
        Character_HP_Regeneration = source.Character_HP_Regeneration;
        Character_Move_Speed = source.Character_Move_Speed;
        Character_Attack_Speed = source.Character_Attack_Speed;
        Character_Attack_Power = source.Character_Attack_Power;
        Character_Range = source.Character_Range;
        Character_Default_Weapon_ID = source.Character_Default_Weapon_ID;
    }
}

// TODO: [ADD Header-Enemy]
[System.Serializable]
public class EnemyData
{
    public int ID;
    public string Enemy_Name;
    public int Enemy_StarLevel;
    public float Enemy_HP_Regeneration;
    public string Enemy_Info;
    
    public int Enemy_Rarity;
    public float Enemy_Price;
    public string Enemy_Type;
    public string Enemy_Trait;
    public bool Enemy_Effect;
    public float Enemy_Health;
    public float Enemy_Move_Speed;
    public float Enemy_Attack_Power;
    public float Enemy_Respawn_Interval;
    public float Enemy_Gold_Drop;
    public string Enemy_Two_Star_Effect;
    public string Enemy_Three_Star_Effect;
    
    public EnemyData() { }

    public EnemyData(EnemyData source)
    {
        if (source == null) return;

        ID = source.ID;
        Enemy_Name = source.Enemy_Name;
        Enemy_StarLevel = source.Enemy_StarLevel;
        Enemy_HP_Regeneration = source.Enemy_HP_Regeneration;
        Enemy_Info = source.Enemy_Info;
        
        Enemy_Rarity = source.Enemy_Rarity;
        Enemy_Price = source.Enemy_Price;
        Enemy_Type = source.Enemy_Type;
        Enemy_Trait = source.Enemy_Trait;
        Enemy_Effect = source.Enemy_Effect;
        Enemy_Health = source.Enemy_Health;
        Enemy_Move_Speed = source.Enemy_Move_Speed;
        Enemy_Attack_Power = source.Enemy_Attack_Power;
        Enemy_Respawn_Interval = source.Enemy_Respawn_Interval;
        Enemy_Gold_Drop = source.Enemy_Gold_Drop;
        Enemy_Two_Star_Effect = source.Enemy_Two_Star_Effect;
        Enemy_Three_Star_Effect = source.Enemy_Three_Star_Effect;
    }
}

// TODO: [ADD Header-Boss]
[System.Serializable]
public class BossData
{
    public int ID;
    public string Boss_Name;
    public string Boss_Info;
    
    public float Boss_Health;
    public float Boss_HP_Regeneration;
    public float Boss_Move_Speed;
    public float Boss_Attack_Power;
    public string Boss_Effect;
    		
    public BossData() { }

    public BossData(BossData source)
    {
        if (source == null) return;

        ID = source.ID;
        Boss_Name = source.Boss_Name;
        Boss_Info = source.Boss_Info;
        
        Boss_Health = source.Boss_Health;
        Boss_HP_Regeneration = source.Boss_HP_Regeneration;
        Boss_Move_Speed = source.Boss_Move_Speed;
        Boss_Attack_Power = source.Boss_Attack_Power;
        Boss_Effect = source.Boss_Effect;
    }
}

// TODO: [ADD Header-Synergy]
[System.Serializable]
public class SynergyData
{
    public int ID;
    public string Synergy_Type;
    public string Synergy_Name;
    public string Synergy_Info;
    
    public int Synergy_Unit_Count;
    public int Synergy_Level_Count;
    public string Synergy_Effect_On_Enemy;
    public string Synergy_Effect_On_Player;
    
    public SynergyData() { }

    public SynergyData(SynergyData source)
    {
        if (source == null) return;

        ID = source.ID;
        Synergy_Type = source.Synergy_Type;
        Synergy_Name = source.Synergy_Name;
        Synergy_Info = source.Synergy_Info;
        
        Synergy_Unit_Count = source.Synergy_Unit_Count;
        Synergy_Level_Count = source.Synergy_Level_Count;
        Synergy_Effect_On_Enemy = source.Synergy_Effect_On_Enemy;
        Synergy_Effect_On_Player = source.Synergy_Effect_On_Player;
    }
}

#region AchievementData

// TODO: [ADD Header-Achievement]
[System.Serializable]
public class AchievementData
{
    public int ID;
    public string Achievement_Name;
    public string Achievement_Info;
    
    public AchievementType Achievement_Type;
    public float Achievement_Goal;
    public AchievementRewardType Achievement_Reward_Type;
    public int Achievement_Reward_Value;
    					
    public AchievementData() { }

    public AchievementData(AchievementData source)
    {
        if (source == null) return;
        
        ID = source.ID;
        Achievement_Name = source.Achievement_Name;
        Achievement_Info = source.Achievement_Info;
        
        Achievement_Type = source.Achievement_Type;
        Achievement_Goal = source.Achievement_Goal;
        Achievement_Reward_Type = source.Achievement_Reward_Type;
        Achievement_Reward_Value = source.Achievement_Reward_Value;
    }
}

public enum AchievementType
{
    None,
    KillCount,
    CollectItem,
    PlayTime
}

public enum AchievementRewardType
{
    None,
    Gold,
    Point,
    Item,
    UnlockCharacter
}

#endregion