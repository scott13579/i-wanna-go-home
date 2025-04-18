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
            {
                UIPanelType.GameBackgroundPanel,
                new UIElementInfo("Prefabs/Game/GameBackgroundPanel", UILayerPath.HUDLayer, AnchorPreset.MiddleCenter)
            },
            {
                UIPanelType.ItemShop,
                new UIElementInfo("Prefabs/Game/ItemShop",UILayerPath.HUDLayer, AnchorPreset.TopLeft)
            },
            {
                UIPanelType.MonsterShop,
                new UIElementInfo("Prefabs/Game/MonsterShop", UILayerPath.HUDLayer, AnchorPreset.BottomRight)
            },
            {
                UIPanelType.StatusPanel, 
                new UIElementInfo("Prefabs/Game/StatusPanel", UILayerPath.HUDLayer, AnchorPreset.BottomLeft, 20, 20)
            },
            {
                UIPanelType.CenterPanel,
                new UIElementInfo("Prefabs/Game/CenterPanel", UILayerPath.HUDLayer, AnchorPreset.MiddleCenter)
            },
            {
                UIPanelType.AdditionalInfoPanel,
                new UIElementInfo("Prefabs/Game/AdditionalInfoPanel", UILayerPath.HUDLayer, AnchorPreset.TopRight)
            },
            {
                UIPanelType.SynergyPanel,
                new UIElementInfo("Prefabs/Game/SynergyPanel", UILayerPath.HUDLayer, AnchorPreset.MiddleRight)
            },
        };
}
