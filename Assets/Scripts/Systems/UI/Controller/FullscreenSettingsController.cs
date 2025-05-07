using UnityEngine;
using UnityEngine.UI;

public class FullscreenSettingsController : MonoBehaviour
{
    [SerializeField] private Button windowedButton;
    [SerializeField] private Button fullScreenButton;
    [SerializeField] private Button exclusiveButton;

    private void Start()
    {
        windowedButton.onClick.AddListener(() => SetFullscreenMode(FullScreenMode.Windowed));
        fullScreenButton.onClick.AddListener(() => SetFullscreenMode(FullScreenMode.FullScreenWindow));
        exclusiveButton.onClick.AddListener(() => SetFullscreenMode(FullScreenMode.ExclusiveFullScreen));
    }

    private void SetFullscreenMode(FullScreenMode mode)
    {
        var graphicsSettings = SettingsManager.Instance.Settings.graphicsSettings;

        graphicsSettings.ScreenMode = mode;
        graphicsSettings.IsFullScreen = mode != FullScreenMode.Windowed;

        Screen.fullScreenMode = mode;
        Screen.fullScreen = graphicsSettings.IsFullScreen;

        Screen.SetResolution(graphicsSettings.ResolutionWidth, graphicsSettings.ResolutionHeight, graphicsSettings.IsFullScreen);

        Debug.Log($"전체화면 모드 변경: {mode}");

        SettingsManager.Instance.SaveSettings();
    }
}