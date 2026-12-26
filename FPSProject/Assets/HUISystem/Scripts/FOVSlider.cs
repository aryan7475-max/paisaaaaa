// ---------------------------------------------------------------------------
// FOVSlider.cs
// Custom slider with FOV-specific formatting.
// ---------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UIElements;

namespace FPSProject.HUISystem
{
    public class FOVSlider : Slider
    {
        protected override void Init()
        {
            base.Init();
            // Custom formatting for FOV values
            this.labelFormat = "{VALUE:F0}";
        }
    }
}