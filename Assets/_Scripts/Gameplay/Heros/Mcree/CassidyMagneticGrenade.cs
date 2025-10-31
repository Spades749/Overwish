using UnityEngine;

public class CassidyMagneticGrenade : HeroAbility
{
    [Header("Grenade Settings")]
    [SerializeField] private float throwForce = 15f;
    [SerializeField] private float directDamage = 131f;
    [SerializeField] private float hinderDuration = 0.65f;
    [SerializeField] private float magneticRadius = 1.5f;

    [Header("Prefabs")]
    [SerializeField] private GameObject grenadePrefab;

    [Header("Effects")]
    [SerializeField] private GameObject explosionEffectPrefab;
    [SerializeField] private AudioClip throwSound;
    [SerializeField] private AudioClip explosionSound;

    public float CooldownProgress => IsOnCooldown ? (1f - CooldownPercent) : 1f;

    private void Awake()
    {
        abilityName = "Magnetic Grenade";
        cooldown = 10f;
    }

    public override bool CanUse()
    {
        return base.CanUse() && !isActive;
    }

    protected override void ExecuteAbility()
    {
        ThrowGrenade();
    }

    private void ThrowGrenade()
    {
        if (grenadePrefab == null)
        {
            Debug.LogError("Magnetic Grenade prefab not assigned!");
            return;
        }

        Camera mainCam = Camera.main;
        if (mainCam == null)
        {
            Debug.LogError("Main Camera not found!");
            return;
        }

        Vector3 throwPosition = mainCam.transform.position + mainCam.transform.forward * 1f;
        GameObject grenade = Instantiate(grenadePrefab, throwPosition, Quaternion.identity);

        Rigidbody rb = grenade.GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = grenade.AddComponent<Rigidbody>();
            rb.mass = 0.2f;
            rb.linearDamping = 0.5f;
        }

        Vector3 throwDirection = mainCam.transform.forward;
        rb.AddForce(throwDirection * throwForce, ForceMode.Impulse);

        if (grenade.GetComponent<Collider>() == null)
        {
            SphereCollider col = grenade.AddComponent<SphereCollider>();
            col.radius = 0.15f;
        }

        MagneticGrenadeProjectile projectile = grenade.GetComponent<MagneticGrenadeProjectile>();
        if (projectile == null)
        {
            projectile = grenade.AddComponent<MagneticGrenadeProjectile>();
        }

        projectile.Initialize(directDamage, hinderDuration, magneticRadius,
                             explosionEffectPrefab, explosionSound);

        if (throwSound != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(throwSound);
        }

        Debug.Log("Magnetic Grenade thrown!");
    }
}

public class MagneticGrenadeProjectile : MonoBehaviour
{
    private float damage;
    private float hinderDuration;
    private float magneticRadius;
    private GameObject explosionEffectPrefab;
    private AudioClip explosionSound;

    private bool hasDetonated = false;
    private bool isStuckToEnemy = false;
    private Transform stuckTarget;
    private Vector3 stuckLocalPosition;
    private Quaternion stuckLocalRotation;
    private float stuckTimer = 0f;
    private const float stuckDetonationTime = 1f;

    public void Initialize(float dmg, float hinder, float radius,
                          GameObject effectPrefab, AudioClip explSound)
    {
        damage = dmg;
        hinderDuration = hinder;
        magneticRadius = radius;
        explosionEffectPrefab = effectPrefab;
        explosionSound = explSound;
    }

    private void Update()
    {
        if (isStuckToEnemy)
        {
            stuckTimer += Time.deltaTime;

            if (stuckTarget != null)
            {
                transform.position = stuckTarget.TransformPoint(stuckLocalPosition);
                transform.rotation = stuckTarget.rotation * stuckLocalRotation;
            }

            if (stuckTimer >= stuckDetonationTime)
            {
                Detonate();
            }
        }
        else
        {
            SeekNearbyEnemies();
        }
    }

    private void SeekNearbyEnemies()
    {
        Collider[] nearbyColliders = Physics.OverlapSphere(transform.position, magneticRadius);

        foreach (Collider col in nearbyColliders)
        {
            if (col.CompareTag("Enemy") || col.GetComponent<IDamageable>() != null)
            {
                StickToEnemy(col.transform);
                break;
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasDetonated)
            return;

        if (collision.collider.CompareTag("Enemy") ||
            collision.collider.GetComponent<IDamageable>() != null)
        {
            StickToEnemy(collision.transform);
        }
        else
        {
            Detonate();
        }
    }

    private void StickToEnemy(Transform target)
    {
        if (isStuckToEnemy || hasDetonated)
            return;

        isStuckToEnemy = true;
        stuckTarget = target;
        stuckTimer = 0f;

        stuckLocalPosition = target.InverseTransformPoint(transform.position);
        stuckLocalRotation = Quaternion.Inverse(target.rotation) * transform.rotation;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        Debug.Log($"<color=yellow>Magnetic Grenade STUCK to {target.name}!</color>");

        if (HitmarkerManager.Instance != null)
        {
            HitmarkerManager.Instance.ShowStuckNotification();
        }
    }

    private void Detonate()
    {
        if (hasDetonated)
            return;

        hasDetonated = true;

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
            CameraShake.Instance.Shake(0.2f, 0.15f);
        }

        if (isStuckToEnemy && stuckTarget != null)
        {
            IDamageable damageable = stuckTarget.GetComponent<IDamageable>();
            if (damageable != null)
            {
                damageable.TakeDamage((int)damage);
                Debug.Log($"Magnetic Grenade dealt {damage} damage to {stuckTarget.name}");

                ApplyHinder(stuckTarget);
            }
        }

        Debug.Log("Magnetic Grenade exploded!");
        Destroy(gameObject);
    }

    private void ApplyHinder(Transform target)
    {
        HinderEffect hinderEffect = target.GetComponent<HinderEffect>();
        if (hinderEffect == null)
        {
            hinderEffect = target.gameObject.AddComponent<HinderEffect>();
        }

        hinderEffect.ApplyHinder(hinderDuration);
        Debug.Log($"Applied hinder to {target.name} for {hinderDuration}s");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, magneticRadius);
    }
}

public class HinderEffect : MonoBehaviour
{
    private float hinderTimer = 0f;
    private bool isHindered = false;
    private float originalSpeed = 0f;

    public bool IsHindered => isHindered;

    public void ApplyHinder(float duration)
    {
        hinderTimer = duration;
        isHindered = true;

        var characterController = GetComponent<CharacterController>();
        if (characterController != null)
        {
        }

        Debug.Log($"<color=purple>HINDERED for {duration}s!</color>");
    }

    private void Update()
    {
        if (isHindered)
        {
            hinderTimer -= Time.deltaTime;

            if (hinderTimer <= 0f)
            {
                RemoveHinder();
            }
        }
    }

    private void RemoveHinder()
    {
        isHindered = false;
        hinderTimer = 0f;

        Debug.Log("Hinder effect removed");
    }
}