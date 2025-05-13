using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : PersistentMonoSingleton<UIManager>
{
    // 1. 모든 Controller를 interface로 상속 
    //   - interface에는 UpdateData(object data) 필수 사용
    /**
     * 시나리오 1
     * Panel -> GameManger 데이터 전송: GameManager.Instance.UpdateData(object data)
     */
    /**
     * 시나리오 2
     * GameManager -> Panel 데이터 전송: UIManager.Instance.GetPanel<PanelType>(UIPanelType).UpdateData(object data)
     */
    // 2. UIPanelRepository에 스크립트 등록 코드 추가
    private Transform screenPanelRoot;

    private Transform worldPanelRoot;
    private UIPanelRepository repository = new();
    
    [SerializeField] private CoinUIController coinUIController;
    public CoinUIController CoinUI => coinUIController;

    //  WorldCanvas 위치/회전/스케일 프리셋
    private readonly Dictionary<string, (Vector3 pos, Vector3 rot, Vector3 scale)> worldCanvasPresets =
        new()
        {
            {
                "Computer",
                (new Vector3(7.884f, 2.233f, 8.927f), new Vector3(0, -90, 0), new Vector3(0.00057f, 0.00054f, 1f))
            },
            {
                "Board",
                (new Vector3(-19.956f, 3.001f, 22.314f), new Vector3(0, 180f, 0),
                    new Vector3(0.00052f, 0.00052f, 0.00052f))
            }
        };

    protected override void Awake()
    {
        base.Awake();
        CreateScreenCanvas();
        CreateWorldCanvas();
    }
    
    // 게임 씬 진입 시 외부에서 호출됨
    public void TryFindCoinUIController()
    {
        coinUIController = GameObject.FindObjectOfType<CoinUIController>();

        if (coinUIController != null)
            Debug.Log("[UIManager] CoinUIController 연결 성공");
        else
            Debug.LogWarning("[UIManager] CoinUIController 연결 실패");
    }

    // 기존 CreateCanvasRoots → CreateScreenCanvas 로 이름 변경
    private void CreateScreenCanvas()
    {
        var screenCanvasGO = new GameObject("ScreenCanvas", typeof(RectTransform));
        screenCanvasGO.transform.SetParent(transform, false);

        var canvas = screenCanvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        screenCanvasGO.AddComponent<GraphicRaycaster>();

        var scaler = screenCanvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        var uiRootGO = new GameObject("UIRoot", typeof(RectTransform));
        var uiRootRect = uiRootGO.GetComponent<RectTransform>();

        uiRootRect.anchorMin = Vector2.zero;
        uiRootRect.anchorMax = Vector2.one;
        uiRootRect.offsetMin = Vector2.zero;
        uiRootRect.offsetMax = Vector2.zero;
        uiRootRect.pivot = new Vector2(0.5f, 0.5f);

        CreateLayer("HUDLayer", uiRootGO.transform);
        CreateLayer("MainLayer", uiRootGO.transform);
        CreateLayer("PopupLayer", uiRootGO.transform);

        uiRootGO.transform.SetParent(screenCanvasGO.transform, false);
        screenPanelRoot = uiRootGO.transform;
    }

    // 여러 WorldCanvas를 키값으로 구분해서 생성
    public void CreateWorldCanvas()
    {
        string canvasName = "WorldCanvas";

        var worldCanvasGO = new GameObject(canvasName, typeof(RectTransform));
        worldCanvasGO.transform.SetParent(transform, false);

        var canvas = worldCanvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        worldCanvasGO.AddComponent<GraphicRaycaster>();

        var scaler = worldCanvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        // 크기 설정
        var rect = worldCanvasGO.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(1920f, 1080f);
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        worldPanelRoot = worldCanvasGO.transform;
    }

    // 레이어 생성 메소드
    private void CreateLayer(string name, Transform parent)
    {
        var layerGO = new GameObject(name, typeof(RectTransform));
        var rect = layerGO.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.pivot = new Vector2(0.5f, 0.5f);
    }
    // TODO: 크래시 디버깅을 위해 주석화. 해제할 것
    // public void SetContext(IUIPanelProvider context)
    // {
    //     repository.ClearAll(); // 기존 UI 모두 제거
    //
    //     if (context == null) return;
    //
    //     foreach (var pair in context.GetPanelDefinitions())
    //     {
    //         Debug.Log($"Creating panel: {pair.Key}");
    //
    //         var info = pair.Value;
    //
    //         //   World UI 여부에 따라 부모 패널 선택
    //         Transform root = info.isWorldSpace ? worldPanelRoot : screenPanelRoot;
    //
    //         var panel = UIPanelFactory.Create(info, root); // 선택된 부모에 패널 생성
    //         repository.RegisterPanel(pair.Key, panel);
    //         panel.SetActive(info.startActive);
    //     }
    // }
    // TODO: 크래시 디버깅을 위해 주석화. 해제할 것 끝
    
    // TODO: 크래시 디버깅용 제거할 것
    public void SetContext(IUIPanelProvider context)
    {
        Debug.Log($"[UIManager] SetContext 메서드 진입. 전달받은 context: {(context != null ? context.GetType().Name : "null")}"); // 🔹 진입 로그

        Debug.Log("[UIManager] repository.ClearAll() 호출 시도."); // 🔹 ClearAll 전 로그
        repository.ClearAll(); // 기존 UI 모두 제거
        Debug.Log("[UIManager] repository.ClearAll() 호출 완료."); // 🔹 ClearAll 후 로그

        if (context == null)
        {
            Debug.LogWarning("[UIManager] 전달받은 context가 null이므로 UI 설정을 건너뜁니다."); // 🔹 context null 로그
            return;
        }

        var panelDefinitions = context.GetPanelDefinitions();
        Debug.Log($"[UIManager] Context에서 {panelDefinitions.Count}개의 PanelDefinition 가져옴."); // 🔹 패널 개수 로그

        foreach (var pair in panelDefinitions)
        {
            Debug.Log($"[UIManager] --- 패널 생성 시작: Key = {pair.Key} ---"); // 🔹 각 패널 생성 시작 로그

            var info = pair.Value;

            //   World UI 여부에 따라 부모 패널 선택
            Transform root = info.isWorldSpace ? worldPanelRoot : screenPanelRoot;

            Debug.Log($"[UIManager] 패널 정보: PrefabPath='{info.prefabPath}', ParentPath='{info.parentPath}', IsWorldSpace='{info.isWorldSpace}', StartActive='{info.startActive}'"); // 🔹 패널 정보 로그
            Debug.Log($"[UIManager] 선택된 부모 Root: {(root != null ? root.gameObject.name : "null")}, IsWorldSpace: {info.isWorldSpace}"); // 🔹 부모 Root 로그

            // 🔹 UIPanelFactory.Create 호출 직전 로그 - 이 다음 줄에서 크래시 발생 가능성 높음
            Debug.Log($"[UIManager] UIPanelFactory.Create 호출 시도. Info: PrefabPath='{info.prefabPath}', Root: {(root != null ? root.gameObject.name : "null")}");

            var panel = UIPanelFactory.Create(info, root); // 선택된 부모에 패널 생성

            // 🔹 이 아래 로그들은 크래시 발생 시 찍히지 않습니다.
            if (panel != null)
            {
                Debug.Log($"[UIManager] UIPanelFactory.Create 호출 완료. 생성된 패널 이름: {panel.name}"); // 🔹 생성 완료 로그
                repository.RegisterPanel(pair.Key, panel);
                Debug.Log($"[UIManager] 패널 {pair.Key} Repository에 등록 완료."); // 🔹 등록 완료 로그
                panel.SetActive(info.startActive);
                Debug.Log($"[UIManager] 패널 {pair.Key} SetActive({info.startActive}) 완료."); // 🔹 Active 설정 완료 로그
            }
            else
            {
                Debug.LogError($"[UIManager] UIPanelFactory.Create가 null을 반환했습니다. 패널 Key: {pair.Key}"); // 🔹 생성 실패 로그
            }

            Debug.Log($"[UIManager] --- 패널 생성 종료: Key = {pair.Key} ---"); // 🔹 각 패널 생성 종료 로그
        }

        Debug.Log("[UIManager] SetContext 메서드 종료."); // 🔹 종료 로그
    }
    // TODO: 크래시 디버깅용 제거할 것 끝

    public void ShowPanel(UIPanelType type)
    {
        var panel = repository.GetPanel(type);
        if (panel != null) panel.SetActive(true);
    }

    public void HidePanel(UIPanelType type)
    {
        var panel = repository.GetPanel(type);
        if (panel != null) panel.SetActive(false);
    }

    public GameObject GetPanel(UIPanelType type)
    {
        return repository.GetPanel(type);
    }

    public T GetComponentFromPanel<T>(UIPanelType type) where T : Component
    {
        var panel = repository.GetPanel(type);
        return panel != null ? panel.GetComponent<T>() : null;
    }
}