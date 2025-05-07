using UnityEngine;
using UnityEngine.UI;

public class ResolutionSettingsController : MonoBehaviour
{
    [SerializeField] private Button resolution720pButton;
    [SerializeField] private Button resolution900pButton;
    [SerializeField] private Button resolution1080pButton;

    private void Start()
    {
        resolution720pButton.onClick.AddListener(() => SetResolution(1280, 720));
        resolution900pButton.onClick.AddListener(() => SetResolution(1600, 900));
        resolution1080pButton.onClick.AddListener(() => SetResolution(1920, 1080));
    }

    private void SetResolution(int width, int height)
    {
        var graphicsSettings = SettingsManager.Instance.Settings.graphicsSettings;
        graphicsSettings.ResolutionWidth = width;
        graphicsSettings.ResolutionHeight = height;

        // 실제 적용
        Screen.SetResolution(width, height, graphicsSettings.IsFullScreen, graphicsSettings.TargetFrameRate);
        Debug.Log($"해상도 변경: {width}x{height}");

        // 저장
        SettingsManager.Instance.SaveSettings();
    }
}