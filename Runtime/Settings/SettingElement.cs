using UnityEngine;

namespace CakeUI.Settings
{
    public abstract class SettingsElement<T> : MonoBehaviour
    {
        [Header("Settings")]
        protected T currentValue;
        protected T defaultValue;
        protected string settingKey;
        private protected string nameOverride = "";

        [Header("References")]
        protected SettingsElementReferenceHub references;

        private void Start()
        {
            references = GetComponent<SettingsElementReferenceHub>();
            InitializeSetting();
        }

        private void OnDestroy()
        {
            DetachListeners();
        }

        protected virtual void InitializeSetting()
        {
            currentValue = LoadValue();

            AttachListeners();

            SaveAndUpdate();

            Invoke("UpdateUI", 0.1f);
        }

        public T Value => currentValue;
        protected abstract T LoadValue();
        protected abstract void SaveValue(T value);
        protected abstract void AttachListeners();
        protected abstract void DetachListeners();
        protected abstract void UpdateUI();

        protected virtual void SaveAndUpdate()
        {
            SaveValue(currentValue);
            UpdateUI();
        }

        private string GetTitleFormatted()
        {
            // Add spaces to camelCase and capitalize each word
            if (nameOverride == "")
            {
                var formatted = System.Text.RegularExpressions.Regex.Replace(settingKey, @"([a-z])([A-Z])", "$1 $2");
                return System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(formatted.ToLower());
            }
            // Return the existing NameOverride if there is one
            else
                return nameOverride;
        }
    }
}