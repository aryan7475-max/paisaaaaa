// ---------------------------------------------------------------------------
// AmmoSystem.cs
// ---------------------------------------------------------------------------
// Ammunition management: magazine, reserve, and reload types.
// ---------------------------------------------------------------------------

using System;
using UnityEngine;

namespace WeaponSystem
{
    public sealed class AmmoSystem
    {
        public int MagazineSize { get; private set; }
        public int CurrentMagazine { get; private set; }
        public int ReserveAmmo { get; private set; }
        public int MaxReserveAmmo { get; private set; }
        public ReloadType ReloadType { get; set; }

        public bool IsMagazineEmpty => CurrentMagazine <= 0;
        public bool IsReserveEmpty => ReserveAmmo <= 0;
        public bool IsFullyLoaded => CurrentMagazine >= MagazineSize;

        public event Action OnMagazineEmpty;
        public event Action OnAmmoDepleted;
        public event Action OnReloadComplete;

        public AmmoSystem(int magazineSize, int reserveAmmo, ReloadType reloadType = ReloadType.Tactical)
        {
            MagazineSize = magazineSize;
            CurrentMagazine = magazineSize;
            MaxReserveAmmo = reserveAmmo;
            ReserveAmmo = reserveAmmo;
            ReloadType = reloadType;
        }

        public bool TryConsumeAmmo(int amount = 1)
        {
            if (CurrentMagazine < amount) return false;

            CurrentMagazine -= amount;
            if (CurrentMagazine <= 0)
            {
                OnMagazineEmpty?.Invoke();
            }
            return true;
        }

        public bool CanFire(int amount = 1) => CurrentMagazine >= amount;

        public void AddReserveAmmo(int amount)
        {
            ReserveAmmo = Mathf.Clamp(ReserveAmmo + amount, 0, MaxReserveAmmo);
        }

        /// <summary>
        /// Performs a single reload step. For shell-by-shell this loads one shell;
        /// otherwise it refills the whole magazine.
        /// </summary>
        public int Reload()
        {
            int space = MagazineSize - CurrentMagazine;
            if (space <= 0 || ReserveAmmo <= 0) return 0;

            int toLoad;
            switch (ReloadType)
            {
                case ReloadType.ShellByShell:
                    toLoad = Mathf.Min(1, Mathf.Min(space, ReserveAmmo));
                    break;
                case ReloadType.Empty:
                case ReloadType.Tactical:
                default:
                    toLoad = Mathf.Min(space, ReserveAmmo);
                    break;
            }

            CurrentMagazine += toLoad;
            ReserveAmmo -= toLoad;

            if (ReloadType != ReloadType.ShellByShell || IsFullyLoaded || ReserveAmmo <= 0)
            {
                OnReloadComplete?.Invoke();
            }

            return toLoad;
        }

        public void FireShot()
        {
            if (!TryConsumeAmmo(1))
            {
                OnAmmoDepleted?.Invoke();
            }
        }

        public int GetTotalAmmoCount() => CurrentMagazine + ReserveAmmo;
    }
}