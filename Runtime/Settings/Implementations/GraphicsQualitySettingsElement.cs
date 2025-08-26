using UnityEngine;

namespace CakeUI.Settings
{
    public class GraphicsQualitySettingsElement : IntSettingsElement
    {
        protected override void InitializeSetting()
        {
            settingKey = "graphicsQuality";
            options = QualitySettings.names;

            defaultValue = 1;

            base.InitializeSetting();
        }

        protected override void SaveAndUpdate()
        {
            base.SaveAndUpdate();

            QualitySettings.SetQualityLevel(currentValue);
        }
    }
}