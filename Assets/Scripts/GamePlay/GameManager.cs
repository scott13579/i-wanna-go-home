using System.Collections;
using System.Collections.Generic;using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoSingleton<GameManager>
{
    public enum GameState { Wait, Playing, Shop, Paused }
    public GameState currentState { get; private set; } = GameState.Wait;
    GameState previousState;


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
    }
    
    public void TogglePause() // 일시정지 토글
    {
        if (currentState != GameState.Paused)
        {
            // 퍼즈가 아니었으면, 현재 상태 저장 후 퍼즈
            previousState = currentState;
            Time.timeScale = 0f;
            currentState = GameState.Paused;
        }
        else
        {
            // 퍼즈 상태면, 이전 상태로 복원
            Time.timeScale = 1f;
            currentState = previousState;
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

    public void OnStageEnd(bool stageResult) // 스테이지 종료
    {
        if(stageResult) // 스테이지 승리 시
        {
            RewardManager.GiveStageClearReward(); // 보상 지급
        }
        else // 스테이지 패배시
        {

        }

        currentStageManager = null; // 스테이지 매니저 제거
        timer = null; // 스테이지 타이머 제거
    }

    public void OnGameEnd() // 게임 종료(회차) TODO 게임 종료의 기준? (플레이어 사망or포기?)
    {

        gameEndHandler.SaveRewardAndQuit();

        gameProgressData = null; // 이번 회차 정보 데이터 제거
        gameEndHandler = null; // 게임 종료 핸들러 제거
    }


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