// ---------------------------------------------------------------------------
// AttachmentSystem.cs
// ---------------------------------------------------------------------------
// Data-driven attachment system (sights, grips, barrels) with modifier application.
// ---------------------------------------------------------------------------

using System.Collections.Generic;
using UnityEngine;

namespace WeaponSystem
{
    public enum AttachmentType { Sight, Grip, Barrel, Magazine, Stock, Laser }

    public class AttachmentSlot
    {
        public AttachmentType SlotType;
        public Transform MountPoint;
        public AttachmentData CurrentAttachment;

        public bool IsOccupied => CurrentAttachment != null;

        public void SetAttachment(AttachmentData attachment, Transform mountPoint = null)
        {
            CurrentAttachment = attachment;
            MountPoint = mountPoint;
        }

        public void Clear()
        {
            CurrentAttachment = null;
            MountPoint = null;
        }
    }

    public class AttachmentSystem
    {
        private readonly Dictionary<AttachmentType, AttachmentSlot> _slots;

        public AttachmentSystem()
        {
            _slots = new Dictionary<AttachmentType, AttachmentSlot>();
            foreach (AttachmentType type in System.Enum.GetValues(typeof(AttachmentType)))
            {
                _slots[type] = new AttachmentSlot { SlotType = type };
            }
        }

        public AttachmentSlot GetSlot(AttachmentType type)
        {
            return _slots[type];
        }

        public bool HasAttachment(AttachmentType type) => _slots[type].IsOccupied;

        public AttachmentData GetAttachment(AttachmentType type) => _slots[type].CurrentAttachment;

        public void AddAttachment(AttachmentType type, AttachmentData attachment, Transform mountPoint = null)
        {
            if (_slots.ContainsKey(type))
            {
                _slots[type].SetAttachment(attachment, mountPoint);
            }
        }

        public void RemoveAttachment(AttachmentType type)
        {
            if (_slots.ContainsKey(type))
            {
                _slots[type].Clear();
            }
        }

        public void ClearAllAttachments()
        {
            foreach (var slot in _slots.Values)
            {
                slot.Clear();
            }
        }

        /// <summary>
        /// Applies active attachment modifiers to a weapon.
        /// </summary>
        public void ApplyAttachments(Weapon weapon)
        {
            foreach (var slot in _slots.Values)
            {
                if (slot.IsOccupied && slot.CurrentAttachment != null)
                {
                    // Apply damage
                    weapon.Damage += slot.CurrentAttachment.DamageModifier;

                    // Apply accuracy
                    weapon.Spread += slot.CurrentAttachment.AccuracyModifier;

                    // Apply range
                    weapon.DamageFalloff = Mathf.Max(0.1f, weapon.DamageFalloff + slot.CurrentAttachment.RangeModifier);

                    // Apply fire rate
                    weapon.RoundsPerMinute = Mathf.Max(50f, weapon.RoundsPerMinute + slot.CurrentAttachment.FireRateModifier);

                    // Apply recoil
                    weapon.RecoilRecoverySpeed = Mathf.Max(0.1f, weapon.RecoilRecoverySpeed + slot.CurrentAttachment.RecoilModifier);

                    Debug.Log($"Applied {slot.CurrentAttachment.Name} ({slot.SlotType}) to {weapon.Name}");
                }
            }
        }
    }

    [Serializable]
    public class AttachmentData
    {
        public AttachmentType Type;
        public string Name;
        public string Description;
        public float DamageModifier = 0f;
        public float AccuracyModifier = 0f;
        public float RangeModifier = 0f;
        public float FireRateModifier = 0f;
        public float RecoilModifier = 0f;
        public GameObject ModelPrefab;
        public AudioClip EquipSound;
        public AudioClip UnequipSound;
    }
}
