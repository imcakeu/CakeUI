using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CakeUI.Settings
{
    public class SettingsElementReferenceHub : MonoBehaviour
    {
        [SerializeField] private SettingsElementInformation information;

        [Header("References")]
        public TMP_Text text_title;
        private Image background;

        [Header("References: Integer")]
        public TMP_Text text_option;
        public Button button_increase, button_decrease;
        public Transform container_lines;
        public GameObject prefab_line;

        [Header("References: Float")]
        public TMP_Text text_value;
        public Slider slider;

        [Header("References: Boolean")]
        public Toggle toggle;

        [Header("Variables")]
        private float onSelectAlpha = 0.25f;
        private float onUnselectAlpha = 0.1f;

        public void Awake()
        {
            background = GetComponent<Image>();
        }

        public void OnSelect()
        {
            // manager.UpdateInformation(this, information);

            Color newColor = background.color;
            newColor.a = onSelectAlpha;
            background.color = newColor;
        }

        public void OnUnselect()
        {
            Color newColor = background.color;
            newColor.a = onUnselectAlpha;
            background.color = newColor;
        }
    }

    [Serializable]
    public class SettingsElementInformation
    {
        public Sprite image;
        public string title;
        [TextArea(3, 10)] public string description;
    }
}