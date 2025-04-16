using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageManager : MonoBehaviour
{
    // StageManager: 현재 스테이지의 진행 상황 추적(InProgress, Cleared, Shop 등) 

    public enum StageState { Playing, Shop, Completed, Failed }


    public StageState currentStageState { get; private set; }

    public void StartStage(int stageNumber)
    {
        // 스테이지 초기화
        currentStageState = StageState.Playing;


        // 적 생성, 구조물 생성, 타이머 시작 등
        EnemySpawner.SpawnEnemies(stageNumber);
        //  StructGenerator.Instance.GenerateStructures(stageNumber);
        // Timer.Instance.StartTimer();
    }

    public void EndStage(bool success)
    {
        if (success)
            currentStageState = StageState.Completed;    
        else
            currentStageState = StageState.Failed;

        GameManager.Instance.OnStageEnd(currentStageState);
    } // 게임 종료 호출

    public void OpenShop()
    {
        currentStageState = StageState.Shop;
        // 상점 UI 호출
    }

    public bool IsStageCleared()
    {
        // 적 전멸 여부 등으로 판단
        //return EnemyGenerator.Instance.AllEnemiesDefeated();
        return false;
    }
}
