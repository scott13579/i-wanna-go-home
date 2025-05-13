using System.Collections.Generic;

public class GameUIContext : IUIPanelProvider {
    
    // 1. 경로 전부 PrefabsPanelPath.cs에 옮긴 후 Enum으로 관리: 유지보수 용이.
    
    public static readonly UIPanelType[] SupportedPanels = {
        UIPanelType.ItemPanel,
        UIPanelType.StatPanel,
        UIPanelType.WeaponPanel,
        UIPanelType.PauseMenuPanel,
        UIPanelType.GamePanel,
        UIPanelType.ShopPanel,
        // 여기에만 나열하면 확인 가능
    };
    
    public Dictionary<UIPanelType, UIElementInfo> GetPanelDefinitions() =>
        new()
        {
            {
                UIPanelType.GamePanel,
                new UIElementInfo("Prefabs/Game/Game Panel", UILayerPath.MainLayer, AnchorPreset.StretchAll, 0, 0, true)
            },
            {
                UIPanelType.ItemPanel,
                new UIElementInfo("Prefabs/Game/Item Panel", UILayerPath.PopupLayer, AnchorPreset.BottomCenter, -180, 0, false)
            },
            {
                UIPanelType.StatPanel,
                new UIElementInfo("Prefabs/Game/Stat Panel", UILayerPath.PopupLayer, AnchorPreset.StretchVerticalRight, 0, 0, false)
            },
            {
                UIPanelType.WeaponPanel,
                new UIElementInfo("Prefabs/Game/Weapon Panel", UILayerPath.PopupLayer, AnchorPreset.TopCenter, -180, 0, false)
            },
            {
                UIPanelType.PauseMenuPanel,
                new UIElementInfo("Prefabs/Game/Pause Menu Panel", UILayerPath.PopupLayer, AnchorPreset.StretchAll, 0, 0, false)
            },
            {
                UIPanelType.ShopPanel,
                new UIElementInfo("Prefabs/Game/Shop Panel", UILayerPath.MainLayer, AnchorPreset.StretchAll, 0, 0, false)
            },
            {
                UIPanelType.OptionsPanel,
                new UIElementInfo("Prefabs/Game/Options Panel", UILayerPath.PopupLayer, AnchorPreset.StretchAll, 0, 0, false)
            },
            {
                UIPanelType.PopupPanel,
                new UIElementInfo("Prefabs/Game/Popup Panel", UILayerPath.PopupLayer, AnchorPreset.StretchAll, 0, 0, false)
            }
        };
}
