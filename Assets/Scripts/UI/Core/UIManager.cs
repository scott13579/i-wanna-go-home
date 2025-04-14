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
    }

    private void Start() {
        CreateCanvasRoots();
    }

    private void CreateCanvasRoots() {
        var canvasGO = new GameObject("UICanvas");
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();

        panelRoot = new GameObject("PanelRoot").transform;
        panelRoot.SetParent(canvasGO.transform, true);
    }

    public void SetContext(IUIPanelProvider context) {
        repository.ClearAll();

        foreach (var pair in context.GetPanelDefinitions()) {
            var panel = UIPanelFactory.Create(pair.Value, panelRoot);
            repository.RegisterPanel(pair.Key, panel);
            panel.SetActive(true); // 기본 비활성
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
