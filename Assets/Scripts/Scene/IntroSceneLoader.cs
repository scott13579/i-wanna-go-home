using UnityEngine;
using UnityEngine.SceneManagement;

public static class IntroSceneLoader
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void LoadIntroScene()
    {
        // UIManager.Instance.SetContext();
        SceneManager.LoadScene("Intro Scene");
    }
}