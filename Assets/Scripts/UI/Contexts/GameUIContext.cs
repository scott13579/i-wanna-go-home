using System.Collections.Generic;

public class GameUIContext : IUIPanelProvider {
    
    // 1. 경로 전부 PrefabsPanelPath.cs에 옮긴 후 Enum으로 관리: 유지보수 용이.
    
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
                new UIElementInfo("Prefabs/Game/PrototypeGameBackgroundPanel", UILayerPath.HUDLayer, AnchorPreset.MiddleCenter)
            },
            {
                UIPanelType.ItemShop,
                new UIElementInfo("Prefabs/Game/PrototypeItemShop",UILayerPath.HUDLayer, AnchorPreset.TopLeft)
            },
            {
                UIPanelType.MonsterShop,
                new UIElementInfo("Prefabs/Game/PrototypeMonsterShop", UILayerPath.HUDLayer, AnchorPreset.BottomRight)
            },
            {
                UIPanelType.StatusPanel, 
                new UIElementInfo("Prefabs/Game/PrototypeStatusPanel", UILayerPath.HUDLayer, AnchorPreset.BottomLeft, 20, 20)
            },
            {
                UIPanelType.CenterPanel,
                new UIElementInfo("Prefabs/Game/PrototypeCenterPanel", UILayerPath.HUDLayer, AnchorPreset.MiddleCenter)
            },
            {
                UIPanelType.AdditionalInfoPanel,
                new UIElementInfo("Prefabs/Game/PrototypeAdditionalInfoPanel", UILayerPath.HUDLayer, AnchorPreset.TopRight)
            },
            {
                UIPanelType.SynergyPanel,
                new UIElementInfo("Prefabs/Game/PrototypeSynergyPanel", UILayerPath.HUDLayer, AnchorPreset.MiddleRight)
            },
        };
}
