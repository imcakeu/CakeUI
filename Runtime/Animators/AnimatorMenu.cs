using System;
using System.Collections;

using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace CakeUI.Animators
{
    public class AnimatorMenu : MonoBehaviour
    {
        [SerializeField] private float transitionDuration = 1f;
        [SerializeField] private AnimatorMenuConfig[] configs = new AnimatorMenuConfig[2];

        [Header("References")]
        [SerializeField] private Image background;
        [SerializeField] private Image gradient_v, gradient_h;
        [SerializeField] private RectTransform buttonContainer, content;
        [SerializeField] private RectMask2D rectmask;

        private Coroutine transitionCoroutine;

        public void Animation_Open()
        {
            if (transitionCoroutine != null)
                StopCoroutine(transitionCoroutine);

            transitionCoroutine = StartCoroutine(AnimateMenu(true));
        }

        public void Animation_Close()
        {
            if (transitionCoroutine != null)
                StopCoroutine(transitionCoroutine);

            transitionCoroutine = StartCoroutine(AnimateMenu(false));
        }

        private IEnumerator AnimateMenu(bool open)
        {
            // Set raycast target based on opening state
            background.raycastTarget = open;

            float elapsedTime = 0f;
            float duration = transitionDuration;

            // Cache initial values
            // float initialOffset = buttonContainer.offsetMax.x;
            float initialBackgroundAlpha = background.color.a;
            float initialGradientAlphaV = gradient_v.color.a;
            float initialGradientAlphaH = gradient_h.color.a;
            Vector2Int initialSoftness = rectmask.softness;

            // Target values
            AnimatorMenuConfig config = configs[open ? 1 : 0];
            transform.localScale = open ? Vector3.one : Vector3.zero;

            while (elapsedTime < duration)
            {
                float t = elapsedTime / duration;

                // Use curves instead of linear interpolation
                float alphaCurveValue = config.alphaCurve.Evaluate(t);

                SetAlpha(background, Mathf.Lerp(initialBackgroundAlpha, config.targetAlphaBackground, alphaCurveValue));
                SetAlpha(gradient_v, Mathf.Lerp(initialGradientAlphaV, config.targetAlphaGradient, alphaCurveValue));
                SetAlpha(gradient_h, Mathf.Lerp(initialGradientAlphaH, config.targetAlphaGradient, alphaCurveValue));

                elapsedTime += Time.unscaledDeltaTime;
                yield return null;
            }

            // Finalize to ensure exact values
            // SetRight(ref buttonContainer, config.targetOffset);
            SetAlpha(background, config.targetAlphaBackground);
            SetAlpha(gradient_v, config.targetAlphaGradient);
            SetAlpha(gradient_h, config.targetAlphaGradient);

            transitionCoroutine = null;
        }

        private void SetAlpha(Image image, float alpha)
        {
            Color color = image.color;
            color.a = Mathf.Clamp01(alpha); // Ensure alpha remains between 0 and 1
            image.color = color;
        }

        private void SetAlpha(CanvasGroup canvasGroup, float alpha) => canvasGroup.alpha = Mathf.Clamp01(alpha);

        public static void SetRight(ref RectTransform rt, float right)
        {
            rt.offsetMax = new Vector2(right, rt.offsetMax.y);
        }

        private void SetColor(Image image, Color color)
        {
            float alpha = image.color.a;
            color.a = alpha;
            image.color = color;
        }

        private void SetColor(TMP_Text text, Color color)
        {
            float alpha = text.color.a;
            color.a = alpha;
            text.color = color;
        }
    }

    [Serializable]
    public class AnimatorMenuConfig
    {
        public string name;
        public float targetAlphaBackground;
        public float targetAlphaGradient;

        [Header("Animation Curves")]
        public AnimationCurve alphaCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    }
}