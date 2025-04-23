using System.Collections.Generic;
using UnityEngine;

public class SelectUIContext : IUIPanelProvider
{
    public static readonly UIPanelType[] SupportedPanels =
    {
        UIPanelType.SelectPanel,
    };
    
    public Dictionary<UIPanelType, UIElementInfo> GetPanelDefinitions() =>
    new()
    {
        {
            UIPanelType.SelectPanel,
            new UIElementInfo("Prefabs/Select/Char Select Panel", UILayerPath.MainLayer, AnchorPreset.StretchAll, 0, 0, true)
        }
    };
}
