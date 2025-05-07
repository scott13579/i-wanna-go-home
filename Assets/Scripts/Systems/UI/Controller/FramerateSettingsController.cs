using UnityEngine;
using UnityEngine.UI;

public class FramerateSettingsController : MonoBehaviour
{
    [SerializeField] private Button fps30Button;
    [SerializeField] private Button fps60Button;
    [SerializeField] private Button fps144Button;

    private void Start()
    {
        fps30Button.onClick.AddListener(() => SetFramerate(30));
        fps60Button.onClick.AddListener(() => SetFramerate(60));
        fps144Button.onClick.AddListener(() => SetFramerate(144));
    }

    private void SetFramerate(int targetFps)
    {
        var graphicsSettings = SettingsManager.Instance.Settings.graphicsSettings;

        graphicsSettings.TargetFrameRate = targetFps;
        Application.targetFrameRate = targetFps;

        Debug.Log($"프레임 제한 설정: {targetFps}fps");

        SettingsManager.Instance.SaveSettings();
    }
}