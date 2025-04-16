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

    private void Start() {
    }

    private void CreateCanvasRoots() {
        // UICanvas GameObject 생성 및 UIManager의 자식으로 설정
        var canvasGO = new GameObject("Canvas");
        canvasGO.transform.SetParent(transform, false); // 여기서 부모 설정!

        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();

        // UIRoot도 생성해서 UICanvas의 자식으로 설정
        var uiRootGO = new GameObject("UIRoot");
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
