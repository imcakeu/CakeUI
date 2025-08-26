using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CakeUI.Helpers
{
    public class ScrollForwarder : MonoBehaviour, IScrollHandler
    {
        private ScrollRect parentScrollRect;

        private void Awake()
        {
            parentScrollRect = transform.parent.parent.GetComponent<ScrollRect>();
        }

        public void OnScroll(PointerEventData eventData)
        {
            if (parentScrollRect != null)
                parentScrollRect.OnScroll(eventData);
        }
    }
}