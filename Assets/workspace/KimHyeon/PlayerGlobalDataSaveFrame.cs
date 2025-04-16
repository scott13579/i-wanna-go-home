using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PlayerGlobalDataSaveFrame
{
    public List<string> unlockedCharacterNames = new();
    public int gem;
    public int DifficultyUnlockLevel;
}