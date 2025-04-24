using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadDataExample : MonoBehaviour
{
    /// 데이터 가져오는 방법 ///
    // 1. 직접 참조 하는 방법
    [SerializeField] private ItemDataSO itemDatabase; // 인스펙터에서 연결
    // 2. Container를 통한 접근 방법
    [SerializeField] private SOContainer gameData; // 인스펙터에서 연결

    [SerializeField] private BossDataSO bossData;

    private void Start()
    {
        Example1();
        Example2();
    }
    
    // SO Container의 ID로 접근
    void Example1()
    {
        EnemyData goblin = gameData.enemyData.FindEnemy(1);
        if (goblin != null)
        {
            Debug.Log($"몬스터 이름: {goblin.Enemy_Name} | 설명: {goblin.Enemy_Info} | ");
        }
    }

    // SO Container의 리스트에 직접 접근
    void Example2()
    {
        ItemData firstItem = gameData.itemData.itemList[0];
        if (firstItem != null)
        {
            Debug.Log($"[TestRuntimeData] 첫 번째 아이템 정보: " +
                      $"ID={firstItem.ID}, " +
                      $"Item_Info={firstItem.Item_Info}, " +
                      $"Item_Base_Price={firstItem.Item_Base_Price} " +
                      $"Item_Rarity={firstItem.Item_Rarity}, " +
                      $"Item_Stat={firstItem.Item_Stat}, " + 
                      $"Item_Effect={firstItem.Item_Effect}");
        }
    }
}