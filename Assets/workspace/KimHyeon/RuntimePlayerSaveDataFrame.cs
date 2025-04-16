using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class RuntimePlayerSaveDataFrame
{
    public int currentHP;
    public int currentStage;
    public List<string> acquiredWeapons;
    public Dictionary<string, int> itemCounts;
    public float damageMultiplier;
    // 필요에 따라 추가 가능

    public RuntimePlayerSaveDataFrame() {
        
        // Character character = PlayerData.Instance().GetCharacter(Enum.Designer);
        // currentHP = character.currentHP;
        
        currentHP = 100;
        currentStage = 1;
        acquiredWeapons = new List<string>();
        itemCounts = new Dictionary<string, int>();
        damageMultiplier = 1.0f;
    }
}

