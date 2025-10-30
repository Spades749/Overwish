using UnityEngine;

public class EnemyHeadshot : MonoBehaviour
{
    private Enemy parentEnemy;

    private void Awake()
    {
        parentEnemy = GetComponentInParent<Enemy>();

        if (parentEnemy == null)
        {
            Debug.LogError($"EnemyHeadshot on {gameObject.name} couldn't find Enemy component in parent!");
        }
    }

    public void TakeDamage(int damage)
    {
        if (parentEnemy != null)
        {
            parentEnemy.TakeDamage(damage, true); // isHeadshot = true
        }
    }
}