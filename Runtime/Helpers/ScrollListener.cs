using System;

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CakeUI.Helpers
{
    public class ScrollListener : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public event Action OnInteract;
    
        private bool isPointerOver = false;
        private ScrollRect scrollRect;

        void Awake() => scrollRect = GetComponent<ScrollRect>();

        public void OnPointerEnter(PointerEventData eventData) => isPointerOver = true;


        public void OnPointerExit(PointerEventData eventData) => isPointerOver = false;

        void Update()
        {
            if (isPointerOver && (Input.GetMouseButtonDown(0) || Input.mouseScrollDelta.y != 0))
                OnInteract?.Invoke();
        }
    }
}