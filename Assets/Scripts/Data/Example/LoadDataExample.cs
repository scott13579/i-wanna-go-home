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

    [SerializeField] private GameObject testCube;


    private void Start()
    {
        Example1();
        Example2();
    }

    void Example1()
    {
        ItemData potion = itemDatabase.FindItem(101);
        if (potion != null)
        {
            Debug.Log($"아이템 이름: {potion.Name} | 설명: {potion.Description} | 가치: {potion.Value}");
        }
    }


    void Example2()
    {
        MonsterData goblin = gameData.monsterData.FindMonster(1);
        if (goblin != null)
        {
            Debug.Log($"몬스터 이름: {goblin.Name} | 설명: {goblin.Description} | 체력: {goblin.Health} | 스폰 위치: {goblin.SpawnPosition}");
        }

        StageData startStage = gameData.stageData.FindStage(1);
        if (startStage != null)
        {
            Debug.Log($"스테이지 이름: {startStage.Name} | 설명: {startStage.Description} | 위치: {startStage.Position}");
            var obj =  Instantiate(testCube, startStage.Position, Quaternion.identity);
            obj.name = startStage.Name;
        }
    }
}