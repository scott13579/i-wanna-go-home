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
        
        public int targetFrameRate = 60; // 기본값 60FPS
    }
}