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
        new()
        {
            { 
                UIPanelType.MainBackground,
                new UIElementInfo("Prefabs/Main/MainBackgroundPanel", UILayerPath.MainLayer, AnchorPreset.MiddleCenter) 
            },
            {
                UIPanelType.LeftButton,
                new UIElementInfo("Prefabs/Main/LeftButtonPanel", UILayerPath.MainLayer, AnchorPreset.BottomLeft,30,0)
            },
            {
                UIPanelType.Topic,
                new UIElementInfo("Prefabs/Main/TopicPanel", UILayerPath.MainLayer, AnchorPreset.TopCenter, 0, -300)
            },
            {
                UIPanelType.SettingsPanel, 
                new UIElementInfo("Prefabs/Main/SettingsPanel", UILayerPath.PopupLayer, AnchorPreset.MiddleCenter, 0, -3000)
            },
            {
                UIPanelType.InventoryPanel, 
                new UIElementInfo("Prefabs/Main/InventoryPanel", UILayerPath.PopupLayer, AnchorPreset.MiddleCenter, 0, -3000)
            },
        };
}
