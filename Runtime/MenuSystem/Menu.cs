using UnityEngine;
using UnityEngine.Events;

using CakeUI.Animators;

namespace CakeUI.MenuSystem
{
    public class Menu : MonoBehaviour
    {
        [Header("Settings")]
        public MenuType menuType;
        public string menuName;
        public AnimatorButton tabButton;
        public bool closeOnEscape = true;

        [Header("Events")]
        public UnityEvent OnOpen;
        public UnityEvent OnClose;
        [HideInInspector] public bool open;

        [Header("References")]
        [HideInInspector] public MenuManager menuManager;
        [HideInInspector] public Animator anim;
        RectTransform rect;
        AnimatorMenu customAnim;

        private void Awake()
        {
            rect = (RectTransform)transform;
            anim = GetComponent<Animator>();
            customAnim = GetComponent<AnimatorMenu>();
            menuManager = GetComponentInParent<MenuManager>();
        }

        public void Initialize()
        {
            rect.localScale = Vector3.one;

            if (menuType == MenuType.Instant && !open)
                rect.localScale = Vector3.zero;
            else if (menuType == MenuType.Animator)
                anim.enabled = true;
            else if(menuType == MenuType.CustomAnimator)
                customAnim.Animation_Close();
        }

        private void Update()
        {
            if (menuType == MenuType.Animator)
                anim.SetBool("Open", open);

            if (open && closeOnEscape && Input.GetKeyDown(KeyCode.Escape))
                menuManager.CloseMenu(this);
        }

        public void Open()
        {
            if (open == false)
            {
                open = true;
                menuManager.openedMenu = this;

                if (menuType == MenuType.Instant)
                    rect.localScale = Vector3.one;
                else if (menuType == MenuType.Animator)
                    anim.SetBool("Open", true);
                else if (menuType == MenuType.CustomAnimator)
                    customAnim.Animation_Open();

                OnOpen?.Invoke();

                if (tabButton)
                    tabButton.OnSelect();

                Canvas.ForceUpdateCanvases();
            }
        }

        public void Close()
        {
            if (open == true)
            {
                open = false;

                if (menuType == MenuType.Instant)
                {
                    Vector3 vector = Vector3.zero;
                    vector.y = 1; 

                    rect.localScale = vector;
                }
                else if (menuType == MenuType.Animator)
                    anim.SetBool("Open", false);
                else if (menuType == MenuType.CustomAnimator)
                    customAnim.Animation_Close();

                OnClose?.Invoke();

                if (tabButton)
                    tabButton.OnDeselect();

                Canvas.ForceUpdateCanvases();
            }
        }

        public enum MenuType
        {
            Instant,
            Animator,
            CustomAnimator
        }
    }
}