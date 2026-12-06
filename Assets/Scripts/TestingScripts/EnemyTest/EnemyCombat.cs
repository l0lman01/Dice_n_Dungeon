
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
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

    // Attaque classique : utilise les dégâts définis dans l'Inspector.
    public void TryAttack(Transform target)
    {
        TryAttack(target, attackDamage);
    }

    // Attaque avec une valeur de dégâts personnalisée.
    public void TryAttack(Transform target, float damage)
    {
        if (!IsTargetInRange(target))
            return;

        if (damage <= 0f)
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

        targetHealth.TakeDamage(damage);

        Debug.Log($"{name} deals {damage} damage to {target.name}!");
    }
}
