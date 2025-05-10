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
            }
        };
}