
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

    [Header("Knockback")]
    [SerializeField] private float knockbackForce = 3f;
    [SerializeField] private float knockbackDuration = 0.2f;

    private Transform target;
    private float knockbackEndTime;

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

    private Vector3 GetMovementDirection()
    {
        Vector3 direction = target.position - rb.position;
        direction.y = 0f;

        return direction.normalized;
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
