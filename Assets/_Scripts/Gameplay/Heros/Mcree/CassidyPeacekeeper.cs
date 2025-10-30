using UnityEngine;

public class CassidyPeacekeeper : HeroWeapon
{
    [Header("Peacekeeper Settings")]
    [SerializeField] private float primaryDamage = 70f;
    [SerializeField] private float headshotMultiplier = 2f;
    [SerializeField] private float fanDamage = 50f;
    [SerializeField] private float fanFireRate = 6.67f;

    [Header("Weapon References")]
    public Transform muzzle;

    [Header("Effects")]
    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private GameObject impactEffectPrefab;
    public GameObject bulletTrailPrefab;
    [SerializeField] private AudioClip primaryFireSound;
    [SerializeField] private AudioClip fanFireSound;
    [SerializeField] private AudioClip reloadSound;
    [SerializeField] private AudioSource audioSource;

    [Header("Feedback")]
    [SerializeField] private float primaryCameraShake = 0.05f;
    [SerializeField] private float fanCameraShake = 0.03f;
    [SerializeField] private float shakeDuration = 0.08f;

    [Header("Crosshair")]
    [SerializeField] private float crosshairBloomAmount = 2f;
    [SerializeField] private float crosshairRecoverySpeed = 5f;

    private Camera mainCamera;
    private bool isFanningHammer = false;
    private bool isFiring = false;
    private int fanShotsRemaining = 0;
    private float nextFanFireTime = 0f;

    public bool IsFanning => isFanningHammer;
    public int CurrentAmmo => currentAmmo;
    public int MaxAmmo => maxAmmo;

