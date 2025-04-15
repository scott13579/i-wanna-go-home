using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageManager : Singleton<StageManager>
{
    // StageManager: 현재 스테이지의 진행 상황 추적(InProgress, Cleared, Shop 등) 

    public enum StageState
    {
        InProgress,
        Shop,
        Cleared,
        Failed
    }


    public StageState CurrentStageState { get; private set; }

    public void StartStage(int stageNumber)
    {
        // 스테이지 초기화
        CurrentStageState = StageState.InProgress;

        // 적 생성, 구조물 생성 등
      //  EnemyGenerator.Instance.SpawnEnemies(stageNumber);
      //  StructGenerator.Instance.GenerateStructures(stageNumber);
    }

    public void EndStage(bool success)
    {
        if (success)
        {
            CurrentStageState = StageState.Cleared;
            GameManager.Instance.OnStageEnd();
        }
        else
        {
            CurrentStageState = StageState.Failed;
            GameManager.Instance.SetState(GameManager.GameState.GameOver);
        }
    }

    public void OpenShop()
    {
        CurrentStageState = StageState.Shop;
        // 상점 UI 호출
    }

    public bool IsStageCleared()
    {
        // 적 전멸 여부 등으로 판단
        //return EnemyGenerator.Instance.AllEnemiesDefeated();
        return false;
    }
}
