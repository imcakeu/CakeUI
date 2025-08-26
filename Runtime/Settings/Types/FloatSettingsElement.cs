using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CakeUI.Settings
{
    public abstract class FloatSettingsElement : SettingsElement<float>
    {
        protected Vector2 range;
        protected string stringFormatting = "0.00";
        protected string valueUnit = "";

        protected override float LoadValue()
        {
            return PlayerPrefs.GetFloat(settingKey, defaultValue);
        }

        protected override void SaveValue(float value)
        {
            PlayerPrefs.SetFloat(settingKey, value);
            PlayerPrefs.Save();
        }

        protected override void AttachListeners()
        {
            references.slider.onValueChanged.AddListener(OnSliderChanged);
        }

        protected override void DetachListeners()
        {
            references.slider.onValueChanged.RemoveListener(OnSliderChanged);
        }

        protected override void InitializeSetting()
        {
            references.slider.minValue = range.x;
            references.slider.maxValue = range.y;

            base.InitializeSetting();
        }

        protected override void UpdateUI()
        {
            references.text_value.text = currentValue.ToString(stringFormatting) + valueUnit;
            references.slider.value = currentValue;
        }

        private void OnSliderChanged(float value)
        {
            currentValue = value;
            SaveAndUpdate();
        }
    }
}