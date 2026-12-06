
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(EnemyController))]
[RequireComponent(typeof(EnemyMovement))]
public class RangedAI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform projectileSpawnPoint;
    [SerializeField] private EnemyProjectile projectilePrefab;
    [SerializeField] private GroundSpell groundSpellPrefab;

    [Header("General")]
    [SerializeField] private float attackRange = 12f;
    [SerializeField] private float attackRecoveryDuration = 1f;

    [Header("Projectile Attack")]
    [SerializeField] private float projectileCooldown = 2f;
    [SerializeField] private float projectileSpeed = 12f;
    [SerializeField] private float projectileDamage = 0.5f;
    [SerializeField] private float projectileLifetime = 4f;
    [SerializeField] private float maxPredictionTime = 0.8f;
    [SerializeField] private float targetAimHeight = 0.5f;

    [Header("Ground Spell")]
    [SerializeField] private float groundSpellCooldown = 10f;
    [SerializeField] private float trackingDuration = 0.8f;
    [SerializeField] private float castDuration = 1f;
    [SerializeField] private float areaRadius = 2f;
    [SerializeField] private float areaDamage = 1.5f;

    private EnemyController enemyController;
    private EnemyMovement enemyMovement;
    private EnemyAnimationController animationController;

    private float nextProjectileTime;
    private float nextGroundSpellTime;
    private float nextAttackTime;

    private bool isAttacking;

    private void Awake()
    {
        enemyController = GetComponent<EnemyController>();
        enemyMovement = GetComponent<EnemyMovement>();
        animationController = GetComponent<EnemyAnimationController>();
    }

    private void Update()
    {
        if (isAttacking || Time.time < nextAttackTime)
            return;

        if (enemyMovement.DistanceToTarget >
            enemyMovement.StoppingDistance + 0.1f)
        {
            return;
        }

        Transform target = enemyController.Target;

        if (target == null)
            return;

        if (enemyMovement.DistanceToTarget > attackRange)
            return;

        // Le sort de zone est prioritaire lorsqu'il est disponible.
        if (Time.time >= nextGroundSpellTime &&
            groundSpellPrefab != null)
        {
            StartCoroutine(GroundSpellRoutine(target));
            return;
        }

        // Sinon, attaque normale avec projectile.
        if (Time.time >= nextProjectileTime)
        {
            FireProjectile(target);
        }
    }

    // --------------------------------------------------
    // PROJECTILE
    // --------------------------------------------------

    private void FireProjectile(Transform target)
    {
        if (projectilePrefab == null ||
            projectileSpawnPoint == null)
        {
            Debug.LogWarning(
                $"{name}: Projectile prefab or spawn point missing."
            );
            return;
        }

        nextProjectileTime = Time.time + projectileCooldown;
        nextAttackTime = Time.time + attackRecoveryDuration;

        if (animationController != null)
            animationController.PlayProjectile();

        Vector3 predictedPosition =
            GetPredictedTargetPosition(target);

        Vector3 direction =
            (predictedPosition - projectileSpawnPoint.position).normalized;

        EnemyProjectile projectile = Instantiate(
            projectilePrefab,
            projectileSpawnPoint.position,
            Quaternion.LookRotation(direction)
        );

        projectile.Initialize(
            transform,
            direction,
            projectileSpeed,
            projectileDamage,
            projectileLifetime
        );
    }

    private Vector3 GetPredictedTargetPosition(Transform target)
    {
        Vector3 targetPosition =
            target.position + Vector3.up * targetAimHeight;

        Rigidbody targetRb =
            target.GetComponentInParent<Rigidbody>();

        if (targetRb == null)
            return targetPosition;

        Vector3 targetVelocity = targetRb.linearVelocity;
        targetVelocity.y = 0f;

        float distance =
            Vector3.Distance(projectileSpawnPoint.position, targetPosition);

        float estimatedTravelTime =
            distance / Mathf.Max(0.01f, projectileSpeed);

        float predictionTime =
            Mathf.Min(estimatedTravelTime, maxPredictionTime);

        return targetPosition + targetVelocity * predictionTime;
    }

    // --------------------------------------------------
    // GROUND SPELL
    // --------------------------------------------------

    private IEnumerator GroundSpellRoutine(Transform target)
    {
        isAttacking = true;

        nextGroundSpellTime =
            Time.time + groundSpellCooldown;

        if (animationController != null)
        {
            animationController.SetCasting(true);
            animationController.PlayCasting();
        }

        // Immobilisation volontaire pendant toute la séquence.
        enemyMovement.SetMovementLocked(true);

        GroundSpell spell = Instantiate(
            groundSpellPrefab,
            target.position,
            Quaternion.identity
        );

        yield return StartCoroutine(
            spell.Execute(
                target,
                transform,
                trackingDuration,
                castDuration,
                areaRadius,
                areaDamage
            )
        );

        if (animationController != null)
            animationController.SetCasting(false);

        enemyMovement.SetMovementLocked(false);

        isAttacking = false;

        // Le délai commun commence après la fin du sort.
        nextAttackTime = Time.time + attackRecoveryDuration;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
