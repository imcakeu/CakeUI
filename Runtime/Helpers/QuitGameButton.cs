using UnityEngine;

namespace CakeUI.Helpers
{
    public class QuitGameButton : MonoBehaviour
    {
        public void QuitApplication()
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}