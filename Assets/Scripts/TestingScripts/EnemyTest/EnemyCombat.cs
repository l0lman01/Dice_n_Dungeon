
using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    [Header("Attack")]
    [SerializeField] private float attackDamage = 1f;
    [SerializeField] private float attackRange = 1.8f;
    [SerializeField] private float attackCooldown = 1.5f;

    public float AttackRange => attackRange;
    public float AttackCooldown => attackCooldown;

    public bool IsTargetInRange(Transform target)
    {
        if (target == null)
            return false;

        Vector3 difference = target.position - transform.position;
        difference.y = 0f;

        return difference.magnitude <= attackRange;
    }

    public void TryAttack(Transform target)
    {
        if (!IsTargetInRange(target))
            return;

        CharacterHealth targetHealth =
            target.GetComponentInParent<CharacterHealth>();

        if (targetHealth == null)
        {
            Debug.LogWarning(
                $"{name}: No CharacterHealth found on target."
            );
            return;
        }

        targetHealth.TakeDamage(attackDamage);

        Debug.Log($"{name} deals {attackDamage} damage to {target.name}!");
    }
}
