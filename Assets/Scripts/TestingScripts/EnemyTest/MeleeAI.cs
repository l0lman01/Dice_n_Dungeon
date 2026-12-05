
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(EnemyController))]
[RequireComponent(typeof(EnemyMovement))]
[RequireComponent(typeof(EnemyCombat))]
public class MeleeAI : MonoBehaviour
{
    [Header("Attack")]
    [SerializeField] private float attackWindup = 0.3f;

    private EnemyController enemyController;
    private EnemyMovement enemyMovement;
    private EnemyCombat enemyCombat;

    private float nextAttackTime;
    private bool isAttacking;

    private void Awake()
    {
        enemyController = GetComponent<EnemyController>();
        enemyMovement = GetComponent<EnemyMovement>();
        enemyCombat = GetComponent<EnemyCombat>();
    }

    private void Update()
    {
        if (isAttacking || enemyMovement.IsBeingKnockedBack)
            return;

        Transform target = enemyController.Target;

        if (target == null)
            return;

        if (Time.time < nextAttackTime)
            return;

        if (!enemyCombat.IsTargetInRange(target))
            return;

        StartCoroutine(AttackRoutine(target));
    }

    private IEnumerator AttackRoutine(Transform target)
    {
        isAttacking = true;

        nextAttackTime = Time.time + enemyCombat.AttackCooldown;

        Debug.Log($"{name} prepares an attack!");

        yield return new WaitForSeconds(attackWindup);

        if (target != null &&
            !enemyMovement.IsBeingKnockedBack)
        {
            enemyCombat.TryAttack(target);
        }

        isAttacking = false;
    }
}
