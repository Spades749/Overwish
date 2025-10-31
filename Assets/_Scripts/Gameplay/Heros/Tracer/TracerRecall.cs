using UnityEngine;
using UnityEngine.InputSystem;

public class TracerRecall : HeroAbility
{
    [Header("Recall Settings")]
    [SerializeField] private float recallDuration = 0.5f;

    [Header("References")]
    [SerializeField] private RecallSystem recallSystem;
    [SerializeField] private TracerController tracerController;
    [SerializeField] private RecallVisualEffect visualEffect;
    [SerializeField] private TracerPulsePistols weapon;

    [Header("Effects")]
    [SerializeField] private ParticleSystem recallEffect;
    [SerializeField] private AudioClip recallSound;

    private bool isRecalling = false;
    public float CooldownProgress => IsOnCooldown ? (1f - CooldownPercent) : 1f;

    private void Awake()
    {
        abilityName = "Recall";
        cooldown = 12f;

        if (recallSystem == null)
            recallSystem = GetComponent<RecallSystem>();

        if (tracerController == null)
            tracerController = GetComponent<TracerController>();

        if (visualEffect == null)
            visualEffect = FindObjectOfType<RecallVisualEffect>();

        if (weapon == null)
            weapon = GetComponentInChildren<TracerPulsePistols>();
    }

    public override bool CanUse()
    {
        return base.CanUse() && recallSystem != null && recallSystem.HasSnapshots;
    }

    protected override void ExecuteAbility()
    {
        if (isRecalling)
            return;

        StartCoroutine(PerformRecall());
    }

    private System.Collections.IEnumerator PerformRecall()
    {
        isRecalling = true;
        isActive = true;

        if (visualEffect != null)
        {
            visualEffect.PlayRecallEffect();
        }

        PlayRecallEffect();

        yield return new WaitForSeconds(0.15f);

        if (recallSystem != null)
        {
            recallSystem.PerformRecall();
        }

        yield return new WaitForSeconds(0.35f);

        ReloadWeaponCompletely();

        isRecalling = false;
        isActive = false;

        Debug.Log("Recall complete!");
    }

    private void ReloadWeaponCompletely()
    {
        if (weapon != null)
        {
            weapon.ForceFullReload();
            Debug.Log("Tracer reloaded to full ammo (40) after Recall!");
        }
    }

    private void PlayRecallEffect()
    {
        if (recallEffect != null)
        {
            recallEffect.Play();
        }

        if (recallSound != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(recallSound);
        }
    }

    public override void ForceStopAbility()
    {
        base.ForceStopAbility();
        isRecalling = false;
    }
}