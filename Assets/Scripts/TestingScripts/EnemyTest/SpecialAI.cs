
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
    [SerializeField] private float minRoamingDistance = 2f;
    [SerializeField] private float roamingSpeed = 6f;
    [SerializeField] private float roamingDurationMin = 1.5f;
    [SerializeField] private float roamingDurationMax = 3f;

    [Header("Roaming - Hover")]
    [SerializeField] private float hoverDurationMin = 0.4f;
    [SerializeField] private float hoverDurationMax = 0.8f;

    [Header("Roaming - Movement")]
    [SerializeField] private float movementDistanceMin = 1f;
    [SerializeField] private float movementDistanceMax = 2f;
    [SerializeField] private float zigzagAngle = 55f;
    [SerializeField] private float randomAngleVariation = 20f;
    [SerializeField] private float approachDistancePerPoint = 0.4f;
    [SerializeField] private float roamingPointReachDistance = 0.2f;
    [SerializeField] private float movementDurationMin = 0.2f;
    [SerializeField] private float movementDurationMax = 0.35f;

    [Header("Dash Preparation")]
    [SerializeField] private float preparationDuration = 0.35f;
    [SerializeField] private float dashEngagementRange = 3f;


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


    private Vector3 roamingTargetPosition;
    private float roamingBaseAngle;
    private int zigzagDirection = 1;
    private float roamingDuration;
    private float roamingPhaseTimer;
    private bool isRoamingMoving;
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
                {
                    Transform target = enemyController.Target;

                    if (target != null &&
                        GetHorizontalDistanceToTarget(target) <= dashEngagementRange)
                    {
                        EnterPreparingDash();
                    }
                    else
                    {
                        // Le joueur est trop éloigné :
                        // on recommence un cycle de rôdage.
                        EnterRoaming();
                    }
                }
                else
                {
                    UpdateRoamingPhase();
                }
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


    private void UpdateRoamingPhase()
    {
        roamingPhaseTimer -= Time.deltaTime;

        if (roamingPhaseTimer > 0f)
            return;

        if (isRoamingMoving)
        {
            // Fin du déplacement : retour au vol stationnaire.
            isRoamingMoving = false;

            roamingPhaseTimer = Random.Range(
                hoverDurationMin,
                hoverDurationMax
            );
        }
        else
        {
            Transform target = enemyController.Target;

            if (target == null)
                return;

            GenerateRoamingPoint(target);

            isRoamingMoving = true;

            // Durée indépendante de la vitesse.
            roamingPhaseTimer = Random.Range(
                movementDurationMin,
                movementDurationMax
            );
        }
    }


    private void EnterRoaming()
    {
        currentState = AIState.Roaming;
        stateTimer = 0f;

        roamingDuration = Random.Range(
            roamingDurationMin,
            roamingDurationMax
        );

        orbitDirection = Random.value > 0.5f ? 1 : -1;
        zigzagDirection = Random.value > 0.5f ? 1 : -1;

        isRoamingMoving = false;

        roamingPhaseTimer = Random.Range(
            hoverDurationMin,
            hoverDurationMax
        );

        Transform target = enemyController.Target;

        if (target != null)
        {
            Vector3 radialDirection = rb.position - target.position;
            radialDirection.y = 0f;

            if (radialDirection.sqrMagnitude > 0.001f)
            {
                roamingBaseAngle = Mathf.Atan2(
                    radialDirection.x,
                    radialDirection.z
                ) * Mathf.Rad2Deg;
            }
        }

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

    private void GenerateRoamingPoint(Transform target)
    {
        float angleVariation = Random.Range(
            -randomAngleVariation,
            randomAngleVariation
        );

        float targetAngle =
            roamingBaseAngle +
            zigzagDirection * zigzagAngle +
            angleVariation;

        // Change progressivement la direction générale.
        roamingBaseAngle += orbitDirection * Random.Range(15f, 35f);

        zigzagDirection *= -1;

        float currentDistance = Vector3.Distance(
            rb.position,
            target.position
        );

        float desiredDistance = Mathf.Clamp(
            currentDistance - approachDistancePerPoint,
            minRoamingDistance,
            roamingDistance
        );

        float movementDistance = Random.Range(
            movementDistanceMin,
            movementDistanceMax
        );

        float targetDistance = Mathf.Min(
            desiredDistance,
            currentDistance + movementDistance
        );

        targetDistance = Mathf.Max(
            minRoamingDistance,
            targetDistance
        );

        Vector3 radialDirection =
            Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;

        roamingTargetPosition =
            target.position + radialDirection * targetDistance;

        roamingTargetPosition.y = rb.position.y;
    }

    private void MoveAroundTarget(Transform target)
    {
        if (isRoamingMoving)
        {
            Vector3 directionToPoint =
                roamingTargetPosition - rb.position;

            directionToPoint.y = 0f;

            if (directionToPoint.magnitude <= roamingPointReachDistance)
            {
                isRoamingMoving = false;

                roamingPhaseTimer = Random.Range(
                    hoverDurationMin,
                    hoverDurationMax
                );
            }
            else
            {
                MoveInDirection(
                    directionToPoint.normalized,
                    roamingSpeed
                );
            }
        }

        FaceDirection(GetDirectionToTarget(target));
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


    private float GetHorizontalDistanceToTarget(Transform target)
    {
        Vector3 difference = target.position - rb.position;
        difference.y = 0f;

        return difference.magnitude;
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

        enemyCombat.TryAttack(target, dashDamage);
        hasDealtDamage = true;
    }
}
