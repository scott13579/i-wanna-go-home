using System;
using Managers.Settings.SettingCategories;

namespace Managers.Settings
{
    [Serializable]
    public class SettingsData
    {
        public SoundSettings soundSettings = new SoundSettings();
        public GraphicsSettings graphicsSettings = new GraphicsSettings();
        public GameplaySettings gameplaySettings = new GameplaySettings();
        public UISettings uiSettings = new UISettings();
    }
}
