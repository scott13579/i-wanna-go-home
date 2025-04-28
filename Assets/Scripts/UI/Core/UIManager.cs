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
        CreateCanvasRoots();
    }

    private void Start() 
    {
        
    }

    private void CreateCanvasRoots()
    {
        // Canvas 생성
        var canvasGO = new GameObject("Canvas", typeof(RectTransform)); // 🔹 RectTransform 명시
        canvasGO.transform.SetParent(transform, false);

        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<GraphicRaycaster>();
    
        // CanvasScaler 설정
        var scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
    
        // UIRoot 생성
        var uiRootGO = new GameObject("UIRoot", typeof(RectTransform)); // 🔹 RectTransform 필수
        var uiRootRect = uiRootGO.GetComponent<RectTransform>();

        // Full Stretch 설정
        uiRootRect.anchorMin = Vector2.zero;
        uiRootRect.anchorMax = Vector2.one;
        uiRootRect.offsetMin = Vector2.zero;
        uiRootRect.offsetMax = Vector2.zero;
        uiRootRect.pivot = new Vector2(0.5f, 0.5f);

        // 하위 레이어들 생성
        CreateLayer("HUDLayer", uiRootGO.transform);
        CreateLayer("MainLayer", uiRootGO.transform);
        CreateLayer("PopupLayer", uiRootGO.transform);

        uiRootGO.transform.SetParent(canvasGO.transform, false);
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

    public void SetContext(IUIPanelProvider context) {
        repository.ClearAll(); // 기존 UI 모두 제거

        if (context == null) return;

        foreach (var pair in context.GetPanelDefinitions()) {
            Debug.Log($"Creating panel: {pair.Key}");
            var panel = UIPanelFactory.Create(pair.Value, panelRoot);
            repository.RegisterPanel(pair.Key, panel);
            panel.SetActive(pair.Value.startActive); // ✅ 여기를 수정!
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
