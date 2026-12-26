// ---------------------------------------------------------------------------
// HealthBar.cs
// Health bar UXML element with USS styling.
// ---------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UIElements;

namespace FPSProject.HUISystem
{
    public class HealthBar : MonoBehaviour
    {
        private ProgressBar progressBar;
        private Label healthLabel;
        private Image damageOverlay;
        private float lastNormalized = 1f;
        private float flashTimer;
        private bool isFlashing;

        public void Initialize(rootElement)
        {
            // Find UI elements within the hierarchy
            progressBar = rootElement.Q<ProgressBar>("health-progress");
            healthLabel = rootElement.Q<Label>("health-label");
            damageOverlay = rootElement.Q<Image>("damage-overlay");

            if (progressBar != null)
            {
                progressBar.lowValue = 0f;
                progressBar.highValue = 1f;
            }

            if (healthLabel != null)
            {
                healthLabel.text = "100%";
            }
        }

        public void UpdateHealth(float normalizedHealth)
        {
            if (progressBar != null)
            {
                progressBar.value = normalizedHealth;
                lastNormalized = normalizedHealth;
            }

            if (healthLabel != null)
            {
                int percent = Mathf.RoundToInt(normalizedHealth * 100f);
                healthLabel.text = $"{percent}%";
            }

            // Trigger flash when health drops
            if (normalizedHealth < lastNormalized && normalizedHealth < 0.3f)
            {
                FlashStart();
            }
        }

        public void ShowDeadState()
        {
            if (progressBar != null) progressBar.value = 0f;
            if (healthLabel != null) healthLabel.text = "0%";
            if (damageOverlay != null) damageOverlay.style.display = Display.None;
        }

        private void FlashStart()
        {
            isFlashing = true;
            flashTimer = 0.5f;
        }

        private void UpdateFlash()
        {
            if (!isFlashing) return;
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0f)
            {
                isFlashing = false;
                if (progressBar != null) progressBar.removeFromClassList("flashing");
                if (healthLabel != null) healthLabel.removeFromClassList("flashing");
            }
            else
            {
                if (progressBar != null) progressBar.AddToClassList("flashing");
                if (healthLabel != null) healthLabel.AddToClassList("flashing");
            }
        }

        private void LateUpdate()
        {
            UpdateFlash();
        }
    }
}