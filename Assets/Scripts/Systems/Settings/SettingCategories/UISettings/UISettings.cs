using System;

namespace Managers.Settings.SettingCategories
{
    [Serializable]
    public class UISettings
    {
        public float uiScale = 1.0f;

        public enum ScaleOption { Small, Medium, Large }

        public void SetScale(ScaleOption option)
        {
            switch (option)
            {
                case ScaleOption.Small:
                    uiScale = 0.75f;
                    break;
                case ScaleOption.Medium:
                    uiScale = 1.0f;
                    break;
                case ScaleOption.Large:
                    uiScale = 1.25f;
                    break;
            }
        }
    }
}