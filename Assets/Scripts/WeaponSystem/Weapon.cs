// ---------------------------------------------------------------------------
// Weapon.cs
// ---------------------------------------------------------------------------
// Base weapon class with fire modes, recoil patterns, spread, damage falloff.
// ---------------------------------------------------------------------------

using UnityEngine;

namespace WeaponSystem
{
    public enum FireMode { Auto, Semi, Burst }
    public enum RecoilPattern { None, Rising, Random }
    public enum ReloadType { Tactical, Empty, ShellByShell }
    public enum WeaponType { AssaultRifle, Shotgun, SniperRifle, Pistol }
    public enum ProjectileType { Hitscan, Physics }

    public interface IDamageable
    {
        void TakeDamage(float damage);
    }

    public abstract class Weapon
    {
        public string Name { get; set; }
        public WeaponType Type { get; set; }
        public FireMode FireMode { get; set; }
        public RecoilPattern RecoilPattern { get; set; }
        public float Spread { get; set; } // degrees
        public float Damage { get; set; } // base damage
        public float DamageFalloff { get; set; } // multiplier with distance
        public float DamageFalloffStart { get; set; }
        public float DamageFalloffEnd { get; set; }
        public float MinDamageMultiplier { get; set; }

        public int MagazineCapacity { get; protected set; }
        public int CurrentMagazine { get; protected set; }
        public int ReserveAmmo { get; set; }
        public ReloadType ReloadType { get; set; }

        public float RoundsPerMinute { get; set; } = 600f;
        public float RecoilRecoverySpeed { get; set; } = 5f;

        protected Weapon(string name, WeaponType type, FireMode fireMode, RecoilPattern recoil,
                         float spread, float damage, float damageFalloff, int magazineCapacity)
        {
            Name = name;
            Type = type;
            FireMode = fireMode;
            RecoilPattern = recoil;
            Spread = spread;
            Damage = damage;
            DamageFalloff = damageFalloff;
            MagazineCapacity = magazineCapacity;
            CurrentMagazine = magazineCapacity;
        }

        public abstract void Fire();

        public void Reload()
        {
            // implementation varies per weapon type
        }

        public void SwitchFireMode()
        {
            // cycle through fire modes
        }

        public float CalculateDamage(float distance)
        {
            if (distance <= DamageFalloffStart) return Damage;
            if (distance >= DamageFalloffEnd) return Damage * MinDamageMultiplier;

            float t = (distance - DamageFalloffStart) / (DamageFalloffEnd - DamageFalloffStart);
            return Mathf.Lerp(Damage, Damage * MinDamageMultiplier, t);
        }

        public virtual void ApplyRecoil()
        {
            // apply recoil pattern
        }
    }

    public class AssaultRifle : Weapon
    {
        public AssaultRifle(string name, WeaponData data) : base(
            name, WeaponType.AssaultRifle, FireMode.Auto, data.RecoilPattern,
            data.BaseSpread, data.BaseDamage, 0.95f, data.MagazineCapacity)
        {
            RoundsPerMinute = data.RoundsPerMinute;
            RecoilRecoverySpeed = data.RecoilRecoverySpeed;
        }

        public override void Fire() { }
    }

    public class Shotgun : Weapon
    {
        public Shotgun(string name, WeaponData data) : base(
            name, WeaponType.Shotgun, FireMode.Semi, data.RecoilPattern,
            data.BaseSpread, data.BaseDamage, 0.85f, data.MagazineCapacity)
        {
            RoundsPerMinute = data.RoundsPerMinute;
            RecoilRecoverySpeed = data.RecoilRecoverySpeed;
        }

        public override void Fire() { }
    }

    public class SniperRifle : Weapon
    {
        public SniperRifle(string name, WeaponData data) : base(
            name, WeaponType.SniperRifle, FireMode.Semi, data.RecoilPattern,
            data.BaseSpread, data.BaseDamage, 0.99f, data.MagazineCapacity)
        {
            RoundsPerMinute = data.RoundsPerMinute;
            RecoilRecoverySpeed = data.RecoilRecoverySpeed;
        }

        public override void Fire() { }
    }

    public class Pistol : Weapon
    {
        public Pistol(string name, WeaponData data) : base(
            name, WeaponType.Pistol, FireMode.Semi, data.RecoilPattern,
            data.BaseSpread, data.BaseDamage, 0.98f, data.MagazineCapacity)
        {
            RoundsPerMinute = data.RoundsPerMinute;
            RecoilRecoverySpeed = data.RecoilRecoverySpeed;
        }

        public override void Fire() { }
    }
}