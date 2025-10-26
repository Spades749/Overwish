using UnityEngine;

public interface IDamageable
{
    void TakeDamage(int damage);
    int GetCurrentHealth();
    int GetMaxHealth();
    bool IsDead();
}