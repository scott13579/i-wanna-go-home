using System.Collections;
using TMPro;
using UnityEngine;

public class LoadingTextTyper : MonoBehaviour
{
    public TextMeshProUGUI loadingText;

    [TextArea]
    public string[] loadingMessages = {
        "Loading... 상사의 눈치 스캔 중...",
        "Loading... 야근 가능성 평가 중...",
        "Loading... 회의 중 탈출 루트 계산...",
        "Loading... 퇴근 루머 수집 중...",
        "Loading... 점심 메뉴 복기 중..."
    };

    public float typingSpeed = 0.05f;       // 한 글자씩 나올 속도
    public float holdDuration = 1.2f;       // 타이핑 다 끝난 후 머무는 시간

    private int _messageIndex = 0;

    private void Start()
    {
        StartCoroutine(LoopTypingMessages());
    }

    private IEnumerator LoopTypingMessages()
    {
        while (true)
        {
            string message = loadingMessages[_messageIndex];
            yield return StartCoroutine(TypeText(message));

            // 다음 문장으로 넘기기 (순환)
            _messageIndex = (_messageIndex + 1) % loadingMessages.Length;
        }
    }

    private IEnumerator TypeText(string message)
    {
        loadingText.text = "";

        foreach (char c in message)
        {
            loadingText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }

        yield return new WaitForSeconds(holdDuration);
    }
}