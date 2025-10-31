using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CassidyDeadeye : HeroAbility
{
    [Header("Deadeye Settings")]
    [SerializeField] private float maxChannelTime = 6f;
    [SerializeField] private float damagePerSecond = 275f;
    [SerializeField] private float lockOnTime = 0.2f;
    [SerializeField] private float maxDamagePerTarget = 1650f;
    [SerializeField] private float damageReduction = 0.5f;

    [Header("Ultimate Charge")]
    [SerializeField] private float chargeRequired = 1650f;
    private float currentCharge = 0f;

    [Header("Targeting")]
    [SerializeField] private float targetingRange = 200f;
    [SerializeField] private float targetingFOV = 90f;
    [SerializeField] private LayerMask targetMask = -1;

    [Header("References")]
    [SerializeField] private CassidyPeacekeeper weapon;
    [SerializeField] private Camera mainCamera;

    [Header("Effects")]
    [SerializeField] private GameObject deadeyeVignette;
    [SerializeField] private AudioClip activationSound;
    [SerializeField] private AudioClip fireSound;
    [SerializeField] private AudioClip lockOnSound;

    [Header("UI")]
    [SerializeField] private GameObject deadeyeUI;

    private bool isChanneling = false;
    public float channelTimer = 0f;
    private List<DeadeyeTarget> targets = new List<DeadeyeTarget>();
    private float originalMoveSpeed = 0f;

    public float ChargeProgress => Mathf.Clamp01(currentCharge / chargeRequired);
    public bool IsCharged => currentCharge >= chargeRequired;
    public bool IsChanneling => isChanneling;
    public float ChannelTimer => channelTimer;

    [System.Serializable]
    private class DeadeyeTarget
    {
        public Transform transform;
        public IDamageable damageable;
        public float lockTimer;
        public float currentDamage;
        public bool isLocked;

        public DeadeyeTarget(Transform t, IDamageable d)
        {
            transform = t;
            damageable = d;
            lockTimer = 0f;
            currentDamage = 0f;
            isLocked = false;
        }
    }

    private void Awake()
    {
        abilityName = "Deadeye";
        cooldown = 0f;

        if (weapon == null)
            weapon = GetComponentInChildren<CassidyPeacekeeper>();

        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    public override bool CanUse()
    {
        return IsCharged && !isActive && !isChanneling;
    }

    protected override void ExecuteAbility()
    {
        StartCoroutine(ChannelDeadeye());
    }

    private IEnumerator ChannelDeadeye()
    {
        isChanneling = true;
        isActive = true;
        channelTimer = 0f;
        targets.Clear();

        SlowPlayer();

        if (deadeyeVignette != null)
            deadeyeVignette.SetActive(true);

        if (deadeyeUI != null)
            deadeyeUI.SetActive(true);

        if (activationSound != null && AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(activationSound);

        Debug.Log("<color=red>IT'S HIGH NOON!</color>");

        while (channelTimer < maxChannelTime && isChanneling)
        {
            channelTimer += Time.deltaTime;
            UpdateTargeting();

            yield return null;
        }

        if (isChanneling)
        {
            FireAtTargets();
        }

        EndDeadeye();
    }

    private void UpdateTargeting()
    {
        Collider[] potentialTargets = Physics.OverlapSphere(
            mainCamera.transform.position,
            targetingRange,
            targetMask
        );

        List<DeadeyeTarget> newTargets = new List<DeadeyeTarget>();

        foreach (Collider col in potentialTargets)
        {
            IDamageable damageable = col.GetComponent<IDamageable>();
            if (damageable == null || damageable.IsDead())
                continue;

            Vector3 directionToTarget = (col.transform.position - mainCamera.transform.position).normalized;
            float angle = Vector3.Angle(mainCamera.transform.forward, directionToTarget);

            if (angle > targetingFOV / 2f)
                continue;

            RaycastHit hit;
            if (Physics.Raycast(mainCamera.transform.position, directionToTarget,
                out hit, targetingRange))
            {
                if (hit.collider == col)
                {
                    DeadeyeTarget existingTarget = targets.Find(t => t.transform == col.transform);

                    if (existingTarget != null)
                    {
                        existingTarget.lockTimer += Time.deltaTime;

                        if (!existingTarget.isLocked && existingTarget.lockTimer >= lockOnTime)
                        {
                            existingTarget.isLocked = true;

                            if (lockOnSound != null && AudioManager.Instance != null)
                                AudioManager.Instance.PlaySFX(lockOnSound);
                        }

                        if (existingTarget.isLocked)
                        {
                            existingTarget.currentDamage += damagePerSecond * Time.deltaTime;
                            existingTarget.currentDamage = Mathf.Min(
                                existingTarget.currentDamage,
                                maxDamagePerTarget
                            );
                        }

                        newTargets.Add(existingTarget);
                    }
                    else
                    {
                        DeadeyeTarget newTarget = new DeadeyeTarget(col.transform, damageable);
                        newTargets.Add(newTarget);
                    }
                }
            }
        }

        targets = newTargets;
    }

    private void FireAtTargets()
    {
        if (targets.Count == 0)
        {
            Debug.Log("No targets locked!");
            return;
        }

        int targetsFired = 0;

        foreach (DeadeyeTarget target in targets)
        {
            if (!target.isLocked || target.damageable == null)
                continue;

            float finalDamage = target.currentDamage;

            if (targetsFired > 0)
            {
                finalDamage *= damageReduction;
            }

            target.damageable.TakeDamage((int)finalDamage);

            if (weapon != null && weapon.muzzle != null)
            {
                CreateBulletTrail(weapon.muzzle.position, target.transform.position);
            }

            Debug.Log($"Deadeye dealt {finalDamage} damage to {target.transform.name}");
            targetsFired++;
        }

        if (fireSound != null && AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(fireSound);

        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.Shake(0.3f, 0.2f);
        }

        Debug.Log($"<color=red>Deadeye fired at {targetsFired} targets!</color>");
    }

    private void CreateBulletTrail(Vector3 start, Vector3 end)
    {
        GameObject trailPrefab = weapon.bulletTrailPrefab;
        if (trailPrefab == null)
            return;

        GameObject trail = Instantiate(trailPrefab);
        BulletTrail bulletTrail = trail.GetComponent<BulletTrail>();

        if (bulletTrail != null)
        {
            bulletTrail.Initialize(start, end);
        }
    }

    public void CancelDeadeye()
    {
        if (isChanneling)
        {
            isChanneling = false;
            Debug.Log("Deadeye cancelled!");
        }
    }

    private void EndDeadeye()
    {
        isChanneling = false;
        isActive = false;
        currentCharge = 0f;
        targets.Clear();

        RestorePlayerSpeed();

        if (deadeyeVignette != null)
            deadeyeVignette.SetActive(false);

        if (deadeyeUI != null)
            deadeyeUI.SetActive(false);

        Debug.Log("Deadeye ended!");
    }

    private void SlowPlayer()
    {
        CassidyController controller = GetComponent<CassidyController>();
        if (controller != null)
        {
            originalMoveSpeed = controller.GetMoveSpeed();
            controller.SetMoveSpeed(originalMoveSpeed * 0.3f);
        }
    }

    private void RestorePlayerSpeed()
    {
        CassidyController controller = GetComponent<CassidyController>();
        if (controller != null)
        {
            controller.SetMoveSpeed(originalMoveSpeed);
        }
    }

    public void AddCharge(float amount)
    {
        float oldCharge = currentCharge;
        currentCharge = Mathf.Min(currentCharge + amount, chargeRequired);

        if (oldCharge < chargeRequired && currentCharge >= chargeRequired)
        {
            Debug.Log("<color=red>Deadeye ready! It's High Noon!</color>");
        }
    }

    protected override void StartCooldown()
    {
    }

    public List<Transform> GetCurrentTargets()
    {
        List<Transform> result = new List<Transform>();
        foreach (var target in targets)
        {
            if (target.isLocked)
                result.Add(target.transform);
        }
        return result;
    }
}