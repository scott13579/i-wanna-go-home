using UnityEngine;

public class GraphicsManager : PersistentMonoSingleton<GraphicsManager>
{
    private GraphicsSettings graphicsSettings;

    public void Init(GraphicsSettings settings)
    {
        graphicsSettings = settings;
        ApplySettings(settings);
        settings.OnSettingsChanged += ApplySettings;
    }

    private void ApplySettings(GraphicsSettings settings)
    {
        Screen.SetResolution(settings.ResolutionWidth, settings.ResolutionHeight, settings.IsFullScreen);
        Screen.fullScreenMode = settings.ScreenMode;
        QualitySettings.SetQualityLevel(settings.QualityLevel);
        Application.targetFrameRate = settings.TargetFrameRate;

        Debug.Log("[GraphicsManager] Applied all graphics settings");
    }

    public void SetResolution(int width, int height)
    {
        graphicsSettings.ResolutionWidth = width;
        graphicsSettings.ResolutionHeight = height;
    }

    public void SetFullScreen(bool isFullScreen)
    {
        graphicsSettings.IsFullScreen = isFullScreen;
    }

    public void SetScreenMode(FullScreenMode mode)
    {
        graphicsSettings.ScreenMode = mode;
    }

    public void SetQualityLevel(int level)
    {
        graphicsSettings.QualityLevel = level;
    }

    public void SetTargetFrameRate(int fps)
    {
        graphicsSettings.TargetFrameRate = fps;
    }
}