using System.Collections.Generic;
using UnityEngine;

public class SelectUIContext : IUIPanelProvider
{
    public static readonly UIPanelType[] SupportedPanels =
    {
        UIPanelType.SelectPanel,
        UIPanelType.UnlockPopupPanel,
    };
    
    public Dictionary<UIPanelType, UIElementInfo> GetPanelDefinitions() =>
    new()
    {
        {
            UIPanelType.SelectPanel,
            new UIElementInfo("Prefabs/Select/Char Select Panel", UILayerPath.MainLayer, AnchorPreset.StretchAll, 0, 0, true)
        },
        {
        UIPanelType.UnlockPopupPanel,
        new UIElementInfo("Prefabs/Select/Unlock Popup Panel", UILayerPath.PopupLayer, AnchorPreset.StretchAll, 0, 0, false)
    }
    };
}
