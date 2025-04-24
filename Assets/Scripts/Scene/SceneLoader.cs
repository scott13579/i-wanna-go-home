using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : PersistentMonoSingleton<SceneLoader>
{
    
    private void PlaySceneBGM()
    {
        string bgmName = SceneBGMMapper.GetBGMForCurrentScene();
        if (!string.IsNullOrEmpty(bgmName))
        {
            AudioManager.PlayBGM(bgmName);
        }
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
        
        PlaySceneBGM();
    }

    public void LoadScene(string sceneName, IUIPanelProvider contextToApply = null)
    {
        StartCoroutine(LoadSceneAsync(sceneName, contextToApply));
    }
    


    #region Intro 로딩용 preload

    private AsyncOperation preloadOperation;
    private bool preloadDone = false;

    /// <summary>
    /// 씬을 백그라운드에서 미리 로드하고, 전환은 보류함
    /// </summary>
    public void PreloadScene(string sceneName)
    {
        if (preloadOperation != null) return; // 중복 방지
        Debug.Log($"[SceneLoader] PreloadScene 시작: {sceneName}");
        StartCoroutine(PreloadSceneAsync(sceneName));
    }

    private IEnumerator PreloadSceneAsync(string sceneName)
    {
        preloadOperation = SceneManager.LoadSceneAsync(sceneName);
        preloadOperation.allowSceneActivation = false;

        while (preloadOperation.progress < 0.9f)
        {
            Debug.Log($"[SceneLoader] 로딩 중... progress: {preloadOperation.progress}");
            yield return null;
        }

        Debug.Log("[SceneLoader] Preload 완료");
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
        Debug.Log("[SceneLoader] ActivatePreloadedScene 호출됨");

        if (preloadOperation == null)
        {
            Debug.LogError("[SceneLoader] preloadOperation이 null입니다!");
            return;
        }

        if (!preloadDone)
        {
            Debug.LogError("[SceneLoader] preloadDone이 false입니다!");
            return;
        }

        StartCoroutine(ActivatePreloadedSceneAsync(context));
    }

    private IEnumerator ActivatePreloadedSceneAsync(IUIPanelProvider context)
    {
        Debug.Log("[SceneLoader] allowSceneActivation = true 설정");
        preloadOperation.allowSceneActivation = true;

        while (!preloadOperation.isDone)
        {
            Debug.Log($"[SceneLoader] 전환 중... progress: {preloadOperation.progress}");
            yield return null;
        }

        Debug.Log("[SceneLoader] 씬 완전히 전환 완료");

        if (context != null)
        {
            Debug.Log("[SceneLoader] UIContext 적용 시작");
            UIManager.Instance.SetContext(context);
        }

        // 👉 여기에서 한 프레임 기다려서 Awake/Start 완료 보장
        yield return null;

        // 다음 로딩을 위한 초기화
        preloadOperation = null;
        preloadDone = false;
    }

    #endregion
}
