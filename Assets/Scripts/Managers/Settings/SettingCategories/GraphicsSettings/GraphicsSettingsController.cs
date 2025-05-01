using UnityEngine;
using Managers.Settings;
using Managers.Settings.SettingCategories;

public class GraphicsSettingsController
{
    private SettingsData settings => SettingsManager.Instance.Settings;
    private GraphicsSettings graphicsSettings => settings.graphicsSettings;

    public void ApplyAll()
    {
        SetResolution(graphicsSettings.resolutionWidth, graphicsSettings.resolutionHeight);
        SetScreenMode(graphicsSettings.screenMode);
        SetFullScreen(graphicsSettings.isFullScreen);
        SetQualityLevel(graphicsSettings.qualityLevel);
        SetTargetFrameRate(Application.targetFrameRate); // 기본값 유지
        // 밝기 등은 후처리 연동 시 추가 가능
    }

    public void SetResolution(int width, int height)
    {
        graphicsSettings.resolutionWidth = width;
        graphicsSettings.resolutionHeight = height;
        Debug.Log($"[Graphics] SetResolution: {width} x {height}, fullscreen: {graphicsSettings.isFullScreen}");
        Screen.SetResolution(width, height, graphicsSettings.isFullScreen);
        SettingsManager.Instance.SaveSettings();
    }

    public void SetFullScreen(bool isFullScreen)
    {
        graphicsSettings.isFullScreen = isFullScreen;
        Screen.fullScreen = isFullScreen;
        
        SettingsManager.Instance.SaveSettings();
    }

    public void SetScreenMode(FullScreenMode mode)
    {
        graphicsSettings.screenMode = mode;
        Screen.fullScreenMode = mode;
        graphicsSettings.isFullScreen = mode != FullScreenMode.Windowed;

        Debug.Log($"[Graphics] ScreenMode Set: {mode} | Actual: {Screen.fullScreenMode} | Fullscreen: {Screen.fullScreen}");

        SettingsManager.Instance.SaveSettings();
    }

    public void SetQualityLevel(int level)
    {
        graphicsSettings.qualityLevel = level;
        QualitySettings.SetQualityLevel(level);
        SettingsManager.Instance.SaveSettings();
    }

    // 변경부분
    public void SetTargetFrameRate(int fps)
    {
        graphicsSettings.targetFrameRate = fps;
        Application.targetFrameRate = fps;
        Debug.Log($"[Graphics] FrameRate Set: {fps}");
        SettingsManager.Instance.SaveSettings();
    }
}