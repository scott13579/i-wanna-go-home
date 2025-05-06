using UnityEngine;

/// <summary>
/// 월드 공간(World Space)에 UI 프리팹을 생성하고 배치하는 매니저
/// </summary>
public class WorldUIManager : MonoBehaviour
{
    [Header("World UI 설정")]
    [Tooltip("월드 공간에 UI를 배치할 부모 Transform")]
    [SerializeField] private Transform worldCanvasRoot;

    [Tooltip("생성할 World UI 프리팹")]
    [SerializeField] private GameObject worldUIPrefab;

        private void Start()
        {
            // 테스트용: 게임 시작 시 UI 한 개 자동 생성
            CreateWorldUI(
                new Vector3(-15f, 3f, 30f),               // 위치
                new Vector3(0f, 90f, 0f),                 // 회전
                new Vector3(0.005f, 0.005f, 0.005f)       // 스케일
            );
        }
    /// <summary>
    /// WorldCanvas 하위에 UI 프리팹을 생성하고 지정한 위치/회전/스케일로 배치합니다.
    /// </summary>
    /// <param name="position">Local Position</param>
    /// <param name="rotation">Local Rotation (Euler)</param>
    /// <param name="scale">Local Scale</param>
    /// <returns>생성된 UI GameObject</returns>
    public GameObject CreateWorldUI(Vector3 position, Vector3 rotation, Vector3 scale)
    {
        if (worldCanvasRoot == null || worldUIPrefab == null)
        {
            Debug.LogError("[WorldUIManager] worldCanvasRoot 또는 worldUIPrefab이 할당되지 않았습니다.");
            return null;
        }

        // UI 프리팹 생성 및 부모 설정
        GameObject uiInstance = Instantiate(worldUIPrefab, worldCanvasRoot);

        // 위치, 회전, 스케일 적용
        uiInstance.transform.localPosition = position;
        uiInstance.transform.localEulerAngles = rotation;
        uiInstance.transform.localScale = scale;

        return uiInstance;
    }
}