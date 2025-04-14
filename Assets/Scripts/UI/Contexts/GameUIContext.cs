using System.Collections.Generic;

public class GameUIContext : IUIPanelProvider {
    public static readonly UIPanelType[] SupportedPanels = {
        UIPanelType.MainMenu,
        UIPanelType.Inventory,
        // 여기에만 나열하면 확인 가능
    };

    public Dictionary<UIPanelType, UIElementInfo> GetPanelDefinitions() =>
        new() {
            { UIPanelType.MainMenu, new UIElementInfo("Prefabs/Lobby/LobbyPanel",UILayerPath.HUDLayer) },
            { UIPanelType.Inventory, new UIElementInfo("Prefabs/Game/GamePanel", UILayerPath.HUDLayer) }
        };
}
