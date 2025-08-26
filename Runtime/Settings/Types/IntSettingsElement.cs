using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CakeUI.Settings
{
    public abstract class IntSettingsElement : SettingsElement<int>
    {
        protected string[] options;
    
        protected override int LoadValue()
        {
            return PlayerPrefs.GetInt(settingKey, defaultValue);
        }

        protected override void SaveValue(int value)
        {
            PlayerPrefs.SetInt(settingKey, value);
            PlayerPrefs.Save();
        }

        protected override void AttachListeners()
        {
            references.button_increase.onClick.AddListener(OnIncrease);
            references.button_decrease.onClick.AddListener(OnDecrease);
        }

        protected override void DetachListeners()
        {
            references.button_increase.onClick.RemoveListener(OnIncrease);
            references.button_decrease.onClick.RemoveListener(OnDecrease);
        }

        protected override void InitializeSetting()
        {
            for (int i = 0; i < references.container_lines.childCount; i++)
                Destroy(references.container_lines.GetChild(i).gameObject);

            for (int i = 0; i < options.Length; i++)
            {
                GameObject obj = Instantiate(references.prefab_line, references.container_lines);
                obj.GetComponent<SettingsElementOptionLine>().Setup(this, i);
            }
            
            base.InitializeSetting();
        }

        protected override void UpdateUI()
        {
            if (currentValue > options.Length - 1)
                currentValue = options.Length - 1;

            references.text_option.text = options[currentValue];

            references.button_increase.interactable = currentValue < options.Length - 1;
            references.button_decrease.interactable = currentValue > 0;

            for (int i = 0; i < references.container_lines.childCount; i++)
                references.container_lines.GetChild(i).GetComponent<SettingsElementOptionLine>().Deselect();

            references.container_lines.GetChild(currentValue).GetComponent<SettingsElementOptionLine>().Select();
        }

        private void OnIncrease()
        {
            if (currentValue >= options.Length - 1)
                return;

            currentValue++;
            SaveAndUpdate();
        }

        private void OnDecrease()
        {
            if (currentValue <= 0)
                return;

            currentValue--;
            SaveAndUpdate();
        }

        public void OnSetValue(int value)
        {
            currentValue = value;
            SaveAndUpdate();
        }
    }
}