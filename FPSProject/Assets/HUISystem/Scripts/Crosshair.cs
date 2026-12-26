// ---------------------------------------------------------------------------
// Crosshair.cs
// Crosshair with hover/press states and optional expansion when aiming.
// ---------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UIElements;

namespace FPSProject.HUISystem
{
    public class Crosshair : MonoBehaviour
    {
        private VisualElement root;
        private VisualElement centerDot;
        private Label distanceLabel;
        private float baseSize = 15f;

        public void Initialize(rootElement)
        {
            root = rootElement.Q<VisualElement>("crosshair");
            centerDot = root.Q<VisualElement>("center-dot");
            distanceLabel = root.Q<Label>("distance-label");

            if (root != null)
            {
                root.RemoveFromClassList("hidden");
            }

            // Set initial size
            if (centerDot != null)
            {
                centerDot.style.width = baseSize;
                centerDot.style.height = baseSize;
            }
        }

        public void Hide()
        {
            if (root != null) root.AddToClassList("hidden");
        }

        public void UpdateAimState(bool isAiming, bool isSprinting)
        {
            if (centerDot == null) return;

            // Expand crosshair when not aiming or sprinting
            float newSize;
            if (isSprinting)
            {
                newSize = baseSize * 1.5f;
            }
            else if (isAiming)
            {
                newSize = baseSize * 0.7f;
            }
            else
            {
                newSize = baseSize;
            }

            centerDot.style.width = newSize;
            centerDot.style.height = newSize;
        }
    }
}