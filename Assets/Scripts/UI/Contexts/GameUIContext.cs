using System.Collections.Generic;
using UnityEngine;

public class GameUIContext : UIContext {
    public override Dictionary<UIPanelType, GameObject> GetPanelPrefabs() {
        return new Dictionary<UIPanelType, GameObject> {
        };
    }
}
