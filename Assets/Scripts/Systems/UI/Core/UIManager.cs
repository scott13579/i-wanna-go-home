using System;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : PersistentMonoSingleton<UIManager> {
    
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

protected override void Awake() {
    base.Awake();
    CreateScreenCanvas();   // 기존 ScreenSpace용 Canvas
    CreateWorldCanvas();    // WorldSpace용 Canvas 추가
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

// WorldCanvas 생성 메서드 추가
private void CreateWorldCanvas()
{
    var worldCanvasGO = new GameObject("WorldCanvas", typeof(RectTransform));
    worldCanvasGO.transform.SetParent(transform, false);

    var canvas = worldCanvasGO.AddComponent<Canvas>();
    canvas.renderMode = RenderMode.WorldSpace;
    worldCanvasGO.AddComponent<GraphicRaycaster>();

    var scaler = worldCanvasGO.AddComponent<CanvasScaler>();
    scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
    scaler.referenceResolution = new Vector2(1920, 1080);
    scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
    scaler.matchWidthOrHeight = 0.5f;

    // var rect = worldCanvasGO.GetComponent<RectTransform>();
    // rect.localPosition = Vector3.zero;
    // rect.localRotation = Quaternion.identity;
    // rect.localScale = Vector3.one;
    
    // 여기에 초기 Transform 값 명시적으로 설정
    var rect = worldCanvasGO.GetComponent<RectTransform>();
    rect.position = new Vector3(-18.81f, 2.3f, 30.351f);
    rect.rotation = Quaternion.Euler(0, -90, 0);
    rect.localScale = Vector3.one * 0.00043f;
    
    // Width, Height 설정
    rect.anchorMin = new Vector2(0.5f, 0.5f);
    rect.anchorMax = new Vector2(0.5f, 0.5f);
    rect.pivot = new Vector2(0.5f, 0.5f);
    rect.sizeDelta = new Vector2(1920f, 1080f);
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

    public void SetContext(IUIPanelProvider context) {
        repository.ClearAll(); // 기존 UI 모두 제거

        if (context == null) return;

        foreach (var pair in context.GetPanelDefinitions()) {
            Debug.Log($"Creating panel: {pair.Key}");

            var info = pair.Value; // isWorldSpace 체크용 변수 저장

            // 🔹 World UI 여부에 따라 부모 패널 선택
            Transform root = info.isWorldSpace
                ? transform.Find("WorldCanvas")  // WorldCanvas 하위에 생성
                : panelRoot;                     // 기존 Screen UI 생성 위치

            var panel = UIPanelFactory.Create(info, root); // 선택된 부모로 패널 생성
            repository.RegisterPanel(pair.Key, panel);
            panel.SetActive(info.startActive); // 여기를 수정!
        }
    }

    public void ShowPanel(UIPanelType type) {
        var panel = repository.GetPanel(type);
        if (panel != null) panel.SetActive(true);
    }

    public void HidePanel(UIPanelType type) {
        var panel = repository.GetPanel(type);
        if (panel != null) panel.SetActive(false);
    }

    public GameObject GetPanel(UIPanelType type) {
        return repository.GetPanel(type);
    }
    
    public T GetComponentFromPanel<T>(UIPanelType type) where T : Component {
        var panel = repository.GetPanel(type);
        return panel != null ? panel.GetComponent<T>() : null;
    }
}
