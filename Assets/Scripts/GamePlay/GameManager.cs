using System.Collections;
using System.Collections.Generic;using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoSingleton<GameManager>
{
    // 게임 상태 관리: 시작/일시정지/게임 오버 등
    // GameManager: 전체 게임 상태 관리(Playing, Paused, GameOver 등)

    public enum StageState { Wait, Playing, Shop, Pause }
    public StageState currentState { get; private set; } = StageState.Wait;
    
    private Timer timer;
    
    
    // 게임 시작 시 플레이어 데이터 관리할 객체들
    private RuntimePlayerSaveDataFrame currentRuntimePlayerData = new RuntimePlayerSaveDataFrame();
    

    // 스테이지 시작 시 관리를 위해 생성되는 객체들
    StageManager currentStageManager;
    GameEndHandler gameEndHandler;

    private void Start()
    {


        timer = new Timer();
        // timer.Init();
        timer.StartTimer();
        // 플레이어 로컬 데이터 로딩

        // 플레이어 런타임 데이터 로딩
        currentRuntimePlayerData = new RuntimePlayerSaveDataFrame
        {
            currentHP = 100,
            currentStage = 1,
            acquiredWeapons = new List<string>(),
            itemCounts = new Dictionary<string, int>(),
            damageMultiplier = 1.0f
        };
    }
    
    public void TogglePause() // 일시정지 토글
    {
        // 일시정지 관련 로직 처리
        // if (currentState == GameState.Playing)
        // {            
        //     SetState(GameState.Paused);
        // }
        //   
        // else if (currentState == GameState.Paused)
        // {
        //     SetState(GameState.Playing);
        // }
            
    }

    void OnStageStart(int stageNum) // 스테이지 시작
    {
       currentStageManager.currentStage = stageNum;



        // 2. 매니저 생성
        currentStageManager = new StageManager(); // 해당 스테이지 매니저 생성
        gameEndHandler = new GameEndHandler(); // 해당 스테이지 게임 앤드 핸들러 생성

        currentStageManager.StartStage(); // 스테이지 시작

        // SetState(GameState.Playing); // 게임 플레이중 상태 전환
    }

    // public void OnStageEnd(StageManager.StageState stageState) // 스테이지 종료
    // {
    //     // SetState(GameState.GameOver); // 게임 종료됨 상태 전환
    //
    //     StageEndSet(stageState);
    // }

    // void StageEndSet(StageManager.StageState stageState) // 스테이지 종료 세부처리
    // {
    //     switch (stageState)
    //     {
    //         // case StageManager.StageState.Completed:
    //         //     // 승리 시 구현
    //         //     rewardManager.GiveReward(); // 보상 지급
    //         //     gameEndHandler.SaveRewardAndQuit(); //저장, 결과 화면
    //         //     break;
    //         // case StageManager.StageState.Failed:
    //         //     // 패배 시 구현
    //         //     gameEndHandler.SaveRewardAndQuit(); //저장, 결과 화면
    //         //     break;
    //     }
    //
    //
    //     currentStageManager = null; // 스테이지 매니저 제거
    //     gameEndHandler = null; // 게임 랜드 핸들러 제거
    // }
    
    
    public void OpenShop()
    {
        // SetState(StageState.Shop);
        // 상점 UI 호출
    }

    
}



/*
    public void StartNextStage() // 다음 스테이지 시작(보류)
    {
        //currentStage++;
        //SetState(GameState.Playing);
        //StageManager.Instance.StartStage(currentStage);
    }
 */