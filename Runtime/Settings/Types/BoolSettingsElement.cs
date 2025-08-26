using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CakeUI.Settings
{
    public abstract class BoolSettingsElement : SettingsElement<bool>
    {
        protected override bool LoadValue()
        {
            return PlayerPrefs.GetInt(settingKey, 0) == 1;
        }

        protected override void SaveValue(bool value)
        {
            PlayerPrefs.SetInt(settingKey, value ? 1 : 0);
            PlayerPrefs.Save();
        }

        protected override void AttachListeners()
        {
            references.toggle.onValueChanged.AddListener(OnToggleChanged);
        }

        protected override void DetachListeners()
        {
            references.toggle.onValueChanged.AddListener(OnToggleChanged);
        }

        protected override void UpdateUI()
        {
            references.toggle.isOn = currentValue;
        }

        private void OnToggleChanged(bool value)
        {
            currentValue = value;
            SaveValue(value);
        }
    }
}