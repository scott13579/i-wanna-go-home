using System.Collections.Generic;

public class EndUIContext : IUIPanelProvider {
    public static readonly UIPanelType[] SupportedPanels = {
        UIPanelType.VictoryPanel,
        UIPanelType.FailPanel
        
    };

    public Dictionary<UIPanelType, UIElementInfo> GetPanelDefinitions() =>
        new()
        {
            {
                UIPanelType.VictoryPanel,
                new UIElementInfo("Prefabs/End/Victory Panel", UILayerPath.MainLayer, AnchorPreset.StretchAll, 0, 0, false)
            },
            {
                UIPanelType.FailPanel,
                new UIElementInfo("Prefabs/End/Fail Panel", UILayerPath.MainLayer, AnchorPreset.StretchAll, 0, 0, false)
            },
            {
                UIPanelType.OptionsPanel,
                new UIElementInfo("Prefabs/Main/Options Panel", UILayerPath.PopupLayer, AnchorPreset.StretchAll, 0, 0, false)
            },
            {
                UIPanelType.PopupPanel,
                new UIElementInfo("Prefabs/Main/Popup Panel", UILayerPath.PopupLayer, AnchorPreset.StretchAll, 0, 0, false)
            }
        };
}