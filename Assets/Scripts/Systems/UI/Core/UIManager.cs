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

    private Transform panelRoot;
    private UIPanelRepository repository = new();

    private Dictionary<string, Transform> worldCanvasDict = new(); //   여러 WorldCanvas 관리용 딕셔너리

    //  WorldCanvas 위치/회전/스케일 프리셋
    private readonly Dictionary<string, (Vector3 pos, Vector3 rot, Vector3 scale)> worldCanvasPresets =
        new()
        {
            { "Computer", (new Vector3(-18.81f, 2.3f, 30.33f), new Vector3(0, -90, 0), new Vector3(0.00041f, 0.00041f, 0.00041f)) },
            { "Board",    (new Vector3(-19.956f, 3.001f, 22.314f),  new Vector3(0, 180f, 0), new Vector3(0.00052f, 0.00052f, 0.00052f)) }
        };

    protected override void Awake()
    {
        base.Awake();
        CreateScreenCanvas();

        //   미리 정의한 WorldCanvas 전부 생성
        foreach (var pair in worldCanvasPresets)
        {
            CreateWorldCanvas(pair.Key, pair.Value.pos, pair.Value.rot, pair.Value.scale);
        }

        //   기본(Default) 캔버스 생성 (혹시 키 없이 사용하는 경우 대비)
        if (!worldCanvasDict.ContainsKey("Default"))
        {
            CreateWorldCanvas("Default", new Vector3(0, 0, 0), Vector3.zero, Vector3.one * 0.001f);
        }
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
        panelRoot = uiRootGO.transform;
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

    // 여러 WorldCanvas를 키값으로 구분해서 생성
    public void CreateWorldCanvas(string key, Vector3 position, Vector3 rotationEuler, Vector3 scale)
    {
        string canvasName = key == "Default" ? "WorldCanvas" : $"WorldCanvas_{key}";
        if (worldCanvasDict.ContainsKey(key)) return;

        var worldCanvasGO = new GameObject(canvasName, typeof(RectTransform));
        worldCanvasGO.transform.SetParent(transform, false);

        // 위치, 회전, 스케일 설정
        worldCanvasGO.transform.localPosition = position;
        worldCanvasGO.transform.localRotation = Quaternion.Euler(rotationEuler);
        worldCanvasGO.transform.localScale = scale;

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

        worldCanvasDict[key] = worldCanvasGO.transform;
    }

    public void SetContext(IUIPanelProvider context)
    {
        repository.ClearAll(); // 기존 UI 모두 제거

        if (context == null) return;

        foreach (var pair in context.GetPanelDefinitions())
        {
            Debug.Log($"Creating panel: {pair.Key}");

            var info = pair.Value;

            //   World UI 여부에 따라 부모 패널 선택
            Transform root;
            if (info.isWorldSpace)
            {
                string key = string.IsNullOrEmpty(info.worldCanvasKey) ? "Default" : info.worldCanvasKey;

                if (!worldCanvasDict.TryGetValue(key, out root))
                {
                    Debug.LogError($"[UIManager] WorldCanvas with key '{key}' not found! '{pair.Key}' 패널은 생성 실패.");
                    continue;
                }
            }
            else
            {
                root = panelRoot;
            }

            var panel = UIPanelFactory.Create(info, root); // 선택된 부모에 패널 생성
            repository.RegisterPanel(pair.Key, panel);
            panel.SetActive(info.startActive);
        }
    }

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
