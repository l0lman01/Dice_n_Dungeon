
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(EnemyController))]
[RequireComponent(typeof(EnemyMovement))]
[RequireComponent(typeof(EnemyCombat))]
public class SpecialAI : MonoBehaviour
{
    private enum AIState
    {
        Roaming,
        PreparingDash,
        Dashing,
        Retreating,
        Recovering
    }

    [Header("References")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private EnemyController enemyController;
    [SerializeField] private EnemyMovement enemyMovement;
    [SerializeField] private EnemyCombat enemyCombat;
    [SerializeField] private SpecialEnemyVisuals visuals;

    [Header("Roaming")]
    [SerializeField] private float roamingDistance = 4f;
    [SerializeField] private float roamingSpeed = 2.5f;
    [SerializeField] private float roamingDurationMin = 1.5f;
    [SerializeField] private float roamingDurationMax = 3f;
    [SerializeField] private float distanceCorrectionStrength = 1.5f;

    [Header("Dash Preparation")]
    [SerializeField] private float preparationDuration = 0.35f;

    [Header("Dash Attack")]
    [SerializeField] private float dashSpeed = 12f;
    [SerializeField] private float dashDuration = 0.4f;
    [SerializeField] private float dashDamage = 1f;

    [Header("Retreat")]
    [SerializeField] private float retreatSpeed = 9f;
    [SerializeField] private float retreatDuration = 0.45f;

    [Header("Recovery")]
    [SerializeField] private float recoveryDuration = 1f;

    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 720f;

    private AIState currentState;
    private float stateTimer;

    private float roamingDuration;
    private int orbitDirection = 1;

    private Vector3 dashDirection;
    private Vector3 retreatDirection;

    private bool hasDealtDamage;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        if (enemyController == null)
            enemyController = GetComponent<EnemyController>();

        if (enemyMovement == null)
            enemyMovement = GetComponent<EnemyMovement>();

        if (enemyCombat == null)
            enemyCombat = GetComponent<EnemyCombat>();

        // SpecialAI prend entièrement le contrôle du déplacement.
        enemyMovement.SetMovementLocked(true);
    }

    private void Start()
    {
        EnterRoaming();
    }

    private void Update()
    {
        if (enemyMovement.IsBeingKnockedBack)
            return;

        stateTimer += Time.deltaTime;

        switch (currentState)
        {
            case AIState.Roaming:
                if (stateTimer >= roamingDuration)
                    EnterPreparingDash();
                break;

            case AIState.PreparingDash:
                if (stateTimer >= preparationDuration)
                    EnterDashing();
                break;

            case AIState.Dashing:
                if (stateTimer >= dashDuration)
                    EnterRetreating();
                break;

            case AIState.Retreating:
                if (stateTimer >= retreatDuration)
                    EnterRecovering();
                break;

            case AIState.Recovering:
                if (stateTimer >= recoveryDuration)
                    EnterRoaming();
                break;
        }
    }

    private void FixedUpdate()
    {
        Transform target = enemyController.Target;

        if (target == null || enemyMovement.IsBeingKnockedBack)
            return;

        switch (currentState)
        {
            case AIState.Roaming:
                MoveAroundTarget(target);
                break;

            case AIState.PreparingDash:
                FaceDirection(GetDirectionToTarget(target));
                break;

            case AIState.Dashing:
                MoveInDirection(dashDirection, dashSpeed);
                TryDealDamage(target);
                break;

            case AIState.Retreating:
                MoveInDirection(retreatDirection, retreatSpeed);
                FaceDirection(retreatDirection);
                break;

            case AIState.Recovering:
                FaceDirection(GetDirectionToTarget(target));
                break;
        }
    }

    // --------------------------------------------------
    // STATE TRANSITIONS
    // --------------------------------------------------

    private void EnterRoaming()
    {
        currentState = AIState.Roaming;
        stateTimer = 0f;

        roamingDuration = Random.Range(
            roamingDurationMin,
            roamingDurationMax
        );

        orbitDirection = Random.value > 0.5f ? 1 : -1;

        visuals.SetFlying();
    }

    private void EnterPreparingDash()
    {
        currentState = AIState.PreparingDash;
        stateTimer = 0f;

        Transform target = enemyController.Target;

        if (target != null)
            FaceDirection(GetDirectionToTarget(target));

        visuals.SetPreparingDash();
    }

    private void EnterDashing()
    {
        currentState = AIState.Dashing;
        stateTimer = 0f;
        hasDealtDamage = false;

        Transform target = enemyController.Target;

        if (target != null)
            dashDirection = GetDirectionToTarget(target);

        visuals.SetDashing();
    }

    private void EnterRetreating()
    {
        currentState = AIState.Retreating;
        stateTimer = 0f;

        Transform target = enemyController.Target;

        if (target != null)
        {
            retreatDirection = -GetDirectionToTarget(target);
        }

        visuals.SetRetreating();
    }

    private void EnterRecovering()
    {
        currentState = AIState.Recovering;
        stateTimer = 0f;

        visuals.SetFlying();
    }

    // --------------------------------------------------
    // MOVEMENT
    // --------------------------------------------------

    private void MoveAroundTarget(Transform target)
    {
        Vector3 toTarget = GetDirectionToTarget(target);

        Vector3 tangent = Vector3.Cross(
            Vector3.up,
            toTarget
        ) * orbitDirection;

        float distance = enemyMovement.DistanceToTarget;

        float distanceDifference = distance - roamingDistance;

        Vector3 correction = Vector3.zero;

        if (Mathf.Abs(distanceDifference) > 0.5f)
        {
            correction = toTarget *
                Mathf.Clamp(
                    distanceDifference * distanceCorrectionStrength,
                    -roamingSpeed,
                    roamingSpeed
                );
        }

        Vector3 desiredDirection = tangent + correction;

        if (desiredDirection.sqrMagnitude > 0.001f)
        {
            desiredDirection.Normalize();
            MoveInDirection(desiredDirection, roamingSpeed);
            FaceDirection(toTarget);
        }
    }

    private void MoveInDirection(Vector3 direction, float speed)
    {
        if (direction.sqrMagnitude < 0.001f)
            return;

        Vector3 movement =
            direction.normalized * speed * Time.fixedDeltaTime;

        rb.MovePosition(rb.position + movement);
    }

    private Vector3 GetDirectionToTarget(Transform target)
    {
        Vector3 direction = target.position - rb.position;
        direction.y = 0f;

        return direction.sqrMagnitude > 0.001f
            ? direction.normalized
            : transform.forward;
    }

    private void FaceDirection(Vector3 direction)
    {
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        Quaternion newRotation = Quaternion.RotateTowards(
            rb.rotation,
            targetRotation,
            rotationSpeed * Time.fixedDeltaTime
        );

        rb.MoveRotation(newRotation);
    }

    // --------------------------------------------------
    // ATTACK
    // --------------------------------------------------

    private void TryDealDamage(Transform target)
    {
        if (hasDealtDamage)
            return;

        if (!enemyCombat.IsTargetInRange(target))
            return;

        enemyCombat.TryAttack(target);
        hasDealtDamage = true;
    }
}
