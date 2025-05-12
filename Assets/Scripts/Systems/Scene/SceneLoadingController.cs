using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingSceneController : MonoBehaviour
{
    private void Start()
    {
        string nextScene;

        try
        {
            nextScene = SceneLoader.Instance.GetNextSceneName();
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[❌] 다음 씬 이름을 가져오는 중 오류 발생: {ex.Message}");
            return;
        }

        if (string.IsNullOrEmpty(nextScene))
        {
            Debug.LogError("[❌] 다음 씬 이름이 비어 있습니다.");
            return;
        }

        StartCoroutine(LoadTargetScene(nextScene));
    }

    private IEnumerator LoadTargetScene(string sceneName)
    {
        yield return new WaitForSeconds(0.5f);

        AsyncOperation async = null;
        try
        {
            async = SceneManager.LoadSceneAsync(sceneName);
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[❌] 씬 로드 중 오류 발생: {ex.Message}");
            yield break;
        }

        if (async == null)
        {
            Debug.LogError($"[❌] 씬 \"{sceneName}\" 비동기 로드 실패 (async == null)");
            yield break;
        }

        async.allowSceneActivation = false;

        while (async.progress < 0.9f)
        {
            // 🔄 로딩 UI 업데이트 가능
            yield return null;
        }

        try
        {
            var context = UIContextProvider.GetContextForScene(sceneName);
            UIManager.Instance.SetContext(context);
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[❌] UIContext 설정 중 오류 발생: {ex.Message}");
        }

        async.allowSceneActivation = true;
    }
}