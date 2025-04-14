using System.Collections.Generic;
using UnityEngine;

public class UIPanelRepository {
    private readonly Dictionary<UIPanelType, GameObject> panels = new();

    public void RegisterPanel(UIPanelType type, GameObject instance) => panels[type] = instance;

    public GameObject GetPanel(UIPanelType type) => panels.TryGetValue(type, out var panel) ? panel : null;

    public void ClearAll() {
        foreach (var panel in panels.Values) Object.Destroy(panel);
        panels.Clear();
    }
}
