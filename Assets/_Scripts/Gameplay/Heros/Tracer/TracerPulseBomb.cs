using UnityEngine;

public class TracerPulseBomb : HeroAbility
{
    [Header("Pulse Bomb Settings")]
    [SerializeField] private float throwForce = 10f;
    [SerializeField] private float explosionDelay = 1f;
    [SerializeField] private float explosionRadius = 5f;
    [SerializeField] private float maxDamage = 300f;
    [SerializeField] private float minDamage = 50f;
    [SerializeField] private AnimationCurve damageFalloff = AnimationCurve.Linear(0, 1, 1, 0);

    [Header("Prefabs")]
    [SerializeField] private GameObject pulseBombPrefab;

    [Header("Effects")]
    [SerializeField] private GameObject explosionEffectPrefab;
    [SerializeField] private AudioClip explosionSound;
    [SerializeField] private AudioClip stickSound;

    [Header("Ultimate Charge")]
    [SerializeField] private float chargeRequired = 100f;
    private float currentCharge = 0f;

    public float ChargeProgress => Mathf.Clamp01(currentCharge / chargeRequired);
    public bool IsCharged => currentCharge >= chargeRequired;

    private void Awake()
    {
        abilityName = "Pulse Bomb";
        cooldown = 0f;
    }

    public override bool CanUse()
    {
        return IsCharged && !isActive;
    }

    protected override void ExecuteAbility()
    {
        ThrowPulseBomb();
        currentCharge = 0f;
    }

    private void ThrowPulseBomb()
    {
        if (pulseBombPrefab == null)
        {
            Debug.LogError("Pulse Bomb prefab not assigned!");
            return;
        }

        Camera mainCam = Camera.main;
        if (mainCam == null)
        {
            Debug.LogError("Main Camera not found!");
            return;
        }

        Vector3 throwPosition = mainCam.transform.position + mainCam.transform.forward * 0.5f;
        GameObject bomb = Instantiate(pulseBombPrefab, throwPosition, Quaternion.identity);

        Rigidbody rb = bomb.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(mainCam.transform.forward * throwForce, ForceMode.Impulse);
        }
        else
        {
            rb = bomb.AddComponent<Rigidbody>();
            rb.mass = 0.1f;
            rb.AddForce(mainCam.transform.forward * throwForce, ForceMode.Impulse);
        }

        if (bomb.GetComponent<Collider>() == null)
        {
            SphereCollider col = bomb.AddComponent<SphereCollider>();
            col.radius = 0.1f;
        }

        PulseBombProjectile projectile = bomb.GetComponent<PulseBombProjectile>();
        if (projectile == null)
        {
            projectile = bomb.AddComponent<PulseBombProjectile>();
        }

        projectile.Initialize(explosionDelay, explosionRadius, maxDamage, minDamage, damageFalloff,
                             explosionEffectPrefab, explosionSound, stickSound);

        Debug.Log("Pulse Bomb thrown!");
    }

    public void AddCharge(float amount)
    {
        float oldCharge = currentCharge;
        currentCharge = Mathf.Min(currentCharge + amount, chargeRequired);

        if (oldCharge < chargeRequired && currentCharge >= chargeRequired)
        {
            Debug.Log("Pulse Bomb ready! Press Q to throw!");
        }
    }

    protected override void StartCooldown()
    {
    }
}

public class PulseBombProjectile : MonoBehaviour
{
    private float explosionDelay;
    private float explosionRadius;
    private float maxDamage;
    private float minDamage;
    private AnimationCurve damageFalloff;
    private GameObject explosionEffectPrefab;
    private AudioClip explosionSound;
    private AudioClip stickSound;

    private bool hasStuck = false;
    private Transform stuckTarget;
    private Vector3 stuckLocalPosition;
    private Quaternion stuckLocalRotation;
    private float explosionTimer;

    public void Initialize(float delay, float radius, float maxDmg, float minDmg,
                          AnimationCurve falloff, GameObject effectPrefab, AudioClip explSound, AudioClip stkSound)
    {
        explosionDelay = delay;
        explosionRadius = radius;
        maxDamage = maxDmg;
        minDamage = minDmg;
        damageFalloff = falloff;
        explosionEffectPrefab = effectPrefab;
        explosionSound = explSound;
        stickSound = stkSound;
        explosionTimer = explosionDelay;
    }

    private void Update()
    {
        if (hasStuck)
        {
            explosionTimer -= Time.deltaTime;

            if (stuckTarget != null)
            {
                transform.position = stuckTarget.TransformPoint(stuckLocalPosition);
                transform.rotation = stuckTarget.rotation * stuckLocalRotation;
            }

            if (explosionTimer <= 0)
            {
                Explode();
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasStuck)
            return;

        StickTo(collision.transform, collision.contacts[0].point);
    }

    private void StickTo(Transform target, Vector3 hitPoint)
    {
        hasStuck = true;
        stuckTarget = target;

        stuckLocalPosition = target.InverseTransformPoint(transform.position);
        stuckLocalRotation = Quaternion.Inverse(target.rotation) * transform.rotation;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        if (stickSound != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(stickSound);
        }

        bool isEnemy = target.GetComponent<IDamageable>() != null || target.CompareTag("Enemy");
        string targetType = isEnemy ? "ENEMY" : "surface";

        Debug.Log($"<color=orange>STUCK to {targetType}!</color>");

        if (HitmarkerManager.Instance != null)
        {
            HitmarkerManager.Instance.ShowStuckNotification();
        }
    }

    private void Explode()
    {
        if (explosionEffectPrefab != null)
        {
            Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
        }

        if (explosionSound != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(explosionSound);
        }

        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.Shake(0.3f, 0.3f);
        }

        Collider[] hitColliders = Physics.OverlapSphere(transform.position, explosionRadius);
        foreach (Collider hit in hitColliders)
        {
            float distance = Vector3.Distance(transform.position, hit.transform.position);
            float damagePercent = damageFalloff.Evaluate(distance / explosionRadius);
            float damage = Mathf.Lerp(maxDamage, minDamage, 1f - damagePercent);

            IDamageable damageable = hit.GetComponent<IDamageable>();
            if (damageable != null)
            {
                damageable.TakeDamage((int)damage);
                Debug.Log($"Pulse Bomb dealt {damage} damage to {hit.name}");
            }

            Rigidbody rb = hit.GetComponent<Rigidbody>();
            if (rb != null && !rb.isKinematic)
            {
                Vector3 direction = (hit.transform.position - transform.position).normalized;
                rb.AddForce(direction * damage * 0.5f, ForceMode.Impulse);
            }
        }

        Debug.Log($"Pulse Bomb exploded! Radius: {explosionRadius}");
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}