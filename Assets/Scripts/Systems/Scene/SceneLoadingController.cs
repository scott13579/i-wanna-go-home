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

    // TODO 크래시 디버깅 때문에 주석 처리해놨습니다. 해제할 것
    // private IEnumerator LoadTargetScene(string sceneName)
    // {
    //     yield return new WaitForSeconds(0.5f);
    //
    //     AsyncOperation async = null;
    //     try
    //     {
    //         async = SceneManager.LoadSceneAsync(sceneName);
    //     }
    //     catch (System.Exception ex)
    //     {
    //         Debug.LogError($"[❌] 씬 로드 중 오류 발생: {ex.Message}");
    //         yield break;
    //     }
    //
    //     if (async == null)
    //     {
    //         Debug.LogError($"[❌] 씬 \"{sceneName}\" 비동기 로드 실패 (async == null)");
    //         yield break;
    //     }
    //
    //     async.allowSceneActivation = false;
    //
    //     while (async.progress < 0.9f)
    //     {
    //         // 🔄 로딩 UI 업데이트 가능
    //         yield return null;
    //     }
    //
    //     try
    //     {
    //         var context = UIContextProvider.GetContextForScene(sceneName);
    //         UIManager.Instance.SetContext(context);
    //     }
    //     catch (System.Exception ex)
    //     {
    //         Debug.LogError($"[❌] UIContext 설정 중 오류 발생: {ex.Message}");
    //     }
    //
    //     async.allowSceneActivation = true;
    // }
    // TODO 크래시 디버깅 때문에 주석 처리해놨습니다. 해제할 것 끝
    
    
    // TODO: 크래시 디버깅용 제거할 것
    private IEnumerator LoadTargetScene(string sceneName)
    {
        Debug.Log($"[LoadingSceneController] LoadTargetScene 코루틴 시작. 타겟 씬: {sceneName}"); // 시작 로그

        yield return new WaitForSeconds(0.5f);
        Debug.Log("[LoadingSceneController] 0.5초 대기 완료."); // 대기 완료 로그

        AsyncOperation async = null;
        try
        {
            Debug.Log($"[LoadingSceneController] 씬 비동기 로드 시작: {sceneName}"); // 씬 로드 시작 로그
            async = SceneManager.LoadSceneAsync(sceneName);
            Debug.Log($"[LoadingSceneController] 씬 비동기 로드 AsyncOperation 생성 완료: {(async != null)}"); // AsyncOperation 생성 확인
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
        Debug.Log("[LoadingSceneController] allowSceneActivation = false 설정됨."); // allowSceneActivation 설정 로그

        while (async.progress < 0.9f)
        {
            // 🔄 로딩 UI 업데이트 가능 - 이 안에는 상세 로깅하면 로그 파일이 너무 커지므로 자제
            yield return null;
        }

        Debug.Log($"[LoadingSceneController] 씬 로드 90% 완료 (progress >= 0.9f). UI Context 설정 단계 진입."); // 90% 로드 완료 로그

        try
        {
            Debug.Log($"[LoadingSceneController] UIContextProvider.GetContextForScene 호출 시도 씬: {sceneName}"); // ContextProvider 호출 전 로그
            var context = UIContextProvider.GetContextForScene(sceneName);
            Debug.Log($"[LoadingSceneController] UIContextProvider.GetContextForScene 결과: {(context != null ? context.GetType().Name : "null")}"); // ContextProvider 결과 로그

            Debug.Log("[LoadingSceneController] UIManager.Instance.SetContext 호출 시도."); // SetContext 호출 전 로그
            // 이 아래 줄에서 UIPanelFactory.Create -> Instantiate 크래시 발생 가능성 높음
            UIManager.Instance.SetContext(context);
            Debug.Log("[LoadingSceneController] UIManager.Instance.SetContext 호출 완료."); // SetContext 호출 성공 로그 (크래시 발생 시 이 로그는 안 찍힘)
        }
        catch (System.Exception ex) // 이 try-catch는 네이티브 크래시(SIGSEGV)를 잡지 못합니다.
        {
            Debug.LogError($"[❌] UIContext 설정 중 예상치 못한 관리되는 오류 발생: {ex.Message}"); // 관리되는 예외 발생 시 로그
        }

        Debug.Log("[LoadingSceneController] allowSceneActivation = true 설정 시도."); // allowSceneActivation 설정 시도 로그
        async.allowSceneActivation = true;
        Debug.Log("[LoadingSceneController] allowSceneActivation = true 설정 완료."); // allowSceneActivation 설정 완료 로그

        // 씬 전환 완료 후 로직이 있다면 추가 로깅

        Debug.Log($"[LoadingSceneController] LoadTargetScene 코루틴 종료. 씬 활성화 시도됨."); // 코루틴 종료 로그
    }
    // TODO: 크래시 디버깅용 제거할 것 끝

}