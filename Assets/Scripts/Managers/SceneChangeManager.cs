using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChangeManager : MonoBehaviour
{
    /// <summary>
    /// 기본적인 Scene 전환
    /// </summary>
    /// <param name="sceneName"> 이동할 Scene </param>
    public static void Load(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    /// <summary>
    /// 비동기 Scene 전환
    /// </summary>
    /// <param name="sceneName"> 이동할 Scene </param>
    public static void LoadAsync(string sceneName)
    {
        SceneManager.LoadSceneAsync(sceneName);
    }

    /// <summary>
    /// 로딩 Scene 전환 후 target Scene으로 이동
    /// </summary>
    /// <param name="targetScene"> 최종적으로 이동할 Scene </param>
    public static void LoadSceneWithLoading(string targetScene)
    {
        SceneLoader.NextSceneName = targetScene;
        SceneManager.LoadScene("TestLoadingScene");
    }
}