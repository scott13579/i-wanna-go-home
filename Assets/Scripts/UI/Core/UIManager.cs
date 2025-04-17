using Base;
using System;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoSingleton<UIManager> {
    
    private Transform panelRoot;
    private UIPanelRepository repository = new();

    protected override void Awake() {
        base.Awake();
        DontDestroyOnLoad(gameObject);
        Debug.Log("UIManager Start");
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
        
        // UIRoot 생성
        var uiRootGO = new GameObject("UIRoot", typeof(RectTransform)); // 🔹 RectTransform 필수
        var uiRootRect = uiRootGO.GetComponent<RectTransform>();

        // CanvasScaler 설정
        var scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        
        // Full Stretch 설정
        uiRootRect.anchorMin = Vector2.zero;
        uiRootRect.anchorMax = Vector2.one;
        uiRootRect.offsetMin = Vector2.zero;
        uiRootRect.offsetMax = Vector2.zero;
        uiRootRect.pivot = new Vector2(0.5f, 0.5f);

        uiRootGO.transform.SetParent(canvasGO.transform, false);
        panelRoot = uiRootGO.transform;
    }


    public void SetContext(IUIPanelProvider context) {
        repository.ClearAll();

        foreach (var pair in context.GetPanelDefinitions()) {
            Debug.Log($"Creating panel: {pair.Key}");
            var panel = UIPanelFactory.Create(pair.Value, panelRoot);
            repository.RegisterPanel(pair.Key, panel);
            panel.SetActive(true);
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

    public T GetPanel<T>(UIPanelType type) where T : Component {
        var panel = repository.GetPanel(type);
        return panel != null ? panel.GetComponent<T>() : null;
    }
}
