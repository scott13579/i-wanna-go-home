using System.Collections.Generic;

public class LobbyUIContext : IUIPanelProvider {
    public static readonly UIPanelType[] SupportedPanels = {
        UIPanelType.MainBackground,
        UIPanelType.LeftButton,
        UIPanelType.Topic,
    };

    public Dictionary<UIPanelType, UIElementInfo> GetPanelDefinitions() =>
        new() {
            { UIPanelType.MainBackground, new UIElementInfo("Prefabs/Lobby/MainBackgroundPanel", "UIRoot") },
            { UIPanelType.LeftButton, new UIElementInfo("Prefabs/Lobby/LeftButtonPanel", "UIRoot") },
            { UIPanelType.Topic, new UIElementInfo("Prefabs/Lobby/TopicPanel", "UIRoot") }
        };
}
