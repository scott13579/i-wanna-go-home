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
        // TODO: 그래픽 품질 조절
        graphicsSettings.qualityLevel = level;
        QualitySettings.SetQualityLevel(level);
        SettingsManager.Instance.SaveSettings();
    }

    public void SetTargetFrameRate(int fps)
    {
        // TODO: 프레임 조절
        Application.targetFrameRate = fps;
        // TODO: settings에 frameRate 필드 추가 시 SaveSettings도 함께 처리 가능
    }
}