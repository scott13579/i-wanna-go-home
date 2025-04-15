using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TestIntroLoadingController : MonoBehaviour
{
    [SerializeField] private GameObject loadingText;
    [SerializeField] private GameObject touchToStartText;

    private bool isReadyToStart = false;

    private void Start()
    {
        loadingText.SetActive(true);
        touchToStartText.SetActive(false); // 처음엔 숨김
        StartCoroutine(PreloadMainScene());
    }

    private IEnumerator PreloadMainScene()
    {
        // 로딩 시작
        var async = SceneManager.LoadSceneAsync("TestMainScene");
        async.allowSceneActivation = false;

        // 로딩이 끝날 때까지 기다림
        while (async.progress < 0.9f)
        {
            yield return null;
        }

        // 로딩 완료됨
        isReadyToStart = true;
        loadingText.SetActive(false);
        touchToStartText.SetActive(true);
    }

    private void Update()
    {
        if (isReadyToStart && Input.GetMouseButtonDown(0))
        {
            // MainScene으로 진입 허용
            SceneManager.LoadScene("TestMainScene"); // or SceneLoader.Instance.LoadScene("TestMainScene") if needed
        }
    }
}