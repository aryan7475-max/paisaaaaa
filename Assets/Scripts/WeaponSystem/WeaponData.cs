// ---------------------------------------------------------------------------
// WeaponData.cs
// ---------------------------------------------------------------------------
// ScriptableObject-based weapon data definitions.
// ---------------------------------------------------------------------------

using UnityEngine;

namespace WeaponSystem
{
    public enum WeaponType { AssaultRifle, Shotgun, SniperRifle, Pistol }

    [CreateAssetMenu(fileName = "WeaponData", menuName = "Weapon System/Weapon Data")]
    public class WeaponData : ScriptableObject
    {
        [Header("Identity")]
        public string WeaponName;
        public WeaponType WeaponType;
        public GameObject WeaponModel;
        public Sprite WeaponIcon;

        [Header("Fire Modes")]
        public bool AllowAuto = true;
        public bool AllowSemi = true;
        public bool AllowBurst = false;
        public int BurstCount = 3;

        [Header("Recoil")]
        public RecoilPattern RecoilPattern = RecoilPattern.Rising;
        public Vector2 RecoilMin = new Vector2(0.5f, 1f);
        public Vector2 RecoilMax = new Vector2(1.5f, 3f);
        public float RecoilRecoverySpeed = 5f;

        [Header("Spread")]
        public float BaseSpread = 1f;
        public float MaxSpread = 8f;
        public float SpreadIncreasePerShot = 0.5f;
        public float SpreadRecoverySpeed = 3f;
        public float MovementSpreadMultiplier = 2f;
        public float JumpSpreadMultiplier = 4f;

        [Header("Damage")]
        public float BaseDamage = 30f;
        public float HeadshotMultiplier = 2f;
        public float LimbMultiplier = 0.75f;
        public float DamageFalloffStart = 30f;
        public float DamageFalloffEnd = 100f;
        public float MinDamageMultiplier = 0.5f;

        [Header("Fire Rate")]
        public float RoundsPerMinute = 600f;

        [Header("Ammo")]
        public int MagazineCapacity = 30;
        public int MaxReserveAmmo = 120;
        public ReloadType ReloadType = ReloadType.Tactical;
        public float ReloadTimeTactical = 2f;
        public float ReloadTimeEmpty = 2.5f;
        public float ShellReloadTime = 0.5f;

        [Header("Range")]
        public float EffectiveRange = 50f;
        public float MaxRange = 200f;

        [Header("Visuals")]
        public GameObject MuzzleFlashPrefab;
        public GameObject ShellEjectionPrefab;
        public GameObject BulletTrailPrefab;
        public GameObject ImpactDecalPrefab;
        public AudioClip FireSound;
        public AudioClip ReloadSound;
        public AudioClip EmptySound;

        [Header("Animation")]
        public float DrawTime = 0.5f;
        public float HolsterTime = 0.3f;
        public string FireAnimationTrigger = "Fire";
        public string ReloadAnimationTrigger = "Reload";

        [Header("Attachments")]
        public AttachmentSlot[] AttachmentSlots;

        public Weapon CreateWeapon()
        {
            return WeaponType switch
            {
                WeaponType.AssaultRifle => new AssaultRifle(WeaponName, this),
                WeaponType.Shotgun => new Shotgun(WeaponName, this),
                WeaponType.SniperRifle => new SniperRifle(WeaponName, this),
                WeaponType.Pistol => new Pistol(WeaponName, this),
                _ => null
            };
        }
    }

    [Serializable]
    public class AttachmentSlot
    {
        public AttachmentType SlotType;
        public Transform MountPoint;
        public AttachmentData CurrentAttachment;

        public bool IsOccupied => CurrentAttachment != null;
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