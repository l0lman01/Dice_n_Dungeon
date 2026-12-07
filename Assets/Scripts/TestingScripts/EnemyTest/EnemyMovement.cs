
using DiceNDungeon.Core;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private EnemyAnimationController animationController;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private float rotationSpeed = 540f;
    [SerializeField] private float stoppingDistance = 1.5f;

    [Header("Obstacle Avoidance")]
    [Tooltip("How far ahead walls are looked for, in meters (0 = walk straight at the target).")]
    [SerializeField] private float avoidanceProbe = 2f; // m
    [Tooltip("Radius of the probe, about the enemy's half width, in meters.")]
    [SerializeField] private float avoidanceRadius = 0.4f; // m

    [Header("Knockback")]
    [SerializeField] private float knockbackForce = 3f;
    [SerializeField] private float knockbackDuration = 0.2f;

    private Transform target;
    private float knockbackEndTime;
    private Vector3 steering;      // direction chosen this physics step
    private float steeringTime = -1f;
    private Vector3 lastSteering;  // previous choice, to avoid jitter along walls

    public bool IsBeingKnockedBack =>
        Time.time < knockbackEndTime;

    public float StoppingDistance => stoppingDistance;

    private bool movementLocked;

    public void SetMovementLocked(bool locked)
    {
        movementLocked = locked;
    }

    public float DistanceToTarget
    {
        get
        {
            if (target == null)
                return Mathf.Infinity;

            Vector3 difference = target.position - rb.position;
            difference.y = 0f;

            return difference.magnitude;
        }
    }

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        if (animationController == null)
            animationController = GetComponent<EnemyAnimationController>();
    }

    private void FixedUpdate()
    {
        UpdateMovementAnimation();

        if (target == null || IsBeingKnockedBack || movementLocked)
            return;

        RotateTowardsTarget();
        MoveTowardsTarget();
    }

    private void UpdateMovementAnimation()
    {
        if (animationController == null)
            return;

        bool shouldMove =
            target != null &&
            !IsBeingKnockedBack &&
            !movementLocked &&
            DistanceToTarget > stoppingDistance;

        animationController.SetMoving(shouldMove);
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    // Fix: go around walls instead of pushing straight into them (no NavMesh in the project).
    private Vector3 GetMovementDirection()
    {
        Vector3 direction = target.position - rb.position;
        direction.y = 0f;
        direction.Normalize();
        if (avoidanceProbe <= 0f) return direction;

        if (steeringTime == Time.fixedTime) return steering; // once per physics step
        steeringTime = Time.fixedTime;
        float probe = Mathf.Min(avoidanceProbe, DistanceToTarget);
        steering = probe <= 0.01f ? direction : ObstacleSteering.Choose(direction, lastSteering, Clearance, probe);
        lastSteering = steering;
        return steering;
    }

    /// <summary>Free distance in a direction: walls and props only (characters and triggers ignored).</summary>
    private float Clearance(Vector3 direction)
    {
        Vector3 origin = rb.position + Vector3.up * 0.6f;
        float probe = Mathf.Min(avoidanceProbe, DistanceToTarget);
        RaycastHit[] hits = Physics.SphereCastAll(origin, avoidanceRadius, direction, probe, ~0, QueryTriggerInteraction.Ignore);
        float nearest = probe;
        foreach (RaycastHit hit in hits)
        {
            if (hit.rigidbody != null && !hit.rigidbody.isKinematic) continue; // characters
            if (hit.collider.transform.IsChildOf(transform)) continue;       // itself
            if (hit.distance <= 0f) continue;                                 // overlapping at start (floor)
            nearest = Mathf.Min(nearest, hit.distance);
        }
        return nearest;
    }

    private void MoveTowardsTarget()
    {
        if (DistanceToTarget <= stoppingDistance)
            return;

        Vector3 direction = GetMovementDirection();

        Vector3 movement =
            direction * moveSpeed * Time.fixedDeltaTime;

        rb.MovePosition(rb.position + movement);
    }

    private void RotateTowardsTarget()
    {
        Vector3 direction = GetMovementDirection();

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
    // KNOCKBACK
    // --------------------------------------------------

    public void ApplyKnockback(Vector3 sourcePosition)
    {
        Vector3 knockbackDirection =
            rb.position - sourcePosition;

        knockbackDirection.y = 0f;

        if (knockbackDirection.sqrMagnitude < 0.001f)
            knockbackDirection = -transform.forward;

        knockbackDirection.Normalize();

        knockbackEndTime = Time.time + knockbackDuration;

        rb.AddForce(
            knockbackDirection * knockbackForce,
            ForceMode.Impulse
        );
    }
}
