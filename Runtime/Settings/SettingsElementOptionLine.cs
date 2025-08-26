using UnityEngine;
using UnityEngine.UI;

namespace CakeUI.Settings
{
    public class SettingsElementOptionLine : MonoBehaviour
    {
        private int value = -1;
        private Button button;
        private RectTransform rect;
        private IntSettingsElement parent;

        private void Awake()
        {
            button = GetComponent<Button>();
            rect = transform.GetChild(0).GetComponent<RectTransform>();
        }

        public void Setup(IntSettingsElement parent, int value)
        {
            this.parent = parent;
            this.value = value;
        }

        public void OnButtonPress()
        {
            parent.OnSetValue(value);
        }

        public void Select() => SetState(true);

        public void Deselect() => SetState(false);

        private void SetState(bool selected)
        {
            button.interactable = !selected;
            rect.sizeDelta = selected ? new Vector3(rect.sizeDelta.x, 16) : new Vector3(rect.sizeDelta.x, 8);
        }
    }
}