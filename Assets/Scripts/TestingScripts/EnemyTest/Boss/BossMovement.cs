
using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BossMovement : MonoBehaviour
{
    private enum MovementState
    {
        Inactive,
        PhaseOne,
        Ascending,
        Hovering,
        Descending
    }

    [Header("References")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform target;
    [SerializeField] private Transform phaseOnePosition;

    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 180f;

    [Header("Phase 1 Movement")]
    [SerializeField] private float phaseOneMoveSpeed = 3f;
    [SerializeField] private float phaseOneStoppingDistance = 5f;

    [Header("Invocation Movement")]
    [SerializeField] private float invocationHeight = 8f;
    [SerializeField] private float ascensionDuration = 1.5f;
    [SerializeField] private float descentDuration = 1.5f;

    private MovementState currentState = MovementState.Inactive;

    private Vector3 invocationStartPosition;
    private Vector3 invocationTargetPosition;

    private float movementTimer;

    private bool previousUseGravity;

    public event Action OnAscensionComplete;
    public event Action OnDescentComplete;

    public bool IsHovering =>
        currentState == MovementState.Hovering;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        if (target == null)
        {
            GameObject player =
                GameObject.FindGameObjectWithTag("Player");

            if (player != null)
                target = player.transform;
        }
    }

    private void FixedUpdate()
    {
        switch (currentState)
        {
            case MovementState.PhaseOne:
                if (target == null)
                    return;

                MoveTowardsPlayer();
                RotateTowardsTarget();
                break;

            case MovementState.Ascending:
                UpdateVerticalMovement(
                    invocationStartPosition,
                    invocationTargetPosition,
                    ascensionDuration,
                    MovementState.Hovering
                );
                break;

            case MovementState.Hovering:
                // Maintient le boss en l'air pendant l'invocation.
                rb.MovePosition(invocationTargetPosition);
                break;

            case MovementState.Descending:
                UpdateVerticalMovement(
                    invocationTargetPosition,
                    invocationStartPosition,
                    descentDuration,
                    MovementState.PhaseOne
                );
                break;
        }
    }

    // --------------------------------------------------
    // PHASE 1
    // --------------------------------------------------

    public void Activate()
    {
        // Fix: the boss can be spawned before the player (generated level): look the player up when the fight starts.
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
        }

        currentState = MovementState.PhaseOne;

        if (phaseOnePosition != null)
            rb.position = phaseOnePosition.position;
    }

    private void MoveTowardsPlayer()
    {
        Vector3 direction = target.position - rb.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance <= phaseOneStoppingDistance)
            return;

        direction.Normalize();

        Vector3 movement =
            direction * phaseOneMoveSpeed * Time.fixedDeltaTime;

        rb.MovePosition(rb.position + movement);
    }

    private void RotateTowardsTarget()
    {
        Vector3 direction = target.position - rb.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        Quaternion newRotation = Quaternion.RotateTowards(
            rb.rotation,
            targetRotation,
            rotationSpeed * Time.fixedDeltaTime
        );

        rb.MoveRotation(newRotation);
    }

    // --------------------------------------------------
    // INVOCATION
    // --------------------------------------------------

    public void BeginInvocation()
    {
        if (currentState != MovementState.PhaseOne)
            return;

        invocationStartPosition = rb.position;

        invocationTargetPosition =
            invocationStartPosition + Vector3.up * invocationHeight;

        movementTimer = 0f;

        // Désactive la gravité pendant toute l'invocation.
        previousUseGravity = rb.useGravity;
        rb.useGravity = false;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        currentState = MovementState.Ascending;
    }

    public void BeginDescent()
    {
        if (currentState != MovementState.Hovering)
            return;

        movementTimer = 0f;
        currentState = MovementState.Descending;
    }

    private void UpdateVerticalMovement(
        Vector3 startPosition,
        Vector3 targetPosition,
        float duration,
        MovementState nextState)
    {
        movementTimer += Time.fixedDeltaTime;

        float progress = duration <= 0f
            ? 1f
            : Mathf.Clamp01(movementTimer / duration);

        Vector3 newPosition = Vector3.Lerp(
            startPosition,
            targetPosition,
            progress
        );

        rb.MovePosition(newPosition);

        if (progress < 1f)
            return;

        rb.MovePosition(targetPosition);

        currentState = nextState;
        movementTimer = 0f;

        if (nextState == MovementState.Hovering)
        {
            OnAscensionComplete?.Invoke();
        }
        else if (nextState == MovementState.PhaseOne)
        {
            // Restaure la gravité initiale après la descente.
            rb.useGravity = previousUseGravity;

            OnDescentComplete?.Invoke();
        }
    }

    // --------------------------------------------------
    // STOP
    // --------------------------------------------------

    public void StopMovement()
    {
        currentState = MovementState.Inactive;
    }
}
