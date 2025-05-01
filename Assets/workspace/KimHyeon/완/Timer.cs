using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Timer : MonoBehaviour
{
    StageManager stageManager;
    float roundDuration;
    private float timeLeft;
    private bool isRunning = false;
    Coroutine timerCoroutine;

    public void Init(StageManager stageManager)
    {
        this.stageManager = stageManager;
        roundDuration = 60f;
    }

    public void StartTimer()
    {
        timeLeft = roundDuration;
        isRunning = true;

        if (timerCoroutine != null)
            StopCoroutine(timerCoroutine);

        timerCoroutine = StartCoroutine(TimerRoutine());
    }

    public void StopTimer()
    {
        isRunning = false;

        if (timerCoroutine != null)
            StopCoroutine(timerCoroutine);
    }

    IEnumerator TimerRoutine()
    {
        while (timeLeft > 0f && isRunning)
        {
            yield return new WaitForSeconds(1f);
            timeLeft -= 1f;

            // 디버그 출력하거나, UI에 시간 갱신할 수도 있음
            Debug.Log($"[Timer] 남은 시간: {timeLeft}초");
        }

        if (isRunning && timeLeft <= 0f)
        {
            if (stageManager.currentStage % 5 == 1) // 16 11 6 1 스테이지라면
            {
                stageManager.EndStage(StageClearType.Lose); // 보스 스테이지는 패배처리
            }

            else // 일반 스테이지는 버티면 승리
            {
                stageManager.EndStage(StageClearType.StageWin); 
            }
              
        }

      
    }
}
