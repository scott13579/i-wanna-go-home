using System.Collections.Generic;

public class LobbyUIContext : IUIPanelProvider {
    public Dictionary<UIPanelType, UIElementInfo> GetPanelDefinitions() =>
        new() {
            { UIPanelType.MainMenu, new UIElementInfo("Prefabs/Lobby/LobbyPanel", "UIRoot/MainArea") },
            { UIPanelType.Inventory, new UIElementInfo("Prefabs/Game/GamePanel", "UIRoot/MainArea") }
        };
}
