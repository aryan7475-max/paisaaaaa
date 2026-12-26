// ---------------------------------------------------------------------------
// WeaponIcon.cs
// Weapon icon display in HUD, updates when weapon changes.
// ---------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UIElements;

namespace FPSProject.HUISystem
{
    public class WeaponIcon : MonoBehaviour
    {
        private VisualElement root;
        private Image weaponImage;
        private Label weaponNameLabel;

        public void Initialize(rootElement)
        {
            root = rootElement.Q<VisualElement>("weapon-icon");
            weaponImage = root.Q<Image>("weapon-image");
            weaponNameLabel = root.Q<Label>("weapon-name");

            if (root != null) root.AddToClassList("hidden");
        }

        public void UpdateWeapon(WeaponData data)
        {
            if (data == null) return;

            if (weaponImage != null && data.WeaponModel != null)
            {
                // Try to load the weapon model's icon or use a default
                Sprite icon = data.WeaponIcon;
                if (icon == null && data.WeaponModel != null)
                {
                    // Try to get a sprite from the model or use a placeholder
                    icon = Sprite.Create(
                        Texture2D.whiteTexture,
                        new Rect(0, 0, 64, 64),
                        new Vector2(0.5f, 0.5f)
                    );
                }
                weaponImage.sprite = icon;
            }

            if (weaponNameLabel != null)
            {
                weaponNameLabel.text = data.WeaponName ?? "Unknown";
            }

            if (root != null) root.RemoveFromClassList("hidden");
        }

        public void Hide()
        {
            if (root != null) root.AddToClassList("hidden");
        }
    }
}