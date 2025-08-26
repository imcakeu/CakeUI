using UnityEngine;

namespace CakeUI.Helpers
{
    public class ScrollerReset : MonoBehaviour
    {
        private RectTransform Target;

        private void Awake() => Target = GetComponent<RectTransform>();
        public void Reset() => Target.localPosition = new Vector3(Target.localPosition.x, 0);
    }
}