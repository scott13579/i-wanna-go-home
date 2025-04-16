using Base;
using System;
using System.Collections;

public class SceneLoader : MonoSingleton<SceneLoader> {

    private void Start() {
        DontDestroyOnLoad(this.gameObject);
    }

    public IEnumerator LoadSceneAsync(string sceneName, IUIPanelProvider contextToApply = null) {
        // 1. 로딩 화면 띄우기
        // LoadingUI.Instance.Show();

        // 2. 씬 비동기 로드
        var async = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName);
        while (!async.isDone)
            yield return null;

        // 3. UIContext 적용
        if (contextToApply != null)
            UIManager.Instance.SetContext(contextToApply);

        // 4. 로딩 UI 닫기
        // LoadingUI.Instance.Hide();
    }

    public void LoadScene(string sceneName, IUIPanelProvider contextToApply = null) {
        StartCoroutine(LoadSceneAsync(sceneName, contextToApply));
    }
}
