using UnityEngine;

// TODO: [ADD Header]
public interface IGameData
{
    // int ID { get; set; }
    // string Name { get; set; }
    // string Description { get; set; }
}

[System.Serializable]
public class WeaponData
{
    public int ID { get; set; }
    public string Weapon_Name { get; set; }
    public string Weapon_Info { get; set; }
    
    public string Weapon_Category { get; set; }
    public string Weapon_Subcategory { get; set; }
    public float Weapon_Base_Price { get; set; }
    public int Weapon_Rarity { get; set; }
    public float Weapon_Attack_Multiplier { get; set; }
    public float Weapon_Attack_Speed_Multiplier { get; set; }
    public float Weapon_Range_Multiplier { get; set; }
    public string Weapon_Effect { get; set; }
}

[System.Serializable]
public class ItemData
{
    public int ID { get; set; }
    public string Item_Name { get; set; }
    public string Item_Info { get; set; }
    
    public float Item_Base_Price { get; set; }
    public int Item_Rarity { get; set; }
    public string Item_Stat { get; set; }
    public string Item_Effect { get; set; }
}

[System.Serializable]
public class CharacterData
{
    public int ID { get; set; }
    public string Character_Name { get; set; }
    public string Character_Info { get; set; }
    
    public float Character_Health { get; set; }
    public float Character_Move_Speed { get; set; }
    public float Character_Attack_Speed { get; set; }
    public float Character_Attack_Power { get; set; }
    public float Character_Range { get; set; }
    public string Character_Default_Weapon { get; set; }
}

[System.Serializable]
public class EnemyData
{
    public int ID { get; set; }
    public string Enemy_Name { get; set; }
    public string Enemy_Info { get; set; }
    
    public int Enemy_Rarity { get; set; }	
    public float Enemy_Price { get; set; }
    public string Enemy_Type { get; set; }
    public string Enemy_Trait { get; set; }
    public bool Enemy_Effect { get; set; }
    public float Enemy_Health { get; set; }
    public float Enemy_Move_Speed	 { get; set; }
    public float Enemy_Attack_Power { get; set; }
    public float Enemy_Respawn_Interval  { get; set; }
    public float Enemy_Gold_Drop { get; set; }
    public string Enemy_Two_Star_Effect { get; set; }
    public string Enemy_Three_Star_Effect { get; set; }
}

[System.Serializable]
public class BossData
{
    public int ID { get; set; }
    public string Boss_Name { get; set; }
    public string Boss_Info { get; set; }
    
    public float Boss_Health { get; set; }
    public float Boss_Move_Speed { get; set; }
    public float Boss_Attack_Power { get; set; }
    public string Boss_Effect { get; set; }
    		
}

[System.Serializable]
public class SynergyData
{
    public int ID { get; set; }
    public string Synergy_Name { get; set; }
    public string Synergy_Info { get; set; }
    
    public int Synergy_Unit_Count { get; set; }
    public string Synergy_Effect_On_Enemy { get; set; }
    public string Synergy_Effect_On_Player { get; set; }
}

#region AchievementData

[System.Serializable]
public class AchievementData
{
    public int ID { get; set; }
    public string Achievement_name { get; set; }
    public string Description { get; set; }
    public AchievementType Type { get; set; }
    public int Goals { get; set; }
    public RewardType RewardType { get; set; }
    public int RewardValue { get; set; }
}

public enum AchievementType
{
    KillCount,
    CollectItem,
    PlayTime
}

public enum RewardType
{
    Gold,
    Gem,
    Item,
    UnlockCharacter
}

#endregion