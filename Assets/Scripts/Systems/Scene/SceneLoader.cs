using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : PersistentMonoSingleton<SceneLoader>
{
    private string nextSceneName;

    public void LoadScene(string targetSceneName)
    {
        nextSceneName = targetSceneName;
        SceneManager.LoadScene("Loading Scene"); // 🚪 임시 씬으로 전환
    }

    public string GetNextSceneName() => nextSceneName;
}