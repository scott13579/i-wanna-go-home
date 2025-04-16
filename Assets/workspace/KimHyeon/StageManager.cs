using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageManager : MonoBehaviour
{
    // StageManager: 현재 스테이지의 진행 상황 추적(InProgress, Cleared, Shop 등) 

    public enum StageState { Playing, Shop, Completed, Failed }

    public StageState currentStageState { get; private set; }

    Timer timer;
    EnemySpawner enemySpawner;

    public void SetState(StageState newState)
    {
        currentStageState = newState;

        switch (newState)
        {
            case StageState.Playing: //

                break;

            case StageState.Shop: // 

                break;

            case StageState.Completed:  // 

                break;

            case StageState.Failed: // 

                break;
        }

        Debug.Log($"Game state changed to: {currentStageState}");
    }

    public void StartStage(int stageNumber) // 해당 스테이지 시작
    {
        // 스테이지 초기화
        SetState(StageState.Playing);


        // 적 생성
        enemySpawner = new EnemySpawner();
        enemySpawner.SpawnEnemies(stageNumber);

        // 타이머 설정
        timer = new Timer();
        timer.Init(this);
        timer.StartTimer();
    }

    public void EndStage(bool success)
    {
        if (success)
            SetState(StageState.Completed);
        else
            SetState(StageState.Failed);

        GameManager.Instance.OnStageEnd(currentStageState);
    } // 게임 종료 호출

    public void OpenShop()
    {
        SetState(StageState.Shop);
        // 상점 UI 호출
    }

    public bool IsStageCleared()
    {
        // 적 전멸 여부 등으로 판단
        //return EnemyGenerator.Instance.AllEnemiesDefeated();
        return false;
    }
}
