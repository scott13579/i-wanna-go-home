using UnityEngine;
using UnityEngine.UI;

public class QualitySettingsController : MonoBehaviour
{
    [SerializeField] private Button lowButton;
    [SerializeField] private Button mediumButton;
    [SerializeField] private Button highButton;

    private void Start()
    {
        lowButton.onClick.AddListener(() => SetQuality(0));    // Low
        mediumButton.onClick.AddListener(() => SetQuality(2)); // Medium
        highButton.onClick.AddListener(() => SetQuality(5));   // High
    }

    private void SetQuality(int level)
    {
        var graphicsSettings = SettingsManager.Instance.Settings.graphicsSettings;

        graphicsSettings.QualityLevel = level;
        QualitySettings.SetQualityLevel(level, true);

        Debug.Log($"그래픽 품질 변경: {level} ({QualitySettings.names[level]})");

        SettingsManager.Instance.SaveSettings();
    }
}