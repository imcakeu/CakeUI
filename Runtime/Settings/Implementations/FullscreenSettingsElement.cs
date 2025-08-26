using UnityEngine;

namespace CakeUI.Settings
{
    public class FullscreenSettingsElement : IntSettingsElement
    {
        protected override void InitializeSetting()
        {
            settingKey = "fullscreenMode";

            options = new string[] { "Exclusive Fullscreen", "Borderless Fullscreen", "Windowed" };

            defaultValue = 1;

            base.InitializeSetting();
        }

        protected override void SaveAndUpdate()
        {
            base.SaveAndUpdate();

            switch (currentValue)
            {
                case 0:
                    Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
                    break;

                case 1:
                    Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
                    break;

                case 2:
                    Screen.fullScreenMode = FullScreenMode.Windowed;
                    break;
            }
        }
    }
}