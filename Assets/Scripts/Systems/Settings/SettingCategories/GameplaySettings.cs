using System;

[Serializable]
public class GameplaySettings
{
    public event Action<GameplaySettings> OnSettingsChanged;

    private bool isAutoSaveEnabled = true;
    private float mouseSensitivity = 1.0f;
    private bool invertYAxis = false;
    private bool screenShake = true;
    private bool showDamageText = true;
    private bool showEnemyHealthBar = true;
    private bool showHints = true;

    public bool IsAutoSaveEnabled
    {
        get => isAutoSaveEnabled;
        set { isAutoSaveEnabled = value; OnSettingsChanged?.Invoke(this); }
    }

    public float MouseSensitivity
    {
        get => mouseSensitivity;
        set { mouseSensitivity = value; OnSettingsChanged?.Invoke(this); }
    }

    public bool InvertYAxis
    {
        get => invertYAxis;
        set { invertYAxis = value; OnSettingsChanged?.Invoke(this); }
    }

    public bool ScreenShake
    {
        get => screenShake;
        set { screenShake = value; OnSettingsChanged?.Invoke(this); }
    }

    public bool ShowDamageText
    {
        get => showDamageText;
        set { showDamageText = value; OnSettingsChanged?.Invoke(this); }
    }

    public bool ShowEnemyHealthBar
    {
        get => showEnemyHealthBar;
        set { showEnemyHealthBar = value; OnSettingsChanged?.Invoke(this); }
    }

    public bool ShowHints
    {
        get => showHints;
        set { showHints = value; OnSettingsChanged?.Invoke(this); }
    }

    public void Apply(GameplaySettings other)
    {
        IsAutoSaveEnabled = other.IsAutoSaveEnabled;
        MouseSensitivity = other.MouseSensitivity;
        InvertYAxis = other.InvertYAxis;
        ScreenShake = other.ScreenShake;
        ShowDamageText = other.ShowDamageText;
        ShowEnemyHealthBar = other.ShowEnemyHealthBar;
        ShowHints = other.ShowHints;
    }
}