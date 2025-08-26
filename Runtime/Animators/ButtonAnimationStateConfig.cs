using System;

using UnityEngine;

namespace CakeUI.Animators
{
    // This scriptableObject stores data for different Animation States that a Button can be in
    // depending on how the user acts with it; hovering (Highlighted), clicking (Pressed) etc

    // Because it's a scriptableObject it's a simple drag and drop into any AnimatorButton (or derivates),
    // can be swapped at runtime etc.

    [CreateAssetMenu(fileName = "ButtonAnimStateConfig", menuName = "CakeUI/UserInterface/Button AnimState Config")]
    public class ButtonAnimationStateConfig : ScriptableObject
    {
        public ButtonStateAnimation normal;
        public ButtonStateAnimation highlighted;
        public ButtonStateAnimation pressed;
        public ButtonStateAnimation disabled;
        public ButtonStateAnimation selected;
    }

    public enum ButtonState
    {
        Normal,
        Highlighted,
        Pressed,
        Disabled,
        Selected,
        Deselected
    }

    [Serializable]
    public class ButtonStateAnimation
    {
        public float scale = 1;
        public Color color = Color.black;
        public Color colorBackground = Color.white;
        public float duration;
    }
}