using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class TestGameLoadingController : MonoBehaviour
{
    [SerializeField] private Image fadeImage;
    private string sceneToLoad;

    private void Start()
    {
        DetermineNextScene();
        StartCoroutine(LoadingSequence());
    }

    private void DetermineNextScene()
    {
        if (!string.IsNullOrEmpty(SceneTransitionData.NextScene))
        {
            sceneToLoad = SceneTransitionData.NextScene;
        }
        else
        {
            Debug.LogError("SceneTransitionData.NextScene이 설정되지 않았습니다! 기본 씬으로 이동합니다.");
            sceneToLoad = "Main Scene"; // fallback
        }
    }

    private IEnumerator LoadingSequence()
    {
        yield return FadeIn(1.0f);
        yield return new WaitForSeconds(0.3f);

        SceneLoader.Instance.PreloadScene(sceneToLoad);

        while (!SceneLoader.Instance.IsPreloadComplete())
            yield return null;

        yield return new WaitForSeconds(0.3f);
        yield return FadeOut(1.0f);

        SceneLoader.Instance.ActivatePreloadedScene();

        // ✅ 다음 이동을 위해 초기화
        SceneTransitionData.Reset();
    }

    private IEnumerator FadeIn(float duration)
    {
        Color c = fadeImage.color;
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            c.a = 1 - (t / duration);
            fadeImage.color = c;
            yield return null;
        }
        c.a = 0;
        fadeImage.color = c;
    }

    private IEnumerator FadeOut(float duration)
    {
        Color c = fadeImage.color;
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            c.a = t / duration;
            fadeImage.color = c;
            yield return null;
        }
        c.a = 1;
        fadeImage.color = c;
    }
}