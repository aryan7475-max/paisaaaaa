// ---------------------------------------------------------------------------
// AmmoCounter.cs
// Ammo counter: shows magazine count and reserve ammo (mag/reserve).
// ---------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UIElements;

namespace FPSProject.HUISystem
{
    public class AmmoCounter : MonoBehaviour
    {
        private Label magLabel;
        private Label reserveLabel;
        private WeaponManager weaponManager;

        public void Initialize(rootElement)
        {
            magLabel = rootElement.Q<Label>("magazine-count");
            reserveLabel = rootElement.Q<Label>("reserve-ammo");

            if (magLabel != null) magLabel.text = "30";
            if (reserveLabel != null) reserveLabel.text = "120";
        }

        public void UpdateAmmo(int magazineCount, int reserveAmmo)
        {
            if (magLabel != null) magLabel.text = magazineCount > 0 ? magazineCount.ToString() : "EMPTY";
            if (reserveLabel != null) reserveLabel.text = reserveAmmo.ToString();
        }

        public void Hide()
        {
            if (gameObject != null) gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            // Find weapon manager reference
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                weaponManager = player.GetComponent<WeaponManager>();
                if (weaponManager != null)
                {
                    // We'll update from events elsewhere
                }
            }
        }
    }
}