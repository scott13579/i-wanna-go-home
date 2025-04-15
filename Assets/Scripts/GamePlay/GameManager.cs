using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    // 게임 상태 관리: 시작/일시정지/게임 오버 등
    // GameManager: 전체 게임 상태 관리(Playing, Paused, GameOver 등)

    public enum GameState { MainMenu, Playing, Paused, GameOver }
    public GameState currentState { get; private set; }
    public int currentStage { get; private set; }

    private void Start()
    {
        SetState(GameState.MainMenu);
    }


    public void SetState(GameState newState)
    {
        currentState = newState;

        switch (newState)
        {
            case GameState.MainMenu:
                // 초기화 또는 타이틀 화면 로직
                break;
            case GameState.Playing:
                // 게임 시작 시 StageManager 초기화
                StageManager.Instance.StartStage(currentStage);
                break;
            case GameState.Paused:
                // 타이머 정지 등
                break;
            case GameState.GameOver:
                // GameEndHandler 호출 등
                break;
        }
    }

    public void NextStage()
    {
        currentStage++;
        StageManager.Instance.StartStage(currentStage);
    }

    public void OnStageEnd()
    {
        // 보상 처리, 게임 상태 업데이트 등
        SetState(GameState.GameOver);
    }
}
