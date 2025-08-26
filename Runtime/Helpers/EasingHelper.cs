using UnityEngine;

namespace CakeUI.Helpers
{
    public static class EasingHelper
    {
        public static float Linear(float t) => t;

        public static float EaseInQuad(float t) => t * t;

        public static float EaseOutQuad(float t) => t * (2 - t);

        public static float EaseInOutQuad(float t) => t < 0.5f ? 2 * t * t : -1 + (4 - 2 * t) * t;

        public static float EaseInCubic(float t) => t * t * t;

        public static float EaseOutCubic(float t)
        {
            t -= 1;
            return t * t * t + 1;
        }

        public static float EaseInOutCubic(float t) => t < 0.5f ? 4 * t * t * t : (t - 1) * (2 * t - 2) * (2 * t - 2) + 1;

        public static float EaseInSine(float t) => 1 - Mathf.Cos(t * Mathf.PI / 2);

        public static float EaseOutSine(float t) => Mathf.Sin(t * Mathf.PI / 2);

        public static float EaseInOutSine(float t) => -(Mathf.Cos(Mathf.PI * t) - 1) / 2;

        public static float EaseInExpo(float t) => Mathf.Pow(2, 10 * (t - 1));

        public static float EaseOutExpo(float t) => 1 - Mathf.Pow(2, -10 * t);

        public static float EaseInOutExpo(float t)
        {
            if (t < 0.5f)
                return Mathf.Pow(2, 10 * (2 * t - 1)) / 2;
            return (2 - Mathf.Pow(2, -10 * (2 * t - 1))) / 2;
        }
    }
}