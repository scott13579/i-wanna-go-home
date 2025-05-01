using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Serialization;

// 모든 데이터 ScriptableObject들을 담는 컨테이너 클래스
[CreateAssetMenu(fileName = "Container", menuName = "ScriptableObjects/Container")]
public class SOContainer : ScriptableObject {
    public WeaponDataSO weaponData;
    public ItemDataSO itemData;
    public CharacterDataSO characterData;
    public EnemyDataSO enemyData;
    public EnemyDataSO dynamicEnemyData;
    public BossDataSO bossData;
    public SynergyDataSO synergyData;
    public AchievementDataSO achievementData;
}