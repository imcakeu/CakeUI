using UnityEngine;

namespace CakeUI.MenuSystem
{
    public class MenuManager : MonoBehaviour
    {
        public Menu[] menus;
        public Menu openedMenu;
        private int openedMenuID;

        private void Start()
        {
            // While working on UI, we usually disable the gameObjects for menus we're not working on.
            // MenuManager automatically reenables them when in Play.
            foreach(Menu menu in menus)
            {
                menu.gameObject.SetActive(true);
                menu.Close();
                menu.Initialize();
            }

            // Opens the default openedMenu in case hasn't been done manually
            if (openedMenu && !openedMenu.open)
                openedMenu.Open();
        }

        private void Update()
        {
            if (openedMenu && !openedMenu.open)
                openedMenu = null;
        }

        public void OpenMenu(string menuName)
        {
            for (int i = 0; i < menus.Length; i++)
            {
                if (menus[i].menuName == menuName)
                {
                    if (menus[i].open == false)
                    {
                        menus[i].Open();
                        openedMenu = menus[i];
                        openedMenuID = i;
                    }
                }
                else if (menus[i].open)
                {
                    CloseMenu(menus[i]);
                }
            }
        }

        public void OpenMenu(Menu menu)
        {
            for (int i = 0; i < menus.Length; i++)
            {
                if (menus[i].open)
                    CloseMenu(menus[i]);

                if (menus[i] == menu)
                    openedMenuID = i;
            }

            menu.Open();
            openedMenu = menu;
        }

        public void ToggleThroughMenus(int removeMenusAtEndAmount = 0, bool goForward = true, bool loopAround = false)
        {
            int nextMenu;
            int nextLoopMenu;

            // Going forward means adding +1 to the ID, or looping back to 0 if at the end.
            if(goForward)
            {
                nextMenu = openedMenuID + 1;
                nextLoopMenu = 0;
            }
            // Going backward means removing -1 to the ID, or looping back to the end of the menus list.
            else
            {
                nextMenu = openedMenuID - 1;
                nextLoopMenu = menus.Length - 1 - removeMenusAtEndAmount;
            }

            // If nextMenu in this given direction falls within the range, open the menu.
            if (nextMenu >= 0 && nextMenu < menus.Length - removeMenusAtEndAmount)
                OpenMenu(menus[nextMenu]);
            // If nextMenu doesn't fall within range AND we have loopAround, then open that menu.
            else if (loopAround)
                OpenMenu(menus[nextLoopMenu]);
        }

        public void CloseMenu(Menu menu) => menu.Close();

        public void CloseCurrentMenu()
        {
            if (openedMenu)
            {
                CloseMenu(openedMenu);
                openedMenu = null;
            }
        }
    }
}