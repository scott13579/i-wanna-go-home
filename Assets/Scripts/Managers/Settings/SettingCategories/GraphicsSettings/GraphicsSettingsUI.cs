using UnityEngine;
using TMPro;
using Managers.Settings;

public class GraphicsSettingsUI : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private TMP_Dropdown screenModeDropdown;

    private readonly (int w, int h)[] resolutionOptions = new (int, int)[]
    {
        (1920, 1080),
        (1600, 900),
        (1280, 720)
    };

    private readonly string[] screenModeLabels = new[]
    {
        "Fullscreen",
        "Fullscreen Window",
        "Windowed"
    };

    private readonly FullScreenMode[] screenModeValues = new[]
    {
        FullScreenMode.ExclusiveFullScreen,
        FullScreenMode.FullScreenWindow,
        FullScreenMode.Windowed
    };

    private void Start()
    {
        InitResolutionDropdown();
        InitScreenModeDropdown();

        resolutionDropdown.onValueChanged.AddListener(OnResolutionChanged);
        screenModeDropdown.onValueChanged.AddListener(OnScreenModeChanged);
    }

    private void InitResolutionDropdown()
    {
        resolutionDropdown.ClearOptions();
        var options = new System.Collections.Generic.List<string>();
        foreach (var (w, h) in resolutionOptions)
        {
            options.Add($"{w} x {h}");
        }
        resolutionDropdown.AddOptions(options);

        var current = SettingsManager.Instance.Settings.graphicsSettings;
        int index = System.Array.FindIndex(resolutionOptions, r => r.w == current.resolutionWidth && r.h == current.resolutionHeight);
        resolutionDropdown.value = Mathf.Max(0, index);
    }

    private void InitScreenModeDropdown()
    {
        screenModeDropdown.ClearOptions();
        screenModeDropdown.AddOptions(new System.Collections.Generic.List<string>(screenModeLabels));

        var currentMode = SettingsManager.Instance.Settings.graphicsSettings.screenMode;
        int index = System.Array.IndexOf(screenModeValues, currentMode);
        screenModeDropdown.value = Mathf.Max(0, index);
    }

    private void OnResolutionChanged(int index)
    {
        var (w, h) = resolutionOptions[index];
        SettingsManager.Instance.GraphicsController.SetResolution(w, h);
    }

    private void OnScreenModeChanged(int index)
    {
        var mode = screenModeValues[index];
        SettingsManager.Instance.GraphicsController.SetScreenMode(mode);
    }
}
