using UnityEngine;

namespace Managers.Settings.SettingCategories
{
    [System.Serializable]
    public class GraphicsSettings
    {
        public int resolutionWidth = 1920;
        public int resolutionHeight = 1080;
        public bool isFullScreen = true;
        public FullScreenMode screenMode = FullScreenMode.FullScreenWindow;
        public int qualityLevel = 2; // 0=Low, 1=Medium, 2=High
        // 필요 시 frameRate, brightness 등 필드 확장 가능
    }
}