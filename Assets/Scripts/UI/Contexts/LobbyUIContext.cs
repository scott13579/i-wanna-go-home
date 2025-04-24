using System.Collections.Generic;

public class LobbyUIContext : IUIPanelProvider {
    public static readonly UIPanelType[] SupportedPanels = {
        UIPanelType.MainPanel,
        
    };

    public Dictionary<UIPanelType, UIElementInfo> GetPanelDefinitions() =>
        new()
        {
            {
                UIPanelType.MainPanel,
                new UIElementInfo("Prefabs/Main/Main Panel", UILayerPath.MainLayer, AnchorPreset.StretchAll, 0, 0, true)
            }
        };
}
