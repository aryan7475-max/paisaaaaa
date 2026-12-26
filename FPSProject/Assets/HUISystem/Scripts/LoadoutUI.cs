// ---------------------------------------------------------------------------
// LoadoutUI.cs
// Manages the Loadout menu where players can select and equip weapons and attachments.
// ---------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UIElements;
using WeaponSystem; // Need reference to weapon system namespace

namespace FPSProject.HUISystem
{
    public class LoadoutUI : MonoBehaviour
    {
        private VisualElement root;
        private ProgressionSystem progressionSystem;

        // Weapon slot elements
        private VisualElement weaponSlotsContainer;
        private List<VisualElement> weaponSlotElements = new List<VisualElement>();

        // Current selection
        private int selectedWeaponIndex = -1;

        private void Awake()
        {
            // Find root from menu
            var menuRoot = GetComponentInParent<VisualElement>().Q<VisualElement>("menu-root");
            if (menuRoot != null)
            {
                root = menuRoot.Q<Element>("loadout-menu");
            }

            if (root == null)
            {
                root = transform.Find("loadout-menu");
            }

            progressionSystem = FindObjectOfType<ProgressionSystem>();

            InitializeReferences();
            LoadWeapons();
        }

        private void InitializeReferences()
        {
            if (root == null) return;

            weaponSlotsContainer = root.Q<VisualElement>("weapon-list");
        }

        private void LoadWeapons()
        {
            if (weaponSlotsContainer == null || progressionSystem == null) return;

            weaponSlotsContainer.Clear();

            // Get unlocked weapons
            var unlockedWeapons = progressionSystem.UnlockedWeapons;

            foreach (var weaponId in unlockedWeapons)
            {
                // Find the WeaponData asset by ID
                var weaponData = Resources.Load<WeaponData>($"WeaponData/{weaponId}");
                if (weaponData == null) continue;

                // Create weapon slot
                var slot = CreateWeaponSlot(weaponData);
                weaponSlotsContainer.Add(slot);
                weaponSlotElements.Add(slot);
            }
        }

        private VisualElement CreateWeaponSlot(WeaponData data)
        {
            var slot = new VisualElement();
            slot.name = $"weapon-slot-{data.WeaponName}";
            slot.style.width = 100f;
            slot.style.height = 80f;
            slot.style.margin = 4f;
            slot.style.backgroundColor = new Color(0.1f, 0.1f, 0.1f);
            slot.style.borderRadius = 4f;
            slot.style.overflow = Overflow.Hidden;
            slot.Cursor = CursorArrow;

            // Weapon name label
            var nameLabel = new Label(data.WeaponName);
            nameLabel.AddToClassList("weapon-slot-name");
            nameLabel.style.position = Position.Absolute;
            nameLabel.style.bottom = 4f;
            nameLabel.style.width = 100f;
            nameLabel.style.textAlign = TextAnchor.UpperCenter;
            slot.Add(nameLabel);

            // Weapon icon placeholder
            var icon = new VisualElement();
            icon.style.width = 40f;
            icon.style.height = 40f;
            icon.style.position = Position.Absolute;
            icon.style.top = 4f;
            icon.style.center = Pivot.Center;
            icon.style.backgroundColor = new Color(0.3f, 0.3f, 0.3f);
            icon.style.backgroundImage = MakePlaceholderIcon(data.WeaponName);
            slot.Add(icon);

            // Click to select
            slot.RegisterCallback<ClickEvent>(OnSlotClick);

            // Mark as unlocked
            var lockIcon = new Label("UNLOCKED");
            lockIcon.AddToClassList("unlock-status");
            lockIcon.style.position = Position.Absolute;
            lockIcon.style.top = 4f;
            lockIcon.style.color = Color.green;
            slot.Add(lockIcon);

            return slot;
        }

        private static Texture2D MakePlaceholderIcon(string name)
        {
            var tex = new Texture2D(40, 40);
            tex.filterMode = FilterMode.Bilinear;
            Color32[] pixels = new Color32[40 * 40];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(60, 60, 60, 255);
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        private void OnSlotClick(ClickEvent evt)
        {
            var slot = evt.target as VisualElement;
            if (slot == null) return;

            // Deselect previous
            if (selectedWeaponIndex >= 0 && selectedWeaponIndex < weaponSlotElements.Count)
            {
                weaponSlotElements[selectedWeaponIndex].RemoveFromClassList("selected");
            }

            // Select new
            selectedWeaponIndex = weaponSlotElements.IndexOf(slot);
            if (selectedWeaponIndex >= 0)
            {
                slot.AddToClassList("selected");

                // Equip this weapon
                EquipSelectedWeapon();
            }
        }

        private void EquipSelectedWeapon()
        {
            if (selectedWeaponIndex < 0 || selectedWeaponIndex >= weaponSlotElements.Count) return;

            var slot = weaponSlotElements[selectedWeaponIndex];
            var weaponData = GetWeaponDataFromSlot(slot);
            if (weaponData == null) return;

            // Find the GameManager and equip the weapon
            var gameManager = FindObjectOfType<GameCore.GameManager>();
            var weaponManager = FindObjectOfType<WeaponSystem.WeaponManager>();

            if (weaponManager != null)
            {
                weaponManager.EquipWeapon(weaponData);
            }

            // Switch to gameplay HUD state
            var hudController = FindObjectOfType<HUDController>();
            if (hudController != null)
            {
                hudController.OnWeaponEquipped?.Invoke(new WeaponSystem.Weapon(weaponData.Name, WeaponSystem.Weapon.WeaponType.AssaultRifle, FireMode.Auto, RecoilPattern.Rising, 1f, 30f, 0.95f, weaponData.MagazineCapacity));
            }

            // Return to main menu
            ChangeMenuState(MenuState.MainMenu);
        }

        private WeaponData GetWeaponDataFromSlot(VisualElement slot)
        {
            // This is a simplification - in a full implementation,
            // we'd store the WeaponData reference on the slot element
            var name = slot.Q<Label>("weapon-slot-name")?.text;
            if (string.IsNullOrEmpty(name)) return null;

            // Load from resources
            return Resources.Load<WeaponData>($"WeaponData/{name}");
        }

        private void ChangeMenuState(MenuState state)
        {
            var menuManager = FindObjectOfType<MenuManager>();
            if (menuManager != null)
            {
                menuManager.ChangeMenuState(state);
            }
        }
    }
}