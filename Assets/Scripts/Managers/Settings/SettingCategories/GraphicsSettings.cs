 using System;
 using UnityEngine;

 [Serializable]
    public class GraphicsSettings
    {
        public int resolutionWidth = 1920;
        public int resolutionHeight = 1080;
        public bool isFullScreen = true;
        public FullScreenMode screenMode = FullScreenMode.FullScreenWindow;
        public int qualityLevel = 2;
        public int targetFrameRate = 60;

        public event Action<GraphicsSettings> OnSettingsChanged;

        public int ResolutionWidth
        {
            get => resolutionWidth;
            set
            {
                resolutionWidth = value;
                OnSettingsChanged?.Invoke(this);
            }
        }

        public int ResolutionHeight
        {
            get => resolutionHeight;
            set
            {
                resolutionHeight = value;
                OnSettingsChanged?.Invoke(this);
            }
        }

        public bool IsFullScreen
        {
            get => isFullScreen;
            set
            {
                isFullScreen = value;
                OnSettingsChanged?.Invoke(this);
            }
        }

        public FullScreenMode ScreenMode
        {
            get => screenMode;
            set
            {
                screenMode = value;
                OnSettingsChanged?.Invoke(this);
            }
        }

        public int QualityLevel
        {
            get => qualityLevel;
            set
            {
                qualityLevel = value;
                OnSettingsChanged?.Invoke(this);
            }
        }

        public int TargetFrameRate
        {
            get => targetFrameRate;
            set
            {
                targetFrameRate = value;
                OnSettingsChanged?.Invoke(this);
            }
        }

        public void Apply(GraphicsSettings other)
        {
            resolutionWidth = other.resolutionWidth;
            resolutionHeight = other.resolutionHeight;
            isFullScreen = other.isFullScreen;
            screenMode = other.screenMode;
            qualityLevel = other.qualityLevel;
            targetFrameRate = other.targetFrameRate;
            OnSettingsChanged?.Invoke(this);
        }
    }