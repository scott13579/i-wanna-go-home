using System.Collections.Generic;
using UnityEngine;

public class LobbyUIContext : UIContext
{
    public override Dictionary<UIPanelType, GameObject> GetPanelPrefabs()
    {
        return new Dictionary<UIPanelType, GameObject>
        {
            { UIPanelType.MainMenu, Resources.Load<GameObject>("Prefabs/Lobby/MainMenuPanel") },
            { UIPanelType.Settings, Resources.Load<GameObject>("Prefabs/Lobby/SettingsPanel") }
        };
    }
}
