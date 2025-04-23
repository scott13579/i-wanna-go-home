using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TestIntroLoadingController : MonoBehaviour
{
    [SerializeField] private Image fadeImage; // 검정색 Image

    private bool isSceneActivated = false;

    private void Start()
    {
        StartCoroutine(IntroSequence());
    }

    private IEnumerator IntroSequence()
    {
        // FadeIn → 화면 밝아짐
        yield return FadeIn(1.0f);
        yield return new WaitForSeconds(0.5f); // 살짝 딜레이

        // 씬 로딩 시작
        SceneLoader.Instance.PreloadScene("Prototype Main");

        // 로딩 대기
        while (!SceneLoader.Instance.IsPreloadComplete())
        {
            yield return null;
        }

        yield return new WaitForSeconds(0.5f); // 로딩 완료 후 살짝 딜레이 줘서 자연스럽게

        if (!isSceneActivated)
        {
            isSceneActivated = true;
            yield return FadeOut(1.0f);
            yield return new WaitForSeconds(0.3f); // 페이드 후 약간의 딜레이
            SceneLoader.Instance.ActivatePreloadedScene(new LobbyUIContext());
        }
    }

    private IEnumerator FadeOut(float duration)
    {
        fadeImage.gameObject.SetActive(true);
        Color color = fadeImage.color;
        color.a = 0;
        fadeImage.color = color;

        float time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            color.a = Mathf.Clamp01(time / duration);
            fadeImage.color = color;
            yield return null;
        }

        color.a = 1;
        fadeImage.color = color;
    }

    private IEnumerator FadeIn(float duration)
    {
        fadeImage.gameObject.SetActive(true);
        Color color = fadeImage.color;
        color.a = 1;
        fadeImage.color = color;

        float time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            color.a = 1 - Mathf.Clamp01(time / duration);
            fadeImage.color = color;
            yield return null;
        }

        color.a = 0;
        fadeImage.color = color;
        fadeImage.gameObject.SetActive(false);
    }
}
