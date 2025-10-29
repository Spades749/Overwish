using UnityEngine;
using System;

public abstract class HeroAbility : MonoBehaviour
{
    [Header("Ability Settings")]
    [SerializeField] protected string abilityName;
    [SerializeField] protected float cooldown;
    [SerializeField] protected KeyCode hotkey;

    protected float cooldownTimer = 0f;
    protected bool isActive = false;

    public string AbilityName => abilityName;
    public float Cooldown => cooldown;
    public float CooldownRemaining => Mathf.Max(0, cooldownTimer);
    public bool IsOnCooldown => cooldownTimer > 0;
    public bool IsActive => isActive;
    public float CooldownPercent => cooldown > 0 ? Mathf.Clamp01(cooldownTimer / cooldown) : 0f;

    public event Action<HeroAbility> OnAbilityUsed;
    public event Action<HeroAbility> OnAbilityCooldownComplete;

    protected virtual void Update()
    {
        UpdateCooldown();
    }

    private void UpdateCooldown()
    {
        if (cooldownTimer > 0)
        {
            cooldownTimer -= Time.deltaTime;

            if (cooldownTimer <= 0)
            {
                cooldownTimer = 0;
                OnCooldownComplete();
            }
        }
    }

    public virtual bool CanUse()
    {
        return !IsOnCooldown && !isActive;
    }

    public virtual void Use()
    {
        if (!CanUse())
            return;

        ExecuteAbility();
        StartCooldown();
        OnAbilityUsed?.Invoke(this);
    }

    protected abstract void ExecuteAbility();

    protected virtual void StartCooldown()
    {
        cooldownTimer = cooldown;
    }

    protected virtual void OnCooldownComplete()
    {
        OnAbilityCooldownComplete?.Invoke(this);
    }

    public virtual void ForceStopAbility()
    {
        isActive = false;
    }
}