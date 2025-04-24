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
    
    private AsyncOperation preloadOperation;
    private bool preloadDone = false;
    private string preloadedSceneName; // ✅ 프리로드된 씬 이름 저장용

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
        {
            Debug.Log($"[SceneLoader] SetContext: {sceneName}");
            UIManager.Instance.SetContext(contextToApply);
        }

        // 4. 로딩 UI 닫기
        // LoadingUI.Instance.Hide();
        
        PlaySceneBGM();
    }

    public void LoadScene(string sceneName)
    {
        // 현재 씬 이름을 저장
        SceneTransitionData.PreviousScene = SceneManager.GetActiveScene().name;
        StartCoroutine(LoadSceneAsync(sceneName, GetContextForScene(sceneName)));
    }
    


    public void PreloadScene(string sceneName)
    {
        if (preloadOperation != null) return;

        preloadedSceneName = sceneName; // ✅ 프리로드 대상 씬 이름 저장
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

    public bool IsPreloadComplete() => preloadDone;

    public void ActivatePreloadedScene()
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

        // ✅ 자동으로 UIContext 적용
        var context = GetContextForScene(preloadedSceneName);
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

        yield return null;

        preloadOperation = null;
        preloadDone = false;
        preloadedSceneName = null;
    }

    private IUIPanelProvider GetContextForScene(string sceneName)
    {
        return sceneName switch
        {
            "Prototype Main"   => new LobbyUIContext(),
            "Prototype Select" => new SelectUIContext(),
            "Prototype Game"   => new GameUIContext(),
            _ => null
        };
    }
}
