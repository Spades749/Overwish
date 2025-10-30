using UnityEngine;

public class Enemy : MonoBehaviour, IDamageable
{
    [Header("Stats")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int scoreValue = 100;
    [SerializeField] private float headshotMultiplier = 2f;

    [Header("Attack")]
    [SerializeField] private int damageToPlayer = 20;
    [SerializeField] private float attackCooldown = 1.5f;

    [Header("Loot")]
    [SerializeField] private GameObject ammoPickupPrefab;
    [SerializeField] private GameObject healthPickupPrefab;
    [SerializeField] private float dropChance = 0.3f;

    private int currentHealth;
    private bool isDead = false;
    private float nextAttackTime = 0f;

    private void Start()
    {
        currentHealth = maxHealth;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegisterEnemy();
        }
    }

    #region IDamageable Implementation

    public void TakeDamage(int damage)
    {
        TakeDamage(damage, false);
    }

    public void TakeDamage(int damage, bool isHeadshot)
    {
        if (isDead)
            return;

        int finalDamage = damage;

        if (isHeadshot)
        {
            finalDamage = Mathf.RoundToInt(damage * headshotMultiplier);
            Debug.Log($"<color=red>HEADSHOT!</color> {finalDamage} damage");
        }

        currentHealth -= finalDamage;
        Debug.Log($"{gameObject.name} took {finalDamage} damage. Health: {currentHealth}/{maxHealth}");

        if (HitmarkerManager.Instance != null)
        {
            HitmarkerManager.HitType hitType = isHeadshot ?
                HitmarkerManager.HitType.Headshot :
                HitmarkerManager.HitType.Normal;
            HitmarkerManager.Instance.ShowHitmarker(hitType);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public int GetMaxHealth()
    {
        return maxHealth;
    }

    public bool IsDead()
    {
        return isDead;
    }

    #endregion

    #region Death

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        Debug.Log($"{gameObject.name} died!");

        if (GameManager.Instance != null)
        {
            GameManager.Instance.EnemyKilled(scoreValue);
        }

        DropLoot();
        DisableComponents();
        Destroy(gameObject, 2f);
    }

    private void DisableComponents()
    {
        Collider col = GetComponent<Collider>();
        if (col != null)
            col.enabled = false;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
            rb.isKinematic = true;
    }

    private void DropLoot()
    {
        if (Random.value <= dropChance)
        {
            GameObject lootPrefab = Random.value > 0.5f ? ammoPickupPrefab : healthPickupPrefab;

            if (lootPrefab != null)
            {
                Vector3 dropPosition = transform.position + Vector3.up * 0.5f;
                Instantiate(lootPrefab, dropPosition, Quaternion.identity);
            }
        }
    }

    #endregion

    #region Attack

    private void OnCollisionEnter(Collision collision)
    {
        if (isDead)
            return;

        if (collision.gameObject.CompareTag("Player") && Time.time >= nextAttackTime)
        {
            AttackPlayer();
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    private void AttackPlayer()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.TakeDamage(damageToPlayer);
            Debug.Log($"{gameObject.name} attacked player for {damageToPlayer} damage");
        }
    }

    #endregion

    #region Gizmos

    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying)
            return;

        Vector3 position = transform.position + Vector3.up * 2f;
        float healthPercent = (float)currentHealth / maxHealth;

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(position, new Vector3(1f, 0.1f, 0.1f));

        Gizmos.color = Color.green;
        Gizmos.DrawCube(position - Vector3.right * (1f - healthPercent) * 0.5f,
                        new Vector3(healthPercent, 0.1f, 0.1f));
    }

    #endregion
}