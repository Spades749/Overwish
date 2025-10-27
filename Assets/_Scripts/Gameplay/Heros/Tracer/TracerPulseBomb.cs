using UnityEngine;
using UnityEngine.InputSystem;

public class TracerPulseBomb : HeroAbility
{
    [Header("Pulse Bomb Settings")]
    [SerializeField] private float throwForce = 15f;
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

    [Header("Ultimate Charge")]
    [SerializeField] private float chargeRequired = 100f;
    private float currentCharge = 0f;

    // Properties pour le HUD
    public float ChargeProgress => Mathf.Clamp01(currentCharge / chargeRequired);
    public bool IsCharged => currentCharge >= chargeRequired;

    private void Awake()
    {
        abilityName = "Pulse Bomb";
        cooldown = 0f;
    }

    public override bool CanUse()
    {
        Debug.Log($"Pulse Bomb CanUse() called - IsCharged: {IsCharged}, isActive: {isActive}, currentCharge: {currentCharge}/{chargeRequired}");

        bool canUse = IsCharged && !isActive;

        if (!canUse)
        {
            if (!IsCharged)
            {
                Debug.LogWarning($"Pulse Bomb not charged! {currentCharge}/{chargeRequired} ({ChargeProgress * 100f}%)");
            }
            if (isActive)
            {
                Debug.LogWarning("Pulse Bomb already active!");
            }
        }

        return canUse;
    }

    protected override void ExecuteAbility()
    {
        Debug.Log("Pulse Bomb ExecuteAbility called!");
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
            Debug.LogWarning("Pulse Bomb prefab missing Rigidbody!");
        }

        PulseBombProjectile projectile = bomb.GetComponent<PulseBombProjectile>();
        if (projectile == null)
        {
            projectile = bomb.AddComponent<PulseBombProjectile>();
        }

        projectile.Initialize(explosionDelay, explosionRadius, maxDamage, minDamage, damageFalloff,
                             explosionEffectPrefab, explosionSound);

        Debug.Log("Pulse Bomb thrown successfully!");
    }

    public void AddCharge(float amount)
    {
        float oldCharge = currentCharge;
        currentCharge = Mathf.Min(currentCharge + amount, chargeRequired);

        // Log seulement quand on atteint 100%
        if (oldCharge < chargeRequired && currentCharge >= chargeRequired)
        {
            Debug.Log("Pulse Bomb ready! Press Q to throw!");
        }
    }

    protected override void StartCooldown()
    {
        // Pas de cooldown pour l'ultimate, système de charge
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

    private bool hasStuck = false;
    private Transform stuckTarget;
    private Vector3 stuckOffset;
    private float explosionTimer;

    public void Initialize(float delay, float radius, float maxDmg, float minDmg,
                          AnimationCurve falloff, GameObject effectPrefab, AudioClip sound)
    {
        explosionDelay = delay;
        explosionRadius = radius;
        maxDamage = maxDmg;
        minDamage = minDmg;
        damageFalloff = falloff;
        explosionEffectPrefab = effectPrefab;
        explosionSound = sound;
        explosionTimer = explosionDelay;
    }

    private void Update()
    {
        if (hasStuck)
        {
            explosionTimer -= Time.deltaTime;

            if (stuckTarget != null)
            {
                transform.position = stuckTarget.position + stuckTarget.TransformDirection(stuckOffset);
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
        stuckOffset = target.InverseTransformDirection(hitPoint - target.position);

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.linearVelocity = Vector3.zero;
        }

        Debug.Log($"Pulse Bomb stuck to {target.name}!");
    }

    private void Explode()
    {
        if (explosionEffectPrefab != null)
        {
            Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
        }

        if (explosionSound != null)
        {
            AudioSource.PlayClipAtPoint(explosionSound, transform.position);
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
            }

            Rigidbody rb = hit.GetComponent<Rigidbody>();
            if (rb != null)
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