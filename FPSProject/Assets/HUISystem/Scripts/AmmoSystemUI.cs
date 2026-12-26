// ---------------------------------------------------------------------------
// AmmoSystemUI.cs
// Updates the ammo counter in the HUD based on the WeaponManager's AmmoSystem.
// ---------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UIElements;

namespace FPSProject.HUISystem
{
    public class AmmoSystemUI : MonoBehaviour
    {
        private VisualElement root;
        private Label magLabel;
        private Label reserveLabel;
        private WeaponManager weaponManager;

        private void Awake()
        {
            // Find root from HUD
            var hudObject = GameObject.Find("HUD");
            if (hudObject != null)
            {
                var hudController = hudObject.GetComponent<HUDController>();
                if (hudController != null && hudController.ammoCounter != null)
                {
                    root = hudController.ammoCounter.root;
                }
            }

            if (root == null)
            {
                // Try to find directly
                root = transform.Find("ammo-counter") as VisualElement;
            }

            InitializeReferences();
        }

        private void InitializeReferences()
        {
            if (root == null) return;

            magLabel = root.Q<Label>("magazine-count");
            reserveLabel = root.Q<Label>("reserve-ammo");

            if (magLabel != null) magLabel.text = "30";
            if (reserveLabel != null) reserveLabel.text = "120";

            // Find weapon manager
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                weaponManager = player.GetComponent<WeaponManager>();
            }
        }

        private void Update()
        {
            if (weaponManager == null) return;

            if (magLabel != null && reserveLabel != null)
            {
                magLabel.text = weaponManager._ammoSystem.CurrentMagazine > 0
                    ? weaponManager._ammoSystem.CurrentMagazine.ToString()
                    : "EMPTY";
                reserveLabel.text = weaponManager._ammoSystem.ReserveAmmo.ToString();
            }
        }
    }
}