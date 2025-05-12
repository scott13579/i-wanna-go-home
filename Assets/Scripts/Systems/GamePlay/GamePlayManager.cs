using UnityEngine;

public class GameplayManager : PersistentMonoSingleton<GameplayManager>
{
    private GameplaySettings settings;

    public void Init(GameplaySettings settings)
    {
        this.settings = settings;
        ApplySettings(settings);
        settings.OnSettingsChanged += ApplySettings;
    }

    private void ApplySettings(GameplaySettings s)
    {
        Debug.Log("[GameplayManager] Applied gameplay settings");
        
        // CameraShaker.Instance?.SetEnabled(s.ScreenShake);
        // DamageTextManager.Instance?.SetEnabled(s.ShowDamageText);
        // EnemyHealthBarManager.Instance?.SetVisibleAll(s.ShowEnemyHealthBar);
    }

    public void SetScreenShake(bool enabled) => settings.ScreenShake = enabled;
    public void SetShowDamageText(bool enabled) => settings.ShowDamageText = enabled;
    public void SetShowEnemyHealthBar(bool enabled) => settings.ShowEnemyHealthBar = enabled;
    public void SetShowHints(bool enabled) => settings.ShowHints = enabled;
    public void SetInvertYAxis(bool enabled) => settings.InvertYAxis = enabled;
    public void SetAutoSave(bool enabled) => settings.IsAutoSaveEnabled = enabled;
    public void SetMouseSensitivity(float sensitivity) => settings.MouseSensitivity = sensitivity;
}