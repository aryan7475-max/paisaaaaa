// ---------------------------------------------------------------------------
// HUDController.cs
// HUD: health bar, armor, ammo counter (mag/reserve), crosshair, weapon icon,
// minimap outline.
// ---------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UIElements;

namespace FPSProject.HUISystem
{
    public class HUDController : MonoBehaviour
    {
        [Header("HUD References")]
        [SerializeField] private VisualElement root;
        [SerializeField] private HealthBar healthBar;
        [SerializeField] private AmmoCounter ammoCounter;
        [SerializeField] private Crosshair crosshair;
        [SerializeField] private WeaponIcon weaponIcon;
        [SerializeField] private Minimap minimap;

        private PlayerStats playerStats;
        private StaminaSystem staminaSystem;
        private WeaponManager weaponManager;

        private void Awake()
        {
            // Find player stats and systems
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerStats = player.GetComponent<PlayerStats>();
                staminaSystem = player.GetComponent<StaminaSystem>();
                weaponManager = player.GetComponent<WeaponManager>();
            }

            // Subscribe to events
            if (playerStats != null)
            {
                playerStats.OnHealthChanged += OnHealthChanged;
                playerStats.OnDied += OnPlayerDied;
            }

            if (staminaSystem != null)
            {
                staminaSystem.OnStaminaChanged += OnStaminaChanged;
                staminaSystem.OnExhausted += OnStaminaExhausted;
                staminaSystem.OnRecovered += OnStaminaRecovered;
            }

            if (weaponManager != null)
            {
                weaponManager.OnWeaponEquipped += OnWeaponEquipped;
            }

            // Initialize UHM elements
            InitializeHUD();
        }

        private void OnDestroy()
        {
            if (playerStats != null)
            {
                playerStats.OnHealthChanged -= OnHealthChanged;
                playerStats.OnDied -= OnPlayerDied;
            }

            if (staminaSystem != null)
            {
                staminaSystem.OnStaminaChanged -= OnStaminaChanged;
                staminaSystem.OnExhausted -= OnStaminaExhausted;
                staminaSystem.OnRecovered -= OnStaminaRecovered;
            }

            if (weaponManager != null)
            {
                weaponManager.OnWeaponEquipped -= OnWeaponEquipped;
            }
        }

        private void InitializeHUD()
        {
            if (root == null) return;

            // Initialize sub-controllers
            if (healthBar != null) healthBar.Initialize(root);
            if (ammoCounter != null) ammoCounter.Initialize(root);
            if (crosshair != null) crosshair.Initialize(root);
            if (weaponIcon != null) weaponIcon.Initialize(root);
            if (minimap != null) minimap.Initialize(root);
        }

        private void OnHealthChanged(float normalizedHealth)
        {
            if (healthBar != null) healthBar.UpdateHealth(normalizedHealth);
        }

        private void OnPlayerDied()
        {
            if (healthBar != null) healthBar.ShowDeadState();
            // Hide HUD elements on death
            if (ammoCounter != null) ammoCounter.Hide();
            if (crosshair != null) crosshair.Hide();
            if (weaponIcon != null) weaponIcon.Hide();
        }

        private void OnStaminaChanged(float normalizedStamina)
        {
            // Could update stamina visual on HUD if needed
        }

        private void OnStaminaExhausted()
        {
            // Stamina exhausted visual
        }

        private void OnStaminaRecovered()
        {
            // Stamina recovered visual
        }

        private void OnWeaponEquipped(Weapon weapon)
        {
            if (weaponIcon != null && weapon != null && weapon.Data != null)
            {
                weaponIcon.UpdateWeapon(weapon.Data);
            }
        }
    }
}