// ---------------------------------------------------------------------------
// HUISystemInitializer.cs
// Initializes the HUD and menu systems when the game starts.
// ---------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UIElements;

namespace FPSProject.HUISystem
{
    public class HUISystemInitializer : MonoBehaviour
    {
        [Header("HUD Asset Reference")]
        [SerializeField] private HUDAssetReference hudAssetReference;

        [Header("Menu Asset Reference")]
        [SerializeField] private VisualTreeAsset menuVisualTree;

        private void Awake()
        {
            InitializeHUD();
            InitializeMenus();
        }

        private void InitializeHUD()
        {
            // Try to find or create the HUD GameObject
            GameObject hudObject = GameObject.Find("HUD");

            if (hudObject == null)
            {
                hudObject = new GameObject("HUD");
                DontDestroyOnLoad(hudObject);
            }

            // Load the UXML
            if (hudAssetReference != null && hudAssetReference.UXMLAsset != null)
            {
                var UIDocument = hudObject.AddComponent<UIDocument>();
                UIDocument.rootVisualElement.style.display = Display.Flex;
                UIDocument.ussClassName = "hud-root";

                // Register the UXML visual tree
                var uxml = hudAssetReference.UXMLAsset;
                uxml.CloneTree(UIDocument.rootVisualElement);

                // Initialize the HUD controller
                var controller = hudObject.AddComponent<HUDController>();
                controller.root = UIDocument.rootVisualElement;

                // Find sub-elements and initialize them
                var healthBar = UIDocument.rootVisualElement.Q<VisualElement>("health-progress");
                if (healthBar != null)
                {
                    var hb = hudObject.AddComponent<HealthBar>();
                    hb.root = UIDocument.rootVisualElement;
                }

                var ammoCounter = UIDocument.rootVisualElement.Q<VisualElement>("magazine-count");
                // ... etc
            }
        }

        private void InitializeMenus()
        {
            // Load the menu visual tree
            if (menuVisualTree != null)
            {
                // Create menu game object
                GameObject menuObject = new GameObject("MenuSystem");
                DontDestroyOnLoad(menuObject);

                var UIDocument = menuObject.AddComponent<UIDocument>();
                UIDocument.rootVisualElement.style.display = Display.Flex;

                // Clone the menu UXML
                menuVisualTree.CloneTree(UIDocument.rootVisualElement);

                // Initialize MenuManager
                var menuManager = menuObject.AddComponent<MenuManager>();
                menuManager.root = UIDocument.rootVisualElement;
            }
        }
    }

// Helper class for asset references
[Serializable]
public class HUDAssetReference
{
    public UXMLAsset UXMLAsset;
}