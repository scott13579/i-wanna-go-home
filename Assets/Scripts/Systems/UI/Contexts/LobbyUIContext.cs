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
                    UILayerPath.MainLayer, AnchorPreset.StretchAll, 0, 0, true)
            },
            {
                UIPanelType.GameStartPanel,
                new UIElementInfo("Prefabs/Main/Game Start Panel",
                    "", AnchorPreset.StretchAll, 0, 0, true)
                {
                    isWorldSpace = true,
                    worldCanvasKey = "Computer",
                    pos = new Vector3(7.884f, 2.233f, 8.927f),
                    rot = new Vector3(0, -90, 0),
                    scale = new Vector3(0.00057f, 0.00054f, 1f)
                }
            },
            {
                UIPanelType.OptionsPanel,
                new UIElementInfo("Prefabs/Main/Options Panel",
                    "", AnchorPreset.StretchAll, 0, 0, false)
                {
                    isWorldSpace = true,
                    worldCanvasKey = "Board" // 게시판 앞에 붙는 옵션 패널
                }
            },
            {
                UIPanelType.MyPanel,
                new UIElementInfo("Prefabs/Main/My Panel",
                    "", AnchorPreset.StretchAll, 0, 0, false)
                {
                    isWorldSpace = true,
                    worldCanvasKey = "Board" // 게시판 앞에 붙는 옵션 패널
                }
            },
            {
                UIPanelType.MainShopPanel,
                new UIElementInfo("Prefabs/Main/Main Shop Panel",
                    "", AnchorPreset.StretchAll, 0, 0, false)
                {
                    isWorldSpace = true,
                    worldCanvasKey = "Board" // 게시판 앞에 붙는 옵션 패널
                }
            }
        };
}