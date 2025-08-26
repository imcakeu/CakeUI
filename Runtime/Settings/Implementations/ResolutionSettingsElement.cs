using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using UnityEngine;

namespace CakeUI.Settings
{
    public class ResolutionSettingsElement : IntSettingsElement
    {
        private List<Resolution> availableResolutions = new List<Resolution>();

        protected override void InitializeSetting()
        {
            settingKey = "resolution";

            double maxRefreshRate = Screen.resolutions.Last().refreshRateRatio.value;

            List<string> filteredOptions = new List<string>();
            foreach (Resolution resolution in Screen.resolutions)
            {
                float aspectRatio = (float)resolution.width / (float)resolution.height;
                double refreshRate = resolution.refreshRateRatio.value;

                if (IsModernAspectRatio(aspectRatio) && IsAppropriateResolution(resolution.width) && (maxRefreshRate == refreshRate))
                {
                    availableResolutions.Add(resolution);
                    filteredOptions.Add($"{resolution.width}x{resolution.height} ({Mathf.RoundToInt((float)refreshRate)}hz)");
                }
            }

            options = filteredOptions.ToArray();

            defaultValue = options.Length - 1;

            base.InitializeSetting();
        }

        protected override void SaveAndUpdate()
        {
            base.SaveAndUpdate();

            Resolution resolution = availableResolutions[currentValue];
            Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreenMode, resolution.refreshRateRatio);
        }

        private bool IsAppropriateResolution(float x) => (x >= 1280);

        private bool IsModernAspectRatio(float aspectRatio)
        {
            return Mathf.Approximately(aspectRatio, 1f / 1f) ||
                   Mathf.Approximately(aspectRatio, 4f / 3f) ||
                   Mathf.Approximately(aspectRatio, 5f / 4f) ||
                   Mathf.Approximately(aspectRatio, 16f / 9f) ||
                   Mathf.Approximately(aspectRatio, 16f / 10f) ||
                   Mathf.Approximately(aspectRatio, 21f / 9f) ||
                   Mathf.Approximately(aspectRatio, 32f / 9f);
        }
    }
}