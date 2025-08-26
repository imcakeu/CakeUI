using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace CakeUI.Components
{
    /// <summary>
    /// A generic status bar for displaying a value and its maximum in both text and bar form.
    /// </summary>
    public class StatusBar : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Image image_fill;
        [SerializeField] private Image image_fill_delayed;
        [SerializeField] private TMP_Text text_value, text_max;

        [Header("Settings")]
        [SerializeField] private bool useDelayedFill = true;
        [SerializeField] private float fillSpeed = 5f;
        [Space, SerializeField] private string flavorText = "";
        [SerializeField] private string stringFormat = "0";
        private float valueCurrent, valueMax;
        private bool isInitialized = false;

        public float ValueCurrent
        {
            get => valueCurrent;
            set
            {
                valueCurrent = value;
                UpdateValues();
            }
        }

        public float ValueMax
        {
            get => valueMax;
            set
            {
                valueMax = value;
                UpdateValues();
            }
        }

        public void Initialize(float initialValue, float maxValue)
        {
            valueCurrent = initialValue;
            valueMax = maxValue;
            UpdateValues();
            isInitialized = true;

            if (useDelayedFill)
                image_fill_delayed.fillAmount = GetFillValue();
        }

        private void Update()
        {
            if (!isInitialized)
                return;

            image_fill_delayed.fillAmount = Mathf.Lerp(a: image_fill_delayed.fillAmount, 
                b: GetFillValue(), 
                t: Time.deltaTime * fillSpeed);
        }

        public void UpdateDelayedValue() => image_fill_delayed.fillAmount = GetFillValue();

        private void UpdateValues()
        {
            image_fill.fillAmount = GetFillValue();

            text_value.text = valueCurrent.ToString(stringFormat);
            text_max.text = flavorText + valueMax.ToString(stringFormat);
        }

        private float GetFillValue()
        {
            float valueNormalized = valueCurrent / valueMax;
            return Mathf.Clamp01(valueNormalized);
        }
    }
}