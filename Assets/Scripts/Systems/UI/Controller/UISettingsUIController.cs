using UnityEngine;
using UnityEngine.UI;

public class UISettingsUIController : MonoBehaviour
{
    [SerializeField] private Button smallButton;
    [SerializeField] private Button mediumButton;
    [SerializeField] private Button largeButton;

    private void Start()
    {
        var settings = SettingsManager.Instance.Settings.uiSettings;

        smallButton.onClick.AddListener(() =>
        {
            settings.SetScale(UIScaleOption.Small);
            SettingsManager.Instance.SaveSettings();
        });

        mediumButton.onClick.AddListener(() =>
        {
            settings.SetScale(UIScaleOption.Medium);
            SettingsManager.Instance.SaveSettings();
        });

        largeButton.onClick.AddListener(() =>
        {
            settings.SetScale(UIScaleOption.Large);
            SettingsManager.Instance.SaveSettings();
        });
    }
}