using System.Collections.Generic;

public class GameUIContext : IUIPanelProvider {
    public static readonly UIPanelType[] SupportedPanels = {
        UIPanelType.ItemShop,
        UIPanelType.MonsterShop,
        // 여기에만 나열하면 확인 가능
    };

    public Dictionary<UIPanelType, UIElementInfo> GetPanelDefinitions() =>
        new() {
            { UIPanelType.ItemShop, new UIElementInfo("Prefabs/Game/ItemShop",UILayerPath.HUDLayer) },
            { UIPanelType.MonsterShop, new UIElementInfo("Prefabs/Game/MonsterShop", UILayerPath.HUDLayer) }
        };
}
