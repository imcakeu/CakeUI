using System.Collections.Generic;
using UnityEngine;

namespace CakeUI.Settings
{
    public class VSyncSettingsElement : IntSettingsElement
    {
        protected override void InitializeSetting()
        {
            settingKey = "vsync";
            nameOverride = "VSync";

            options = new string[3] { "Off", "Full Sync", "Half Sync"};
            defaultValue = 0;

            base.InitializeSetting();
        }

        protected override void SaveAndUpdate()
        {
            base.SaveAndUpdate();

            QualitySettings.vSyncCount = currentValue;
        }
    }
}