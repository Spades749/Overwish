using UnityEngine;
using UnityEngine.Serialization;

public class TracerPulsePistols : HeroWeapon
{
    [Header("Pulse Pistols Settings")]
    [SerializeField] private float damageMin = 1.5f;
    [SerializeField] private float damageMax = 6f;
    [SerializeField] private float spread = 3f;
    [SerializeField] private int bulletsPerShot = 2;

    [Header("Weapon References")]
    [SerializeField] private Transform leftMuzzle;
    [SerializeField] private Transform rightMuzzle;

    [Header("Effects")]
    [SerializeField] private ParticleSystem LeftMuzzleFlash;
    [SerializeField] private ParticleSystem RightMuzzleFlash;
    [SerializeField] private GameObject impactEffectPrefab;
    [SerializeField] private GameObject bulletTrailPrefab;
    [SerializeField] private AudioClip fireSound;
    [SerializeField] private AudioClip reloadSound;
    [SerializeField] private AudioSource audioSource;

    [Header("Feedback")]
    [SerializeField] private float fireCameraShake = 0.02f;
    [SerializeField] private float fireCameraShakeDuration = 0.05f;

    [Header("Camera")]
    [SerializeField] private Transform cameraRoot;

    private bool isFiring = false;
    private Camera mainCamera;
    private bool useLeftGun = true;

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

        if (leftMuzzle == null)
        {
            Transform leftPulse = transform.Find("Left_Pulse");
            if (leftPulse != null)
            {
                leftMuzzle = leftPulse.Find("LeftMuzzle");
                if (leftMuzzle == null)
                {
                    Debug.LogWarning("LeftMuzzle not found! Create an empty GameObject called 'LeftMuzzle' as child of 'Left_Pulse'");
                }
            }
        }

        if (rightMuzzle == null)
        {
            Transform rightPulse = transform.Find("Right_Pulse");
            if (rightPulse != null)
            {
                rightMuzzle = rightPulse.Find("RightMuzzle");
                if (rightMuzzle == null)
                {
                    Debug.LogWarning("RightMuzzle not found! Create an empty GameObject called 'RightMuzzle' as child of 'Right_Pulse'");
                }
            }
        }
    }

    private void Update()
    {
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

        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.Shake(fireCameraShakeDuration, fireCameraShake);
        }

        useLeftGun = !useLeftGun;
    }

    private void FireBullet()
    {
        if (mainCamera == null)
            return;

        Transform currentMuzzle = useLeftGun ? leftMuzzle : rightMuzzle;

        Vector3 muzzlePosition = currentMuzzle != null ? currentMuzzle.position : mainCamera.transform.position;

        Vector3 direction = mainCamera.transform.forward;
        direction = ApplySpread(direction);

        RaycastHit hit;
        Vector3 cameraOrigin = mainCamera.transform.position;

        if (Physics.Raycast(cameraOrigin, direction, out hit, range))
        {
            float distance = hit.distance;
            float damageFalloff = Mathf.Lerp(damageMax, damageMin, distance / range);

            CreateBulletTrail(muzzlePosition, hit.point);
            OnBulletHit(hit, damageFalloff);
        }
        else
        {
            Vector3 endPoint = cameraOrigin + direction * range;

            CreateBulletTrail(muzzlePosition, endPoint);
        }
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
            Debug.LogWarning("BulletTrail component not found on bulletTrailPrefab!");
            Destroy(trail);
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

            Color surfaceColor = GetSurfaceColor(hit);

            ParticleSystem ps = impact.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                var main = ps.main;
                main.startColor = new ParticleSystem.MinMaxGradient(surfaceColor);
            }

            ParticleSystem[] childParticles = impact.GetComponentsInChildren<ParticleSystem>();
            foreach (ParticleSystem childPs in childParticles)
            {
                var childMain = childPs.main;
                childMain.startColor = new ParticleSystem.MinMaxGradient(surfaceColor);
            }

            Destroy(impact, 2f);
        }

        EnemyHeadshot headshot = hit.collider.GetComponent<EnemyHeadshot>();
        if (headshot != null)
        {
            headshot.TakeDamage((int)damage);

            Transform root = transform.root;
            TracerPulseBomb pulseBomb = root.GetComponent<TracerPulseBomb>();
            if (pulseBomb != null)
            {
                pulseBomb.AddCharge(damage * 2f);
            }

            return;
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
            }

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

        if (mat.mainTexture is Texture2D texture && texture.isReadable)
        {
            Vector2 pixelUV = hit.textureCoord;
            pixelUV.x *= texture.width;
            pixelUV.y *= texture.height;

            Color textureColor = texture.GetPixel((int)pixelUV.x, (int)pixelUV.y);
            color *= textureColor;
        }

        return color;
    }

    private void OnEnemyKilled()
    {
        if (TimeManager.Instance != null)
        {
            TimeManager.Instance.SlowMotion(0.2f, 0.5f);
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

    private void PlayFireEffects()
    {
        if (useLeftGun && LeftMuzzleFlash != null)
        {
            LeftMuzzleFlash.Play();
        }
        else if (!useLeftGun && RightMuzzleFlash != null)
        {
            RightMuzzleFlash.Play();
        }

        if (fireSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(fireSound);
        }
    }

    public void ForceFullReload()
    {
        CancelInvoke(nameof(CompleteReload));
        currentAmmo = maxAmmo;
        isReloading = false;
        InvokeOnAmmoChanged(currentAmmo, maxAmmo);
    }
}