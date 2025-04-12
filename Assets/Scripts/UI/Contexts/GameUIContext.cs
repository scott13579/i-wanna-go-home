using System.Collections.Generic;
using UnityEngine;

public class GameUIContext : IUIPanelProvider {
    public Dictionary<UIPanelType, UIElementInfo> GetPanelDefinitions() => new();
}
