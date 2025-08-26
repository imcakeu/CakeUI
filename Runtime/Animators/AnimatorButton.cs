using System.Collections;

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

namespace CakeUI.Animators
{
    public class AnimatorButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] protected ButtonState state;
        [SerializeField] protected ButtonAnimationStateConfig stateConfig;

        [Header("References")]
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text text, subtext;
        [SerializeField] protected Image[] background;

        private RectTransform rectTransform;
        private Button button;
        private bool selectLock;

        protected virtual void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            button = GetComponent<Button>();

            // Set the default state to Normal
            SetState(ButtonState.Normal);
        }

        protected virtual void Update()
        {
            if (button == null)
                return;

            // Update to Disabled state if button is no longer interactable
            if (!button.interactable && state != ButtonState.Disabled)
                SetState(ButtonState.Disabled);
            else if (button.interactable && state == ButtonState.Disabled)
                SetState(ButtonState.Normal);
        }

        // Called by pointer state to play the according animation
        protected virtual void SetState(ButtonState newState)
        {
            // Being in the "Selected" state makes it so that the button is stuck in it.
            // To get it out of that state, it must first go through "Deselected", which will automatically
            // revert it to the "Normal" state (GetStateAnimation switch-case default value)
            if (state == ButtonState.Selected && newState != ButtonState.Deselected)
                return;

            // Try get the new state
            state = newState;
            ButtonStateAnimation currentState = GetStateAnimation(newState);
            if (currentState == null) return;

            // Stop any current animation so we can start going towards new animState
            StopAllCoroutines();

            // Start animating Scale, BackgroundColor, TextColor and ImageColor
            StartCoroutine(AnimateScale(currentState));
            if (background != null) StartCoroutine(AnimateBackgroundColor(currentState));
            if (text != null) StartCoroutine(AnimateTextColor(currentState, text));
            if (subtext != null) StartCoroutine(AnimateTextColor(currentState, subtext));
            if (icon != null) StartCoroutine(AnimateImageColor(icon, currentState.color, currentState.duration));
            // if (state == ButtonState.Selected) StartCoroutine(AnimateImageColor())

            // Play corresponding SFX if highlighted or pressed
            //if (audio != null)
            //{
            //    string soundName = (newState == ButtonState.Highlighted) ? "Highlighted" :
            //                       (newState == ButtonState.Pressed) ? "Pressed" : "";
            //    if (soundName != "")
            //        audio.PlaySound(soundName);
            //}
        }

        // Gets stateConfig (from the ScriptableObject) depnding on the ButtonState enum.
        protected virtual ButtonStateAnimation GetStateAnimation(ButtonState state)
        {
            return state switch
            {
                ButtonState.Highlighted => stateConfig.highlighted,
                ButtonState.Pressed => stateConfig.pressed,
                ButtonState.Disabled => stateConfig.disabled,
                ButtonState.Selected => stateConfig.selected,
                _ => stateConfig.normal
            };
        }

        // Lerps towards desired Scale
        private IEnumerator AnimateScale(ButtonStateAnimation state)
        {
            Vector3 initialScale = rectTransform.localScale;
            float elapsedTime = 0f;

            while (elapsedTime < state.duration)
            {
                rectTransform.localScale = Vector3.Lerp(initialScale, Vector3.one * state.scale, elapsedTime / state.duration);
                elapsedTime += Time.unscaledDeltaTime;
                yield return null;
            }

            rectTransform.localScale = Vector3.one * state.scale;
        }

        // Lerps towards desired BackgroundColor for all segments
        private IEnumerator AnimateBackgroundColor(ButtonStateAnimation state)
        {
            float duration = state.duration;

            foreach (Image image in background)
                StartCoroutine(AnimateImageColor(image, state.colorBackground, duration));

            yield return null;
        }

        // Lerps towards desired Color for any given Image component
        // Used by both BackgroundColor for each segment, and the Image Icon.
        private IEnumerator AnimateImageColor(Image image, Color targetColor, float duration)
        {
            Color startColor = image.color;
            float timer = 0f;

            while (timer < duration)
            {
                float t = timer / duration;
                image.color = Color.Lerp(startColor, targetColor, t);
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            image.color = targetColor;
        }

        // Lerps towards desired TextColor
        private IEnumerator AnimateTextColor(ButtonStateAnimation state, TMP_Text text)
        {
            float timer = 0f;
            Color startColor = text.color;
            Color endColor = state.color;

            while (timer < state.duration)
            {
                float t = timer / state.duration;
                text.color = Color.Lerp(startColor, endColor, t);
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            text.color = endColor;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (button.interactable)
                SetState(ButtonState.Highlighted);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (button.interactable || state != ButtonState.Disabled)
                SetState(ButtonState.Normal);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (button.interactable)
                SetState(ButtonState.Pressed);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (button.interactable)
                SetState(ButtonState.Highlighted);
        }

        public void OnSelect()
        {
            if (button.interactable)
                SetState(ButtonState.Selected);
        }

        public void OnDeselect()
        {
            if (button.interactable)
                SetState(ButtonState.Deselected);
        }
    }
}