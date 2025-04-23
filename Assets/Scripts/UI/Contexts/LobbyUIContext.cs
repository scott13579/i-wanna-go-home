using System.Collections.Generic;

public class LobbyUIContext : IUIPanelProvider {
    public static readonly UIPanelType[] SupportedPanels = {
        // UIPanelType.MainBackground,
        // UIPanelType.LeftButton,
        // UIPanelType.Topic,
        // UIPanelType.SettingsPanel,
        // UIPanelType.InventoryPanel,
        UIPanelType.MainPanel,
        
    };

    public Dictionary<UIPanelType, UIElementInfo> GetPanelDefinitions() =>
        new()
        {
            {
                UIPanelType.MainPanel,
                new UIElementInfo("Prefabs/Main/Main Panel",UILayerPath.MainLayer, AnchorPreset.StretchAll)
            },
            // { 
            //     UIPanelType.MainBackground,
            //     new UIElementInfo("Prefabs/Main/PrototypeMainBackgroundPanel", UILayerPath.MainLayer, AnchorPreset.MiddleCenter) 
            // },
            // {
            //     UIPanelType.LeftButton,
            //     new UIElementInfo("Prefabs/Main/PrototypeLeftButtonPanel", UILayerPath.MainLayer, AnchorPreset.BottomLeft,30,0)
            // },
            // {
            //     UIPanelType.Topic,
            //     new UIElementInfo("Prefabs/Main/PrototypeTopicPanel", UILayerPath.MainLayer, AnchorPreset.TopCenter, 0, -300)
            // },
            // {
            //     UIPanelType.SettingsPanel, 
            //     new UIElementInfo("Prefabs/Main/PrototypeSettingsPanel", UILayerPath.PopupLayer, AnchorPreset.MiddleCenter, 0, -3000)
            // },
            // {
            //     UIPanelType.InventoryPanel, 
            //     new UIElementInfo("Prefabs/Main/PrototypeInventoryPanel", UILayerPath.PopupLayer, AnchorPreset.MiddleCenter, 0, -3000)
            // },
        };
}
