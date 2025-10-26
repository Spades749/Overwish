using System;
using UnityEngine;

public abstract class HeroWeapon : MonoBehaviour
{
    [Header("Weapon Settings")]
    [SerializeField] protected string weaponName;
    [SerializeField] protected int maxAmmo;
    [SerializeField] protected int currentAmmo;
    [SerializeField] protected float fireRate;
    [SerializeField] protected float reloadTime;
    [SerializeField] protected float damage;
    [SerializeField] protected float range = 100f;

    protected float nextFireTime = 0f;
    protected bool isReloading = false;

    public string WeaponName => weaponName;
    public int MaxAmmo => maxAmmo;
    public int CurrentAmmo => currentAmmo;
    public bool IsReloading => isReloading;
    public float ReloadProgress { get; protected set; }

    public event Action<int, int> OnAmmoChanged;
    public event Action OnWeaponFired;
    public event Action OnReloadStarted;
    public event Action OnReloadCompleted;

    protected void InvokeOnAmmoChanged(int current, int max)
    {
        OnAmmoChanged?.Invoke(current, max);
    }

    protected void InvokeOnWeaponFired()
    {
        OnWeaponFired?.Invoke();
    }

    protected void InvokeOnReloadStarted()
    {
        OnReloadStarted?.Invoke();
    }

    protected void InvokeOnReloadCompleted()
    {
        OnReloadCompleted?.Invoke();
    }

    protected virtual void Start()
    {
        currentAmmo = maxAmmo;
    }

    public virtual bool CanFire()
    {
        return !isReloading && currentAmmo > 0 && Time.time >= nextFireTime;
    }

    public virtual void Fire()
    {
        if (!CanFire())
            return;

        ExecuteFire();
        currentAmmo--;
        nextFireTime = Time.time + (1f / fireRate);
        InvokeOnAmmoChanged(currentAmmo, maxAmmo);
        InvokeOnWeaponFired();
    }

    protected abstract void ExecuteFire();

    public virtual void StartReload()
    {
        if (isReloading || currentAmmo >= maxAmmo)
            return;

        StartCoroutine(ReloadCoroutine());
    }

    protected virtual System.Collections.IEnumerator ReloadCoroutine()
    {
        isReloading = true;
        ReloadProgress = 0f;
        InvokeOnReloadStarted();

        float elapsed = 0f;
        while (elapsed < reloadTime)
        {
            elapsed += Time.deltaTime;
            ReloadProgress = elapsed / reloadTime;
            yield return null;
        }

        currentAmmo = maxAmmo;
        isReloading = false;
        ReloadProgress = 1f;
        InvokeOnReloadCompleted();
        InvokeOnAmmoChanged(currentAmmo, maxAmmo);
    }
}