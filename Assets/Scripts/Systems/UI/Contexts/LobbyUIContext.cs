using System.Collections.Generic;
using UnityEngine;

public class LobbyUIContext : IUIPanelProvider
{
    public static readonly UIPanelType[] SupportedPanels =
    {
        // UIPanelType.MainPanel,
        UIPanelType.MainMenuPanel,
        UIPanelType.OptionsPanel,
        UIPanelType.MyPanel,
        UIPanelType.MainShopPanel,
        UIPanelType.GameStartPanel
    };

    public Dictionary<UIPanelType, UIElementInfo> GetPanelDefinitions() =>
        new()
        {
            // {
            //     UIPanelType.MainPanel,
            //     new UIElementInfo("Prefabs/Main/Main Panel", UILayerPath.MainLayer, AnchorPreset.StretchAll, 0, 0, true)
            // },
            {
                UIPanelType.MainMenuPanel,
                new UIElementInfo("Prefabs/Main/Main Menu Panel",
                    UILayerPath.MainLayer, AnchorPreset.StretchAll, 0, 0, false)
            },
            {
                UIPanelType.Logo,
                new UIElementInfo("Prefabs/Main/Logo",
                    UILayerPath.MainLayer, AnchorPreset.BottomRight, 0, 0, false)
            },
            {
                UIPanelType.GameStartPanel,
                new UIElementInfo("Prefabs/Main/Game Start Panel",
                    "", AnchorPreset.StretchAll)
                {
                    isWorldSpace = true,
                    pos = new Vector3(7.884f, 2.233f, 8.927f),
                    rot = new Vector3(0, -90, 0),
                    scale = new Vector3(0.00057f, 0.00054f, 1f)
                }
            },
            {
                UIPanelType.MyPanel,
                new UIElementInfo("Prefabs/Main/My Panel",
                    "", AnchorPreset.StretchAll)
                {
                    isWorldSpace = true,
                    pos = new Vector3(8.427f, 1.502991f, 10.0989f),
                    rot = new Vector3(90, -70.462f, 0),
                    scale = new Vector3(0.0002232468f, 0.0002056312f, 1f)
                }
            },
            {
                UIPanelType.MainShopPanel,
                new UIElementInfo("Prefabs/Main/Main Shop Panel",
                    "", AnchorPreset.StretchAll)
                {
                    isWorldSpace = true,
                    pos = new Vector3(34.833f, 2.875f, 1.642f),
                    rot = new Vector3(0, 90f, 0),
                    scale = new Vector3(0.00057f, 0.00054f, 1f)
                }
            },
            {
                UIPanelType.OptionsPanel,
                new UIElementInfo("Prefabs/Main/Options Panel",
                    "", AnchorPreset.StretchAll)
                {
                    isWorldSpace = true,
                    pos = new Vector3(7.03302f, 2.875f, -0.56f),
                    rot = new Vector3(0, -180, 0),
                    scale = new Vector3(0.00057f, 0.00054f, 1f)
                }
            }
        };
}