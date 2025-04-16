using System.Collections;
using System.Collections.Generic;using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoSingleton<GameManager>
{
    public enum GameState { Wait, Playing, Shop, Paused }
    public GameState currentState { get; private set; } = GameState.Wait;





    // 스테이지 시작 시 관리를 위해 생성되는 객체들
    GameProgressData gameProgressData; // 한 회차의 게임의 재화 및 정보를 관리할 객체
    StageManager currentStageManager; // 하나의 스테이지를 관리할 객체
    Timer timer; // 하나의 스테이지에서 사용되는 타이머 객체
    GameEndHandler gameEndHandler; // 한 회차 종료를 관리할 객체

    private void Start() // 게임 시작 버튼을 눌러서 게임이 시작됨
    {
        gameProgressData = new GameProgressData(); // 한 회차의 게임의 재화 및 정보를 관리할 객체 생성
        gameEndHandler = new GameEndHandler(); // 한 회차 종료를 관리할 객체 생성

        currentState = GameState.Playing; // 게임 시작됨

        // 타이머 설정
        // timer = new Timer();
        // timer.Init();
        //timer.StartTimer();
    }
    
    public void TogglePause() // 일시정지 토글
    {
        if (currentState == GameState.Playing)
        {
            Time.timeScale = 0f;
            currentState = GameState.Paused;
        }

        else if (currentState == GameState.Paused)
        {
            Time.timeScale = 1f;
            currentState = GameState.Playing;
        }

    }

    void OnStageStart(int stageNum) // 스테이지 시작 버튼을 눌러서 스테이지가 시작됨
    {
        currentStageManager.currentStage = stageNum;


        currentStageManager = new StageManager(); // 해당 스테이지 매니저 생성
        timer = new Timer(); // 해당 스테이지 타이머 생성
        timer.Init(currentStageManager);
        currentStageManager.StartStage(); // 스테이지 시작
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
        currentState = GameState.Shop;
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