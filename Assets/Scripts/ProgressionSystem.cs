// ---------------------------------------------------------------------------
// ProgressionSystem.cs
// ---------------------------------------------------------------------------
// Manages player XP, levels, unlockable weapons, attachments, and perks.
// ---------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameCore
{
    [DisallowMultipleComponent]
    public sealed class ProgressionSystem : MonoBehaviour
    {
        private static ProgressionSystem _instance;
        public static ProgressionSystem Instance => _instance;

        [Header("Level & XP")]
        [SerializeField] private int _currentLevel = 1;
        [SerializeField] private int _currentXP = 0;
        [SerializeField] private int _baseXPPerLevel = 1000;

        [Header("Unlocks")]
        [SerializeField] private List<string> _unlockedWeapons = new List<string> { "DefaultPistol" };
        [SerializeField] private List<string> _unlockedAttachments = new List<string>();
        [SerializeField] private List<string> _unlockedPerks = new List<string>();

        public int CurrentLevel => _currentLevel;
        public int CurrentXP => _currentXP;
        public int XPToNextLevel => _baseXPPerLevel * _currentLevel;
        public IReadOnlyList<string> UnlockedWeapons => _unlockedWeapons;
        public IReadOnlyList<string> UnlockedAttachments => _unlockedAttachments;
        public IReadOnlyList<string> UnlockedPerks => _unlockedPerks;

        public event Action<int, int> OnXPChanged; // (currentXP, xpToNextLevel)
        public event Action<int> OnLevelUp;        // (newLevel)
        public event Action<string, string> OnItemUnlocked; // (category, itemId)

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
        }

        public void AddXP(int amount)
        {
            if (amount <= 0) return;

            _currentXP += amount;
            OnXPChanged?.Invoke(_currentXP, XPToNextLevel);

            while (_currentXP >= XPToNextLevel)
            {
                _currentXP -= XPToNextLevel;
                LevelUp();
            }
        }

        private void LevelUp()
        {
            _currentLevel++;
            OnLevelUp?.Invoke(_currentLevel);
            OnXPChanged?.Invoke(_currentXP, XPToNextLevel);
            Debug.Log($"Player leveled up! New level: {_currentLevel}");
        }

        public bool UnlockWeapon(string weaponId)
        {
            if (string.IsNullOrEmpty(weaponId) || _unlockedWeapons.Contains(weaponId)) return false;

            _unlockedWeapons.Add(weaponId);
            OnItemUnlocked?.Invoke("Weapon", weaponId);
            return true;
        }

        public bool UnlockAttachment(string attachmentId)
        {
            if (string.IsNullOrEmpty(attachmentId) || _unlockedAttachments.Contains(attachmentId)) return false;

            _unlockedAttachments.Add(attachmentId);
            OnItemUnlocked?.Invoke("Attachment", attachmentId);
            return true;
        }

        public bool UnlockPerk(string perkId)
        {
            if (string.IsNullOrEmpty(perkId) || _unlockedPerks.Contains(perkId)) return false;

            _unlockedPerks.Add(perkId);
            OnItemUnlocked?.Invoke("Perk", perkId);
            return true;
        }

        public bool IsWeaponUnlocked(string weaponId) => _unlockedWeapons.Contains(weaponId);
        public bool IsAttachmentUnlocked(string attachmentId) => _unlockedAttachments.Contains(attachmentId);
        public bool IsPerkUnlocked(string perkId) => _unlockedPerks.Contains(perkId);

        public void LoadProgression(int level, int xp, List<string> weapons, List<string> attachments, List<string> perks)
        {
            _currentLevel = Mathf.Max(1, level);
            _currentXP = Mathf.Max(0, xp);

            if (weapons != null) _unlockedWeapons = new List<string>(weapons);
            if (attachments != null) _unlockedAttachments = new List<string>(attachments);
            if (perks != null) _unlockedPerks = new List<string>(perks);

            OnXPChanged?.Invoke(_currentXP, XPToNextLevel);
        }
    }
}
