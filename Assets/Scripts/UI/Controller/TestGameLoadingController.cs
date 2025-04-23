using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TestGameLoadingController : MonoBehaviour
{
    [SerializeField] private Image fadeImage;

    private bool isSceneActivated = false;

    private void Start()
    {
        StartCoroutine(LoadingSequence());
    }

    private IEnumerator LoadingSequence()
    {
        yield return FadeIn(1.0f); // 선택사항
        yield return new WaitForSeconds(0.3f);

        SceneLoader.Instance.PreloadScene("Prototype Select");

        while (!SceneLoader.Instance.IsPreloadComplete())
        {
            yield return null;
        }

        yield return new WaitForSeconds(0.3f);

        if (!isSceneActivated)
        {
            isSceneActivated = true;
            yield return FadeOut(1.0f); // 선택사항
            SceneLoader.Instance.ActivatePreloadedScene();
        }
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