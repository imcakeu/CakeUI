using UnityEngine;
using UnityEngine.Audio;

namespace CakeUI.Settings
{
    public class AudioSettingsElement : FloatSettingsElement
    {
        [SerializeField] private AudioType type;
        [SerializeField] private AudioMixer audioMixer;
        [SerializeField] private string audioMixerParameter;

        enum AudioType
        {
            master,
            soundEffects,
            music
        }

        protected override void InitializeSetting()
        {
            settingKey = type.ToString() + "Volume";
            stringFormatting = "0";
            valueUnit = "%";

            range.x = 0;
            range.y = 100;

            defaultValue = 50;

            references.slider.wholeNumbers = true;

            base.InitializeSetting();
        }

        protected override void SaveAndUpdate()
        {
            base.SaveAndUpdate();

            float normalizedValue = currentValue / 100f;
            float mixerValue = Mathf.Log10(Mathf.Max(normalizedValue, 0.0001f)) * 20f;

            // No parameter set; just set global vol.
            if (audioMixerParameter == "")
                audioMixer.SetFloat("Volume", mixerValue);
            else
                audioMixer.SetFloat(audioMixerParameter, mixerValue);
        }
    }
}