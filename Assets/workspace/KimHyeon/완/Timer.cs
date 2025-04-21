using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Timer : MonoBehaviour
{
    StageManager stageManager;
    public float roundDuration = 60f;
    private float timeLeft;
    private bool isRunning = false;
    Coroutine timerCoroutine;

    public void Init(StageManager stageManager)
    {
        this.stageManager = stageManager;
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
            stageManager.EndStage(true); // 타임 오버 처리 TODO 보스의 경우 다른 조건 추가
        }
    }
}
