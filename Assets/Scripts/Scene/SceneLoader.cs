using System.Collections;
using Managers.Settings;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : PersistentMonoSingleton<SceneLoader>
{
    
    private void PlaySceneBGM()
    {
        string bgmName = SceneBGMMapper.GetBGMForCurrentScene();
        if (!string.IsNullOrEmpty(bgmName))
        {
            SettingsManager.Instance.AudioSettings.PlayBGM(bgmName);
        }
    }
    
    private AsyncOperation preloadOperation;
    private bool preloadDone = false;
    private string preloadedSceneName; // ✅ 프리로드된 씬 이름 저장용

    // 안쓰는것같아서 주석처리
    /// <summary>
    /// 비동기 씬 전환 + UIContext 세팅
    /// </summary>
    // public IEnumerator LoadSceneAsync(string sceneName, IUIPanelProvider contextToApply = null)
    // {
    //     // 1. 로딩 화면 띄우기
    //     // LoadingUI.Instance.Show();
    //
    //     // 2. 씬 비동기 로드
    //     var async = SceneManager.LoadSceneAsync(sceneName);
    //     while (!async.isDone)
    //         yield return null;
    //
    //     // 3. UIContext 적용
    //     if (contextToApply != null)
    //     {
    //         Debug.Log($"[SceneLoader] SetContext: {sceneName}");
    //         UIManager.Instance.SetContext(contextToApply);
    //     }
    //
    //     // 4. 로딩 UI 닫기
    //     // LoadingUI.Instance.Hide();
    //     
    //     PlaySceneBGM();
    // }
    //
    // /// <summary>
    // /// 간단한 동기 로딩 → UIContext 자동 적용
    // /// </summary>
    // public void LoadScene(string sceneName)
    // {
    //     StartCoroutine(LoadSceneAsync(sceneName, GetContextForScene(sceneName)));
    // }
    

    /// <summary>
    /// 미리 씬 로딩 준비 (씬 전환 없이 백그라운드 로드)
    /// </summary>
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

    /// <summary>
    /// 외부에서 로딩 완료 여부 확인
    /// </summary>
    public bool IsPreloadComplete() => preloadDone;

    /// <summary>
    /// 미리 로드된 씬을 실제로 전환
    /// </summary>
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

        var context = GetContextForScene(preloadedSceneName); // ✅ 자동으로 UIContext 적용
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

        // 🔄 구조 정리용: 다음 전환 시 영향 없도록 초기화
        SceneTransitionData.Reset();


        if (SceneManager.GetActiveScene().name == "Game Scene")
        {
            GameManager.Instance.StageSceneLoaded();
        }
    }

    /// <summary>
    /// 씬 이름에 따른 UIContext 매핑
    /// </summary>
    private IUIPanelProvider GetContextForScene(string sceneName)
    {
        return sceneName switch
        {
            "Main Scene"   => new LobbyUIContext(),
            "Char Select Scene" => new SelectUIContext(),
            "Game Scene"   => new GameUIContext(),
            "End Scene" => new EndUIContext(),
            _ => null
        };
    }
}
