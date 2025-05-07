using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingSceneController : MonoBehaviour
{
    private void Start()
    {
        string nextScene = SceneLoader.Instance.GetNextSceneName();
        StartCoroutine(LoadTargetScene(nextScene));
    }

    private IEnumerator LoadTargetScene(string sceneName)
    {
        yield return new WaitForSeconds(0.5f);

        AsyncOperation async = SceneManager.LoadSceneAsync(sceneName);
        async.allowSceneActivation = false;

        while (async.progress < 0.9f)
        {
            // 🔄 로딩 UI 업데이트 가능
            yield return null;
        }

        // 🎯 UIContext 지정
        var context = UIContextProvider.GetContextForScene(sceneName);
        UIManager.Instance.SetContext(context);

        async.allowSceneActivation = true;
    }
}