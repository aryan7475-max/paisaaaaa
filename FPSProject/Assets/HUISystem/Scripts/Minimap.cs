// ---------------------------------------------------------------------------
// Minimap.cs
// Minimap outline showing player position and objective markers.
// ---------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UIElements;

namespace FPSProject.HUISystem
{
    public class Minimap : MonoBehaviour
    {
        private VisualElement root;
        private Transform playerTransform;
        private Image playerIcon;
        private float updateTimer;

        public void Initialize(rootElement)
        {
            root = rootElement.Q<VisualElement>("minimap");
            playerIcon = root.Q<Image>("player-icon");

            if (root != null) root.RemoveFromClassList("hidden");
        }

        private void Update()
        {
            if (playerTransform == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    playerTransform = player.transform;
                }
            }

            if (playerTransform != null && playerIcon != null)
            {
                // Position player icon based on player position
                // Simple implementation - in a full game this would project world pos to minimap
                updateTimer += Time.deltaTime;
                if (updateTimer > 0.1f)
                {
                    // For now, just pulse the player icon
                    playerIcon.transform.position = new Vector2(
                        Mathf.PingPong(Time.time, 100f),
                        Mathf.PingPong(Time.time, 100f)
                    );
                    updateTimer = 0f;
                }
            }
        }

        public void Hide()
        {
            if (root != null) root.AddToClassList("hidden");
        }
    }
}