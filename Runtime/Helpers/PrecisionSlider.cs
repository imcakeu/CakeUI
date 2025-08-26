using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace CakeUI.Helpers
{
    public class PrecisionSlider : Slider
    {
        [SerializeField]
        private float keyboardStep = 0.01f;

        public override void OnMove(AxisEventData eventData)
        {
            if (!IsActive() || !IsInteractable())
                return;

            switch (eventData.moveDir)
            {
                case MoveDirection.Left:
                    value -= keyboardStep;
                    break;
                case MoveDirection.Right:
                    value += keyboardStep;
                    break;
                default:
                    base.OnMove(eventData);
                    break;
            }
        }
    }
}