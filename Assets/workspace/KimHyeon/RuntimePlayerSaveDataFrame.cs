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
}

