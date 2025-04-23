using System.Collections.Generic;

public class GameUIContext : IUIPanelProvider {
    
    // 1. 경로 전부 PrefabsPanelPath.cs에 옮긴 후 Enum으로 관리: 유지보수 용이.
    
    public static readonly UIPanelType[] SupportedPanels = {
        UIPanelType.ItemPanel,
        UIPanelType.StatPanel,
        UIPanelType.WeaponPanel,
        UIPanelType.PauseMenuPanel,
        // 여기에만 나열하면 확인 가능
    };

    public Dictionary<UIPanelType, UIElementInfo> GetPanelDefinitions() =>
        new()
        {
            {
                UIPanelType.ItemPanel,
                new UIElementInfo("Prefabs/Game/Item Panel", UILayerPath.PopupLayer, AnchorPreset.BottomCenter, -180)
            },
            {
                UIPanelType.StatPanel,
                new UIElementInfo("Prefabs/Game/Stat Panel", UILayerPath.PopupLayer, AnchorPreset.StretchVerticalRight)
            },
            {
                UIPanelType.WeaponPanel,
                new UIElementInfo("Prefabs/Game/Weapon Panel", UILayerPath.PopupLayer, AnchorPreset.TopCenter, -180)
            },
            {
                UIPanelType.PauseMenuPanel,
                new UIElementInfo("Prefabs/Game/Pause Menu Panel", UILayerPath.PopupLayer, AnchorPreset.StretchAll)
            },
        };
}
