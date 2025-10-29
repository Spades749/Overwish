using System;
using UnityEngine;

public class HeroAbilitySystem : MonoBehaviour
{
    [Header("Hero Info")]
    [SerializeField] private string heroName;
    [SerializeField] private int maxHealth = 150;

    [Header("Abilities")]
    [SerializeField] private HeroAbility ability1;
    [SerializeField] private HeroAbility ability2;
    [SerializeField] private HeroAbility ultimate;

    [Header("Weapon")]
    [SerializeField] private HeroWeapon weapon;

    private int currentHealth;

    public string HeroName => heroName;
    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    public HeroAbility Ability1 => ability1;
    public HeroAbility Ability2 => ability2;
    public HeroAbility Ultimate => ultimate;
    public HeroWeapon Weapon => weapon;

    public event Action<int, int> OnHealthChanged;
    public event Action OnDeath;

    private void Start()
    {
        currentHealth = maxHealth;
        InitializeAbilities();
    }

    private void InitializeAbilities()
    {
        if (ability1 != null)
            ability1.OnAbilityUsed += OnAbilityUsedHandler;

        if (ability2 != null)
            ability2.OnAbilityUsed += OnAbilityUsedHandler;

        if (ultimate != null)
            ultimate.OnAbilityUsed += OnAbilityUsedHandler;
    }

    private void OnAbilityUsedHandler(HeroAbility ability)
    {
        Debug.Log($"{heroName} used {ability.AbilityName}");
    }

    #region Health Management

    public void TakeDamage(int damage)
    {
        currentHealth = Mathf.Max(0, currentHealth - damage);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void SetHealth(int health)
    {
        currentHealth = Mathf.Clamp(health, 0, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void Die()
    {
        Debug.Log($"{heroName} died!");
        OnDeath?.Invoke();
    }

    #endregion

    #region Ability Execution

    public void UseAbility1()
    {
        if (ability1 != null)
            ability1.Use();
    }

    public void UseAbility2()
    {
        if (ability2 != null)
            ability2.Use();
    }

    public void UseUltimate()
    {
        if (ultimate != null)
            ultimate.Use();
    }

    #endregion
}