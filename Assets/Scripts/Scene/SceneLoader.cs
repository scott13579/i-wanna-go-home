using Base;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoSingleton<SceneLoader>
{
    private void Start()
    {
        DontDestroyOnLoad(this.gameObject);
    }
    
    public IEnumerator LoadSceneAsync(string sceneName, IUIPanelProvider contextToApply = null)
    {
        // 1. 로딩 화면 띄우기
        // LoadingUI.Instance.Show();

        // 2. 씬 비동기 로드
        var async = SceneManager.LoadSceneAsync(sceneName);
        while (!async.isDone)
            yield return null;

        // 3. UIContext 적용
        if (contextToApply != null)
            UIManager.Instance.SetContext(contextToApply);

        // 4. 로딩 UI 닫기
        // LoadingUI.Instance.Hide();
    }

    public void LoadScene(string sceneName, IUIPanelProvider contextToApply = null)
    {
        StartCoroutine(LoadSceneAsync(sceneName, contextToApply));
    }


    # region Intro 로딩용 preload

    private AsyncOperation preloadOperation;
    private bool preloadDone = false;

    /// <summary>
    /// 씬을 백그라운드에서 미리 로드하고, 전환은 보류함
    /// </summary>
    public void PreloadScene(string sceneName)
    {
        if (preloadOperation != null) return; // 중복 방지
        StartCoroutine(PreloadSceneAsync(sceneName));
    }

    private IEnumerator PreloadSceneAsync(string sceneName)
    {
        preloadOperation = SceneManager.LoadSceneAsync(sceneName);
        preloadOperation.allowSceneActivation = false;

        while (preloadOperation.progress < 0.9f)
            yield return null;

        preloadDone = true;
    }

    /// <summary>
    /// 프리로딩 완료 여부 반환
    /// </summary>
    public bool IsPreloadComplete()
    {
        return preloadDone;
    }

    /// <summary>
    /// 프리로딩된 씬을 실제로 전환
    /// </summary>
    public void ActivatePreloadedScene(IUIPanelProvider context = null)
    {
        if (preloadOperation == null || !preloadDone) return;
        StartCoroutine(ActivatePreloadedSceneAsync(context));
    }

    private IEnumerator ActivatePreloadedSceneAsync(IUIPanelProvider context)
    {
        preloadOperation.allowSceneActivation = true;

        while (!preloadOperation.isDone)
            yield return null;

        if (context != null)
            UIManager.Instance.SetContext(context);
    }
    
    #endregion
}