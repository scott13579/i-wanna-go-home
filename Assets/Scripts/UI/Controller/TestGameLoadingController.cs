using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public static class SceneTransitionData
{
    public static string PreviousScene;
    public static string NextScene;
}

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
        // 이전 씬 기준으로 다음 씬 설정
        if (SceneTransitionData.PreviousScene == "Prototype Main")
        {
            sceneToLoad = "Prototype Select";
        }
        else if (SceneTransitionData.PreviousScene == "Prototype Select")
        {
            sceneToLoad = "Prototype Game";
        }
        else
        {
            Debug.LogWarning("이전 씬을 인식할 수 없습니다. 기본 씬으로 이동합니다.");
            sceneToLoad = "Prototype Main";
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