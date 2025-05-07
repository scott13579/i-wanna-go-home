using UnityEngine;
using UnityEngine.UI;

public class GameplaySettingsUIController : MonoBehaviour
{
    [Header("토글")]
    [SerializeField] private Toggle screenShakeToggle;
    [SerializeField] private Toggle damageTextToggle;
    [SerializeField] private Toggle enemyHealthBarToggle;
    [SerializeField] private Toggle hintsToggle;
    [SerializeField] private Toggle invertYAxisToggle;
    [SerializeField] private Toggle autoSaveToggle;

    [Header("마우스 감도 슬라이더")]
    [SerializeField] private Slider sensitivitySlider;

    private void Start()
    {
        var settings = SettingsManager.Instance.Settings.gameplaySettings;

        // 초기화
        screenShakeToggle.isOn = settings.ScreenShake;
        damageTextToggle.isOn = settings.ShowDamageText;
        enemyHealthBarToggle.isOn = settings.ShowEnemyHealthBar;
        hintsToggle.isOn = settings.ShowHints;
        invertYAxisToggle.isOn = settings.InvertYAxis;
        autoSaveToggle.isOn = settings.IsAutoSaveEnabled;
        sensitivitySlider.value = settings.MouseSensitivity;

        // 연결
        screenShakeToggle.onValueChanged.AddListener(GameplayManager.Instance.SetScreenShake);
        damageTextToggle.onValueChanged.AddListener(GameplayManager.Instance.SetShowDamageText);
        enemyHealthBarToggle.onValueChanged.AddListener(GameplayManager.Instance.SetShowEnemyHealthBar);
        hintsToggle.onValueChanged.AddListener(GameplayManager.Instance.SetShowHints);
        invertYAxisToggle.onValueChanged.AddListener(GameplayManager.Instance.SetInvertYAxis);
        autoSaveToggle.onValueChanged.AddListener(GameplayManager.Instance.SetAutoSave);
        sensitivitySlider.onValueChanged.AddListener(GameplayManager.Instance.SetMouseSensitivity);
    }
}