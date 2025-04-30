using UnityEngine;
using TMPro;
using Managers.Settings;
using System.Linq;

public class GraphicsSettingsUI : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private TMP_Dropdown screenModeDropdown;

    // 변경부분
    [SerializeField] private TMP_Dropdown frameRateDropdown;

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

    // 변경부분
    private readonly int[] frameRateOptions = new[] { 60, 144 };

    private void Start()
    {
        InitResolutionDropdown();
        InitScreenModeDropdown();

        // 변경부분
        InitFrameRateDropdown();

        resolutionDropdown.onValueChanged.AddListener(OnResolutionChanged);
        screenModeDropdown.onValueChanged.AddListener(OnScreenModeChanged);

        // 변경부분
        frameRateDropdown.onValueChanged.AddListener(OnFrameRateChanged);
    }

    private void InitResolutionDropdown()
    {
        resolutionDropdown.ClearOptions();
        var options = resolutionOptions.Select(r => $"{r.w} x {r.h}").ToList();
        resolutionDropdown.AddOptions(options);

        var current = SettingsManager.Instance.Settings.graphicsSettings;
        int index = System.Array.FindIndex(resolutionOptions, r => r.w == current.resolutionWidth && r.h == current.resolutionHeight);
        resolutionDropdown.value = Mathf.Max(0, index);
    }

    private void InitScreenModeDropdown()
    {
        screenModeDropdown.ClearOptions();
        screenModeDropdown.AddOptions(screenModeLabels.ToList());

        var currentMode = SettingsManager.Instance.Settings.graphicsSettings.screenMode;
        int index = System.Array.IndexOf(screenModeValues, currentMode);
        screenModeDropdown.value = Mathf.Max(0, index);
    }
    
    private void InitFrameRateDropdown()
    {
        frameRateDropdown.ClearOptions();
        var options = frameRateOptions.Select(fps => $"{fps} FPS").ToList();
        frameRateDropdown.AddOptions(options);

        var current = SettingsManager.Instance.Settings.graphicsSettings.targetFrameRate;
        int index = System.Array.IndexOf(frameRateOptions, current);
        frameRateDropdown.value = Mathf.Max(0, index);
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
    
    private void OnFrameRateChanged(int index)
    {
        int fps = frameRateOptions[index];
        SettingsManager.Instance.GraphicsController.SetTargetFrameRate(fps);
    }
}
