using System.Collections.Generic;

public class GameUIContext : IUIPanelProvider {
    public static readonly UIPanelType[] SupportedPanels = {
        UIPanelType.GameBackgroundPanel,
        UIPanelType.ItemShop,
        UIPanelType.MonsterShop,
        UIPanelType.StatusPanel,
        UIPanelType.CenterPanel,
        UIPanelType.AdditionalInfoPanel,
        UIPanelType.SynergyPanel,
        // 여기에만 나열하면 확인 가능
    };

    public Dictionary<UIPanelType, UIElementInfo> GetPanelDefinitions() =>
        new() {
            { UIPanelType.GameBackgroundPanel, new UIElementInfo("Prefabs/Game/GameBackgroundPanel", UILayerPath.HUDLayer) },
            { UIPanelType.ItemShop, new UIElementInfo("Prefabs/Game/ItemShop",UILayerPath.HUDLayer) },
            { UIPanelType.MonsterShop, new UIElementInfo("Prefabs/Game/MonsterShop", UILayerPath.HUDLayer) },
            { UIPanelType.StatusPanel, new UIElementInfo("Prefabs/Game/StatusPanel", UILayerPath.HUDLayer) },
            { UIPanelType.CenterPanel, new UIElementInfo("Prefabs/Game/CenterPanel", UILayerPath.HUDLayer) },
            { UIPanelType.AdditionalInfoPanel, new UIElementInfo("Prefabs/Game/AdditionalInfoPanel", UILayerPath.HUDLayer) },
            { UIPanelType.SynergyPanel, new UIElementInfo("Prefabs/Game/SynergyPanel", UILayerPath.HUDLayer) },
        };
}
