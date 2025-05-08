using UnityEngine;
using UnityEngine.UI;

public class GraphicsSettingsUIController : MonoBehaviour
{
    [Header("해상도 버튼")]
    [SerializeField] private Button resolution720pButton;
    [SerializeField] private Button resolution900pButton;
    [SerializeField] private Button resolution1080pButton;

    [Header("전체화면 모드 버튼")]
    [SerializeField] private Button windowedButton;
    [SerializeField] private Button borderlessButton;
    [SerializeField] private Button exclusiveFullscreenButton;

    [Header("그래픽 품질 버튼")]
    [SerializeField] private Button qualityLowButton;
    [SerializeField] private Button qualityMediumButton;
    [SerializeField] private Button qualityHighButton;

    [Header("프레임레이트 버튼")]
    [SerializeField] private Button fps30Button;
    [SerializeField] private Button fps60Button;
    [SerializeField] private Button fps144Button;

    private void Start()
    {
        // 해상도
        resolution720pButton.onClick.AddListener(() => SetResolution(1280, 720));
        resolution900pButton.onClick.AddListener(() => SetResolution(1600, 900));
        resolution1080pButton.onClick.AddListener(() => SetResolution(1920, 1080));

        // 전체화면 모드
        windowedButton.onClick.AddListener(() => SetFullscreenMode(FullScreenMode.Windowed));
        borderlessButton.onClick.AddListener(() => SetFullscreenMode(FullScreenMode.FullScreenWindow));
        exclusiveFullscreenButton.onClick.AddListener(() => SetFullscreenMode(FullScreenMode.ExclusiveFullScreen));

        // 품질
        qualityLowButton.onClick.AddListener(() => SetQuality(0));
        qualityMediumButton.onClick.AddListener(() => SetQuality(2));
        qualityHighButton.onClick.AddListener(() => SetQuality(5));

        // 프레임레이트
        fps30Button.onClick.AddListener(() => SetFramerate(30));
        fps60Button.onClick.AddListener(() => SetFramerate(60));
        fps144Button.onClick.AddListener(() => SetFramerate(144));
    }

    private void SetResolution(int width, int height)
    {
        GraphicsManager.Instance.SetResolution(width, height);
        SettingsManager.Instance.SaveSettings();
    }

    private void SetFullscreenMode(FullScreenMode mode)
    {
        GraphicsManager.Instance.SetScreenMode(mode);
        GraphicsManager.Instance.SetFullScreen(mode != FullScreenMode.Windowed); // 필요 시 동기화
        SettingsManager.Instance.SaveSettings();
    }

    private void SetQuality(int level)
    {
        GraphicsManager.Instance.SetQualityLevel(level);
        SettingsManager.Instance.SaveSettings();
    }

    private void SetFramerate(int fps)
    {
        GraphicsManager.Instance.SetTargetFrameRate(fps);
        SettingsManager.Instance.SaveSettings();
    }
}
