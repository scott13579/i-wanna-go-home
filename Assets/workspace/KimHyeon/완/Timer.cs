using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    StageManager stageManager;
    float roundDuration;
    private float timeLeft;
    private bool isRunning = false;
    Coroutine timerCoroutine;
    private TextMeshProUGUI timerText;

    public void Init(StageManager stageManager, TextMeshProUGUI text)
    {
        this.stageManager = stageManager;
        this.timerText = text;
        
        roundDuration = 30f;
        timerText.text = $"남은 시간:{Mathf.CeilToInt(roundDuration)}초";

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
            
            // 텍스트 갱신
            if (timerText != null)
                timerText.text = $"남은 시간:{Mathf.CeilToInt(timeLeft)}초";
        }

        if (isRunning && timeLeft <= 0f)
        {
            if (stageManager.currentStage % 5 == 1) // 16 11 6 1 스테이지라면
            {
                // stageManager.EndStage(StageClearType.Lose); // 보스 스테이지는 패배처리
                GameManager.Instance.OnGameEnd(StageClearType.GameWin);
            }

            else // 일반 스테이지는 버티면 승리
            {
                stageManager.EndStage(StageClearType.StageWin); 
            }
              
        }
        
    }
    
    public void SetTextComponent(TextMeshProUGUI text)
    {
        timerText = text;
    }
}
