using System.Collections;
using UnityEngine;

public class TestIntroLoadingController : MonoBehaviour
{
    [SerializeField] private GameObject loadingText;
    [SerializeField] private GameObject touchToStartText;

    private bool isReadyToStart = false;

    private void Start()
    {
        loadingText.SetActive(true);
        touchToStartText.SetActive(false);

        // 실제 로딩 시작
        SceneLoader.Instance.PreloadScene("TestMainScene");

        StartCoroutine(WaitUntilSceneReady());
    }

    private IEnumerator WaitUntilSceneReady()
    {
        while (!SceneLoader.Instance.IsPreloadComplete())
        {
            yield return null;
        }

        // 로딩 완료 후
        isReadyToStart = true;
        loadingText.SetActive(false);
        touchToStartText.SetActive(true);
    }

    private void Update()
    {
        if (isReadyToStart && Input.GetMouseButtonDown(0))
        {
            SceneLoader.Instance.ActivatePreloadedScene(new LobbyUIContext());
        }
    }
}