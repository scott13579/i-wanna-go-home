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
        ItemData? potion = itemDatabase.FindItem(101);
        if (potion.HasValue)
        {
            Debug.Log($"아이템 이름: {potion.Value.Name} | 설명: {potion.Value.Description} | 가치: {potion.Value.Value}");
        }
    }


    void Example2()
    {
        MonsterData? goblin = gameData.monsterData.FindMonster(1);
        if (goblin.HasValue)
        {
            Debug.Log($"몬스터 이름: {goblin.Value.Name} | 설명: {goblin.Value.Description} | 체력: {goblin.Value.Health} | 스폰 위치: {goblin.Value.SpawnPosition}");
        }

        StageData? startStage = gameData.stageData.FindStage(1);
        if (startStage.HasValue)
        {
            Debug.Log($"스테이지 이름: {startStage.Value.Name} | 설명: {startStage.Value.Description} | 위치: {startStage.Value.Position}");
            var obj =  Instantiate(testCube, startStage.Value.Position, Quaternion.identity);
            obj.name = startStage.Value.Name;
        }
    }
}