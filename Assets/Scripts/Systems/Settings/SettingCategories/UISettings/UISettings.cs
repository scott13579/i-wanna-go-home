using System;

public enum UIScaleOption { Small, Medium, Large }

[Serializable]
public class UISettings
{
    public event Action<UISettings> OnSettingsChanged;

    private UIScaleOption option = UIScaleOption.Medium;
    private float uiScale = 1.0f;

    public float UIScale => uiScale;
    public UIScaleOption Option => option;

    public void SetScale(UIScaleOption newOption)
    {
        option = newOption;

        uiScale = option switch
        {
            UIScaleOption.Small => 0.75f,
            UIScaleOption.Medium => 1.0f,
            UIScaleOption.Large => 1.25f,
            _ => 1.0f
        };

        OnSettingsChanged?.Invoke(this);
    }

    public void Apply(UISettings other)
    {
        SetScale(other.option); // Apply 내부에서도 이벤트 호출되도록 유지
    }
}