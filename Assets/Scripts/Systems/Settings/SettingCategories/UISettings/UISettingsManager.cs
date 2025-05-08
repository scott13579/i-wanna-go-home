using UnityEngine;
using UnityEngine.UI;

public class UISettingsManager : PersistentMonoSingleton<UISettingsManager>
{
    private CanvasScaler scaler;

    public void Init(UISettings settings)
    {
        scaler = FindObjectOfType<CanvasScaler>();
        if (scaler == null)
        {
            Debug.LogWarning("CanvasScaler not found in scene.");
            return;
        }

        ApplySettings(settings);
        settings.OnSettingsChanged += ApplySettings;
    }

    private void ApplySettings(UISettings settings)
    {
        if (scaler != null)
            scaler.scaleFactor = settings.UIScale;
    }
}