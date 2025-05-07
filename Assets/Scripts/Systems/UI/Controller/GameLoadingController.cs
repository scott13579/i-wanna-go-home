using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GameLoadingController : MonoBehaviour
{
    [SerializeField] private Image fadeImage;
    private string sceneToLoad;

    private void Start()
    {
        StartCoroutine(LoadingSequence());
    }


    private IEnumerator LoadingSequence()
    {
        yield return FadeIn(1.0f);
        yield return new WaitForSeconds(0.3f);


        yield return new WaitForSeconds(0.3f);
        yield return FadeOut(1.0f);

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