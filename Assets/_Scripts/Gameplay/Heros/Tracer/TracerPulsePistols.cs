using UnityEngine;

public class TracerPulsePistols : HeroWeapon
{
    [Header("Pulse Pistols Settings")]
    [SerializeField] private float damageMin = 1.5f;
    [SerializeField] private float damageMax = 6f;
    [SerializeField] private float spread = 3f;
    [SerializeField] private int bulletsPerShot = 2;

    [Header("Effects")]
    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private GameObject impactEffectPrefab;
    [SerializeField] private GameObject tracerBulletPrefab;
    [SerializeField] private Transform leftMuzzle;
    [SerializeField] private Transform rightMuzzle;
    [SerializeField] private AudioClip fireSound;
    [SerializeField] private AudioClip reloadSound;
    [SerializeField] private AudioSource audioSource;

    private bool shootFromLeft = true;

    [Header("Camera")]
    [SerializeField] private Transform cameraRoot;

    [Header("Recoil")]
    [SerializeField] private float recoilAmount = 0.5f;

    private bool isFiring = false;
    private Vector3 recoilTarget = Vector3.zero;
    private Vector3 currentRecoil = Vector3.zero;
    private Camera mainCamera;

    public int CurrentAmmo => currentAmmo;
    public int MaxAmmo => maxAmmo;
    public bool IsFiring => isFiring;
    public bool IsReloading => isReloading;

    protected override void Start()
    {
        base.Start();

        weaponName = "Pulse Pistols";
        maxAmmo = 40;
        currentAmmo = maxAmmo;
        fireRate = 20f;
        reloadTime = 1f;
        damage = damageMax;
        range = 100f;

        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("Main Camera not found!");
        }

        if (cameraRoot == null && mainCamera != null)
        {
            cameraRoot = mainCamera.transform.parent;
        }

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }
    }

    private void Update()
    {
        HandleRecoil();

        if (isFiring && CanFire())
        {
            Fire();
        }
    }

    public override void Fire()
    {
        if (currentAmmo <= 0 || !CanFire())
            return;

        for (int i = 0; i < bulletsPerShot; i++)
        {
            FireBullet();
        }

        currentAmmo--;
        nextFireTime = Time.time + (1f / fireRate);
        InvokeOnAmmoChanged(currentAmmo, maxAmmo);
        InvokeOnWeaponFired();

        PlayFireEffects();
        ApplyRecoil();
    }

    private void FireBullet()
    {
        if (mainCamera == null)
            return;

        // Détermine le muzzle à utiliser (alterne entre gauche et droite)
        Transform currentMuzzle = shootFromLeft ? leftMuzzle : rightMuzzle;
        shootFromLeft = !shootFromLeft; // Alterne pour le prochain tir

        // Si pas de muzzle assigné, utilise la position de la caméra
        Vector3 muzzlePosition = currentMuzzle != null ? currentMuzzle.position : mainCamera.transform.position;

        Vector3 direction = mainCamera.transform.forward;
        direction = ApplySpread(direction);

        RaycastHit hit;
        Vector3 origin = mainCamera.transform.position;
        Vector3 endPoint;

        if (Physics.Raycast(origin, direction, out hit, range))
        {
            endPoint = hit.point;
            float distance = hit.distance;
            float damageFalloff = Mathf.Lerp(damageMax, damageMin, distance / range);

            OnBulletHit(hit, damageFalloff);
        }
        else
        {
            // Si pas de hit, la balle va jusqu'à la portée max
            endPoint = origin + direction * range;
        }

        // NOUVEAU : Spawn le tracer visuel
        if (tracerBulletPrefab != null)
        {
            GameObject tracerObj = Instantiate(tracerBulletPrefab, muzzlePosition, Quaternion.identity);
            TracerBullet tracer = tracerObj.GetComponent<TracerBullet>();
            if (tracer != null)
            {
                tracer.Initialize(muzzlePosition, endPoint);
            }
        }
    }

    private Vector3 ApplySpread(Vector3 direction)
    {
        float spreadX = Random.Range(-spread, spread);
        float spreadY = Random.Range(-spread, spread);

        Quaternion spreadRotation = Quaternion.Euler(spreadY, spreadX, 0);
        return spreadRotation * direction;
    }

    private void OnBulletHit(RaycastHit hit, float damage)
    {
        if (impactEffectPrefab != null)
        {
            GameObject impact = Instantiate(impactEffectPrefab, hit.point, Quaternion.LookRotation(hit.normal));
            Destroy(impact, 2f);
        }

        IDamageable damageable = hit.collider.GetComponent<IDamageable>();
        if (damageable != null)
        {
            damageable.TakeDamage((int)damage);

            Transform root = transform.root;
            TracerPulseBomb pulseBomb = root.GetComponent<TracerPulseBomb>();
            if (pulseBomb != null)
            {
                pulseBomb.AddCharge(damage);
                Debug.Log($"Pulse Bomb charge: +{damage}, Total: {pulseBomb.ChargeProgress * 100f}%");
            }
            else
            {
                Debug.LogWarning("TracerPulseBomb not found on root!");
            }
        }
    }

    protected override void ExecuteFire()
    {
        
    }

    public void StartFiring()
    {
        isFiring = true;
    }

    public void StopFiring()
    {
        isFiring = false;
    }

    public override void StartReload()
    {
        if (isReloading || currentAmmo == maxAmmo)
            return;

        isReloading = true;
        InvokeOnReloadStarted();

        Invoke(nameof(CompleteReload), reloadTime);
    }

    private void CompleteReload()
    {
        currentAmmo = maxAmmo;
        isReloading = false;

        InvokeOnAmmoChanged(currentAmmo, maxAmmo);
        InvokeOnReloadCompleted();
    }

    private void PlayFireEffects()
    {
        if (muzzleFlash != null)
        {
            muzzleFlash.Play();
        }

        if (fireSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(fireSound);
        }
    }

    private void ApplyRecoil()
    {
        if (cameraRoot == null)
            return;

        float recoilX = Random.Range(-recoilAmount, recoilAmount);
        float recoilY = Random.Range(recoilAmount * 0.5f, recoilAmount);

        recoilTarget += new Vector3(-recoilY, recoilX, 0);
    }

    private void HandleRecoil()
    {
        if (cameraRoot == null)
            return;

        recoilTarget = Vector3.Lerp(recoilTarget, Vector3.zero, Time.deltaTime * 5f);
        currentRecoil = Vector3.Slerp(currentRecoil, recoilTarget, Time.deltaTime * 10f);

        Vector3 currentEuler = cameraRoot.localEulerAngles;
        float currentPitch = currentEuler.x;

        if (currentPitch > 180f)
            currentPitch -= 360f;

        cameraRoot.localRotation = Quaternion.Euler(currentPitch + currentRecoil.x, currentRecoil.y, currentRecoil.z);
    }
}