using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class GameProgressData
{
    public int coin;
    public int maxHP;
    public int currentHP;
    public int stageDifficultyLevel;
    public List<string> acquiredWeapons; // 획득한 무기
    public Dictionary<string, int> itemCounts; // 보유 아이템, 개수
    public float damageMultiplier; // 피해 배율
    public int difficultyUnlockLevel; // 난이도(승천)
    // 필요에 따라 추가 가능

    public GameProgressData() 
    {
        coin = 0;
        maxHP = 100;
        currentHP = 100;
        stageDifficultyLevel = 1;
        acquiredWeapons = new List<string>();
        itemCounts = new Dictionary<string, int>();
        damageMultiplier = 1.0f;
        difficultyUnlockLevel = 0;
    }
}

