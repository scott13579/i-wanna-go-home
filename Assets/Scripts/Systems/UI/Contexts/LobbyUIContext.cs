using System.Collections.Generic;

public class LobbyUIContext : IUIPanelProvider {
    public static readonly UIPanelType[] SupportedPanels = {
        // UIPanelType.MainPanel,
        UIPanelType.MainMenuPanel,
        UIPanelType.OptionsPanel,
        UIPanelType.MyPanel,
        UIPanelType.MainShopPanel,
        UIPanelType.GameStartPanel
        
    };

    public Dictionary<UIPanelType, UIElementInfo> GetPanelDefinitions() =>
        new()
        {
            // {
            //     UIPanelType.MainPanel,
            //     new UIElementInfo("Prefabs/Main/Main Panel", UILayerPath.MainLayer, AnchorPreset.StretchAll, 0, 0, true)
            // },
            {
                UIPanelType.MainMenuPanel,
                new UIElementInfo("Prefabs/Main/Main Menu Panel", 
                    UILayerPath.MainLayer, AnchorPreset.StretchAll, 0, 0, true)
            },
            {
                UIPanelType.OptionsPanel,
                new UIElementInfo("Prefabs/Main/Options Panel", 
                    UILayerPath.PopupLayer, AnchorPreset.StretchAll, 0, 0, false)
            },
            {
                UIPanelType.MyPanel,
                new UIElementInfo("Prefabs/Main/My Panel", 
                    UILayerPath.PopupLayer, AnchorPreset.StretchAll, 0, 0, false)
            },
            {
                UIPanelType.MainShopPanel,
                new UIElementInfo("Prefabs/Main/Main Shop Panel", 
                    UILayerPath.PopupLayer, AnchorPreset.StretchAll, 0, 0, false)
            },
            {
                UIPanelType.GameStartPanel,
                new UIElementInfo("Prefabs/Main/Game Start Panel", 
                        "", AnchorPreset.StretchAll, 0, 0, false)
                    {isWorldSpace = true}
            }
        };
}
