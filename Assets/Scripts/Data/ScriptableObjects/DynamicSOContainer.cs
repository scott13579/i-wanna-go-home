using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "DynamicSOContainer", menuName = "ScriptableObjects/DynamicSOContainer")]
public class DynamicSOContainer : ScriptableObject
{
    [Header("DynamicSO")] // 용도에 맞게 자유롭게 SO 추가
    public CharacterDataSO dynamicCharacterData;
    public WeaponDataSO inventory_WeaponData;
    public ItemDataSO inventory_ItemData;
    public EnemyDataSO inventory_EnemyData;
    public EnemyDataSO default_EnemyData;
    public EnemyDataSO placed_EnemyData;
    // --- ▲ 사용중
    public BossDataSO exBossData;
    public SynergyDataSO exSynergyData;

    [Header("DynamicInitDataSO")]
    public CharacterDataSO dynamicInitCharacterData;
    public WeaponDataSO inventory_InitWeaponData;
    public ItemDataSO inventory_InitItemData;
    public EnemyDataSO inventory_InitEnemyData;
    public EnemyDataSO default_InitEnemyData;
    public EnemyDataSO placed_InitEnemyData;

    public BossDataSO exInitBossData;
    public SynergyDataSO exInitSynergyData;

    [Header("DynamicInitDataFileName")]
    public const string DynamicCharacterFileName = "DynamicCharacter";
    public const string InventoryWeaponFileName = "InventoryWeapon";
    public const string InventoryItemFileName = "InventoryItem";
    public const string InventoryEnemyFileName = "InventoryEnemy";
    public const string DefaultEnemyFileName = "DefaultEnemy";
    public const string PlacedEnemyFileName = "PlacedEnemy";

    public const string ExBossFileName = "ExBoss";
    public const string ExSynergyFileName = "ExSynergy";
}