using UnityEngine;

namespace CakeUI.Helpers
{
    public static class HueColorHelper
    {
        /// <summary>
        /// Converts a single hue value (0-1) to a Color with white/color/black mapping
        /// </summary>
        /// <param name="hue">Hue value from 0-1 (0=white, 0.1-0.9=colors, 1=black)</param>
        /// <param name="saturation">Saturation for colored portion (0-1), defaults to 0.75</param>
        /// <param name="value">Value/brightness for colored portion (0-1), defaults to 1.0</param>
        /// <param name="alpha">Alpha transparency (0-1), defaults to 1.0</param>
        /// <returns>Color based on hue mapping</returns>
        /// /// <remarks>
        /// Hue values are expected in the range 0-1:
        /// - 0.0 to 0.1: White to Red transition
        /// - 0.1 to 0.9: Full HSV color spectrum
        /// - 0.9 to 1.0: Red to Black transition
        /// </remarks>
        public static Color HueToColor(float hue, float saturation = 0.75f, float value = 1f, float alpha = 1f)
        {
            hue = Mathf.Clamp01(hue);
            saturation = Mathf.Clamp01(saturation);
            value = Mathf.Clamp01(value);
            alpha = Mathf.Clamp01(alpha);

            Color resultColor;

            if (hue <= 0.1f)
            {
                // White range (0-0.1)
                float whiteIntensity = (0.1f - hue) / 0.1f; // 1 at hue=0, 0 at hue=0.1
                resultColor = Color.Lerp(Color.HSVToRGB(0f, saturation, value), Color.white, whiteIntensity);
            }
            else if (hue <= 0.9f)
            {
                // Normal hue range (0.1-0.9 maps to full HSV hue cycle 0-1)
                float normalizedHue = (hue - 0.1f) / 0.8f; // Maps 0.1-0.9 to 0-1
                resultColor = Color.HSVToRGB(normalizedHue, saturation, value);
            }
            else
            {
                // Black range (0.9-1.0)
                float blackIntensity = (hue - 0.9f) / 0.1f; // 0-1
                resultColor = Color.Lerp(Color.HSVToRGB(1f, saturation, value), Color.black, blackIntensity);
            }

            resultColor.a = alpha;
            return resultColor;
        }

        /// <summary>
        /// Simplified version using default saturation and value
        /// </summary>
        /// <param name="hue">Hue value from 0-1</param>
        /// <param name="alpha">Alpha transparency (0-1)</param>
        /// <returns>Color with default saturation (0.75) and value (1.0)</returns>
        public static Color HueToColor(float hue, float alpha)
        {
            return HueToColor(hue, 0.75f, 1f, alpha);
        }

        /// <summary>
        /// Gets a preview of the hue color without alpha
        /// </summary>
        /// <param name="hue">Hue value from 0-1</param>
        /// <returns>Opaque color based on hue</returns>
        public static Color GetHuePreview(float hue)
        {
            return HueToColor(hue, 0.75f, 1f, 1f);
        }

        /// <summary>
        /// Gets the hue range breakdown for reference
        /// </summary>
        /// <returns>String describing the hue ranges</returns>
        public static string GetHueRangeInfo()
        {
            return "Hue Ranges:\n" +
                   "0.0 - 0.1: White to Red transition\n" +
                   "0.1 - 0.9: Full HSV color spectrum\n" +
                   "0.9 - 1.0: Red to Black transition";
        }
    }
}