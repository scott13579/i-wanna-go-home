using System.Collections.Generic;

public class LobbyUIContext : IUIPanelProvider {
    public static readonly UIPanelType[] SupportedPanels = {
        UIPanelType.MainBackground,
        UIPanelType.LeftButton,
        UIPanelType.Topic,
        UIPanelType.SettingsPanel,
        UIPanelType.InventoryPanel,
    };

    public Dictionary<UIPanelType, UIElementInfo> GetPanelDefinitions() =>
        new() {
            { UIPanelType.MainBackground, new UIElementInfo("Prefabs/Lobby/MainBackgroundPanel", UILayerPath.MainLayer) },
            { UIPanelType.LeftButton, new UIElementInfo("Prefabs/Lobby/LeftButtonPanel", UILayerPath.MainLayer) },
            { UIPanelType.Topic, new UIElementInfo("Prefabs/Lobby/TopicPanel", UILayerPath.MainLayer) },
            { UIPanelType.SettingsPanel, new UIElementInfo("Prefabs/Lobby/SettingsPanel", UILayerPath.PopupLayer) },
            { UIPanelType.InventoryPanel, new UIElementInfo("Prefabs/Lobby/InventoryPanel", UILayerPath.PopupLayer) },
        };
}
