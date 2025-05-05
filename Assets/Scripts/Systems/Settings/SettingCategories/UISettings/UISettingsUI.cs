using UnityEngine;
using UnityEngine.UI;
using Managers.Settings;
using Managers.Settings.SettingCategories;

public class UISettingsUI : MonoBehaviour
{
    [SerializeField] private Button smallButton;
    [SerializeField] private Button mediumButton;
    [SerializeField] private Button largeButton;

    private void Start()
    {
        // 버튼 이벤트 연결
        smallButton.onClick.AddListener(() => OnScaleButtonClicked(UISettings.ScaleOption.Small));
        mediumButton.onClick.AddListener(() => OnScaleButtonClicked(UISettings.ScaleOption.Medium));
        largeButton.onClick.AddListener(() => OnScaleButtonClicked(UISettings.ScaleOption.Large));
    }

    private void OnScaleButtonClicked(UISettings.ScaleOption option)
    {
        var uiSettings = SettingsManager.Instance.Settings.uiSettings;
        uiSettings.SetScale(option); // → 내부적으로 uiScale 값 설정됨

        SettingsManager.Instance.SaveSettings();

        Debug.Log($"[UISettingsUI] UI 크기 설정됨: {option} → scale = {uiSettings.uiScale:F2}");

        // 즉시 반영하고 싶다면 기존 UI들을 다시 생성:
        // UIManager.Instance.SetContext(new GameUIContext());
    }
    
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.U))
        {
            UIManager.Instance.SetContext(new GameUIContext());
            Debug.Log("UI 재생성 완료");
        }
    }
}