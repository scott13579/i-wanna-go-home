using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "DynamicSOContainer", menuName = "ScriptableObjects/DynamicSOContainer")]
public class DynamicSOContainer : ScriptableObject
{
    [Header("DynamicSO")] // 용도에 맞게 자유롭게 SO 추가
    public WeaponDataSO exWeaponData;
    public ItemDataSO exItemData;
    public ItemDataSO exInventoryItemData;
    public CharacterDataSO exCharacterData;
    public EnemyDataSO exEnemyData;
    public BossDataSO exBossData;
    public SynergyDataSO exSynergyData;

    [Header("DynamicInitDataSO")]
    public WeaponDataSO exInitWeaponData;
    public ItemDataSO exInitItemData;
    public ItemDataSO exInitInventoryItemData;
    public CharacterDataSO exInitCharacterData;
    public EnemyDataSO exInitEnemyData;
    public BossDataSO exInitBossData;
    public SynergyDataSO exInitSynergyData;

    [Header("DynamicInitDataFileName")]
    public const string ExWeaponFileName = "ExWeapon";
    public const string ExItemFileName = "ExItem";
    public const string ExInventoryItemFileName = "ExInventoryItem";
    public const string ExCharacterFileName = "ExCharacter";
    public const string ExEnemyFileName = "ExEnemy";
    public const string ExBossFileName = "ExBoss";
    public const string ExSynergyFileName = "ExSynergy";
}