    protected override void Start()
    {
        base.Start();

        weaponName = "Peacekeeper";
        maxAmmo = 6;
        currentAmmo = maxAmmo;
        fireRate = 2f;
        reloadTime = 1.5f;
        damage = primaryDamage;
        range = 200f;

        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("Main Camera not found!");
        }

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        if (muzzle == null)
        {
            muzzle = transform.Find("Muzzle");
            if (muzzle == null)
            {
                Debug.LogWarning("Muzzle not found! Create empty GameObject 'Muzzle' as child");
            }
        }
    }

    private void Update()
    {
        if (isFanningHammer)
        {
            UpdateFanTheHammer();
        }
        else if (isFiring && CanFire())
        {
            Fire();
        }
    }

    public override void Fire()
    {
        if (!CanFire())
            return;

        ExecuteFire();
        currentAmmo--;
        nextFireTime = Time.time + (1f / fireRate);
        InvokeOnAmmoChanged(currentAmmo, maxAmmo);
        InvokeOnWeaponFired();
    }

    protected override void ExecuteFire()
    {
        if (mainCamera == null)
            return;

        Vector3 muzzlePosition = muzzle != null ? muzzle.position : transform.position;
        Vector3 direction = mainCamera.transform.forward;

        RaycastHit hit;
        Vector3 cameraOrigin = mainCamera.transform.position;

        if (Physics.Raycast(cameraOrigin, direction, out hit, range))
        {
            CreateBulletTrail(muzzlePosition, hit.point);
            OnBulletHit(hit, primaryDamage, true);
        }
        else
        {
            Vector3 endPoint = cameraOrigin + direction * range;
            CreateBulletTrail(muzzlePosition, endPoint);
        }

        PlayFireEffects(false);

        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.Shake(shakeDuration, primaryCameraShake);
        }
    }

    public void StartFiring()
    {
        isFiring = true;
    }

    public void StopFiring()
    {
        isFiring = false;
    }

    public void FanTheHammer()
    {
        if (currentAmmo <= 0 || isFanningHammer || isReloading)
            return;

        isFanningHammer = true;
        fanShotsRemaining = currentAmmo;
        nextFanFireTime = Time.time;

        Debug.Log($"Fan the Hammer! {fanShotsRemaining} shots");
    }

    private void UpdateFanTheHammer()
    {
        if (Time.time < nextFanFireTime || fanShotsRemaining <= 0)
        {
            if (fanShotsRemaining <= 0)
            {
                isFanningHammer = false;
                Debug.Log("Fan the Hammer complete!");
            }
            return;
        }

        FireFanShot();
        fanShotsRemaining--;
        currentAmmo--;
        nextFanFireTime = Time.time + (1f / fanFireRate);

        InvokeOnAmmoChanged(currentAmmo, maxAmmo);
    }

    private void FireFanShot()
    {
        if (mainCamera == null)
            return;

        Vector3 muzzlePosition = muzzle != null ? muzzle.position : transform.position;

        Vector3 direction = mainCamera.transform.forward;
        float spreadAngle = 5f;
        direction = ApplySpread(direction, spreadAngle);

        RaycastHit hit;
        Vector3 cameraOrigin = mainCamera.transform.position;

        if (Physics.Raycast(cameraOrigin, direction, out hit, range))
        {
            CreateBulletTrail(muzzlePosition, hit.point);
            OnBulletHit(hit, fanDamage, false);
        }
        else
        {
            Vector3 endPoint = cameraOrigin + direction * range;
            CreateBulletTrail(muzzlePosition, endPoint);
        }

        PlayFireEffects(true);

        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.Shake(shakeDuration * 0.5f, fanCameraShake);
        }
    }

    private Vector3 ApplySpread(Vector3 direction, float spreadAngle)
    {
        float spreadX = Random.Range(-spreadAngle, spreadAngle);
        float spreadY = Random.Range(-spreadAngle, spreadAngle);

        Quaternion spreadRotation = Quaternion.Euler(spreadY, spreadX, 0);
        return spreadRotation * direction;
    }

    private void CreateBulletTrail(Vector3 start, Vector3 end)
    {
        if (bulletTrailPrefab == null)
            return;

        GameObject trail = Instantiate(bulletTrailPrefab);
        BulletTrail bulletTrail = trail.GetComponent<BulletTrail>();

        if (bulletTrail != null)
        {
            bulletTrail.Initialize(start, end);
        }
        else
        {
            Destroy(trail);
        }
    }

    private void OnBulletHit(RaycastHit hit, float baseDamage, bool canHeadshot)
    {
        if (impactEffectPrefab != null)
        {
            GameObject impact = Instantiate(impactEffectPrefab, hit.point,
                Quaternion.LookRotation(hit.normal));

            Color surfaceColor = GetSurfaceColor(hit);
            ParticleSystem ps = impact.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                var main = ps.main;
                main.startColor = new ParticleSystem.MinMaxGradient(surfaceColor);
            }

            Destroy(impact, 2f);
        }

        float finalDamage = baseDamage;
        bool isHeadshot = false;

        if (canHeadshot)
        {
            EnemyHeadshot headshot = hit.collider.GetComponent<EnemyHeadshot>();
            if (headshot != null)
            {
                finalDamage *= headshotMultiplier;
                isHeadshot = true;
                headshot.TakeDamage((int)finalDamage);

                if (HitmarkerManager.Instance != null)
                {
                    HitmarkerManager.Instance.ShowHitmarker(HitmarkerManager.HitType.Headshot);
                }

                AddUltimateCharge(finalDamage);
                return;
            }
        }

        IDamageable damageable = hit.collider.GetComponent<IDamageable>();
        if (damageable != null)
        {
            damageable.TakeDamage((int)finalDamage);

            if (HitmarkerManager.Instance != null)
            {
                HitmarkerManager.Instance.ShowHitmarker(HitmarkerManager.HitType.Normal);
            }

            AddUltimateCharge(finalDamage);

            if (damageable.IsDead())
            {
                OnEnemyKilled();
            }
        }
    }

    private Color GetSurfaceColor(RaycastHit hit)
    {
        Color color = Color.white;

        Renderer renderer = hit.collider.GetComponent<Renderer>();
        if (renderer == null || renderer.material == null)
            return color;

        Material mat = renderer.material;

        if (mat.HasProperty("_BaseColor"))
        {
            color = mat.GetColor("_BaseColor");
        }
        else if (mat.HasProperty("_Color"))
        {
            color = mat.GetColor("_Color");
        }

        return color;
    }

    private void AddUltimateCharge(float damage)
    {
        Transform root = transform.root;
        CassidyDeadeye deadeye = root.GetComponent<CassidyDeadeye>();
        if (deadeye != null)
        {
            deadeye.AddCharge(damage);
        }
    }

    private void OnEnemyKilled()
    {
        if (TimeManager.Instance != null)
        {
            TimeManager.Instance.SlowMotion(0.2f, 0.5f);
        }
    }

    private void PlayFireEffects(bool isFan)
    {
        if (muzzleFlash != null)
        {
            muzzleFlash.Play();
        }

        AudioClip soundToPlay = isFan ? fanFireSound : primaryFireSound;
        if (soundToPlay != null && audioSource != null)
        {
            audioSource.PlayOneShot(soundToPlay);
        }
    }

    public override void StartReload()
    {
        if (isReloading || currentAmmo == maxAmmo || isFanningHammer)
            return;

        isFanningHammer = false;
        fanShotsRemaining = 0;

        isReloading = true;
        InvokeOnReloadStarted();

        if (reloadSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(reloadSound);
        }

        Invoke(nameof(CompleteReload), reloadTime);
    }

    private void CompleteReload()
    {
        currentAmmo = maxAmmo;
        isReloading = false;

        InvokeOnAmmoChanged(currentAmmo, maxAmmo);
        InvokeOnReloadCompleted();
    }

    public void InstantReload()
    {
        CancelInvoke(nameof(CompleteReload));
        currentAmmo = maxAmmo;
        isReloading = false;
        isFanningHammer = false;
        fanShotsRemaining = 0;

        InvokeOnAmmoChanged(currentAmmo, maxAmmo);
    }
}