using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TestGameLoadingController : MonoBehaviour
{
    [SerializeField] private TMP_Text loadingText;

    private readonly string[] loadingMessages = new string[]
    {
        "Loading... 상사의 눈치 스캔 중...",
        "Loading... 야근 가능성 평가 중...",
        "Loading... 회의 중 탈출 루트 계산...",
        "Loading... 퇴근 루머 수집 중...",
        "Loading... 점심 메뉴 복기 중...",
        "퇴근까지 남은 시간 계산 중... 오류: 퇴근이 존재하지 않습니다.",
        "오늘도 무사히... 라고 쓰고 무사고 출근이라 읽는다.",
        "당신의 정신이 점점 사라지고 있습니다... (99%)",
        "현재 스트레스 레벨 측정 중... 경고: 상한치 초과",
        "업무가 당신을 찾는 중입니다. 출구 없음",
        "서류의 탑을 쌓는 중... Jenga 모드 활성화",
        "회의실 입장 대기 중... 영혼을 두고 오세요.",
        "출근이 곧 전투다 – 전장 분석 중..."
    };

    private void Start()
    {
        ShowRandomText();
        StartCoroutine(LoadGameScene());
    }

    private void ShowRandomText()
    {
        int index = Random.Range(0, loadingMessages.Length);
        loadingText.text = loadingMessages[index];
    }

    private IEnumerator LoadGameScene()
    {
        var async = SceneManager.LoadSceneAsync("TestGameScene");
        async.allowSceneActivation = false;

        while (async.progress < 0.9f)
        {
            yield return null;
        }

        yield return new WaitForSeconds(1f);

        async.allowSceneActivation = true;
    }
}