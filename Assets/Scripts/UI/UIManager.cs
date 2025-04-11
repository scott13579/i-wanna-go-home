using Base;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoSingleton<UIManager> {
    private Dictionary<UIPanelType, GameObject> panelInstances = new();
    private Transform panelRoot;
    private UIContext currentContext;

    protected override void Awake() {
        base.Awake();
        if (Instance == this) {
            DontDestroyOnLoad(gameObject); // 여기에 직접 지정
            CreateCanvas();
        }
    }

    private void CreateCanvas() {
        panelRoot = new GameObject("UIRoot").transform;
        panelRoot.SetParent(transform);
    }

    public void SetContext(UIContext context) {
        ClearPanels();

        currentContext = context;
        var panelsToLoad = context.GetPanelPrefabs();

        foreach (var kvp in panelsToLoad) {
            Debug.Log($"Loading panel: {kvp.Key}");
            var panel = Instantiate(kvp.Value, panelRoot); // canvasRoot 하위에 배치
            panelInstances[kvp.Key] = panel;
        }
    }

    public T GetPanel<T>(UIPanelType type) where T : UIPanel {
        if (panelInstances.TryGetValue(type, out var panel)) {
            return panel.GetComponent<T>();
        }
        return null;
    }
    

    private void ClearPanels() {
        foreach (var panel in panelInstances.Values) {
            Destroy(panel);
        }
        panelInstances.Clear();
    }
    
    public void ShowPanel(UIPanelType type) {
        if (panelInstances.TryGetValue(type, out var panel)) {
            panel.SetActive(true);
        }
    }
    
    public void HidePanel(UIPanelType type) {
        if (panelInstances.TryGetValue(type, out var panel)) {
            panel.SetActive(false);
        }
    }
}
