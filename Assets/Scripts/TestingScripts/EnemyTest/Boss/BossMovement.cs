
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BossMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform target;
    [SerializeField] private Transform phaseOnePosition;
    [SerializeField] private Transform arenaCenter;

    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 180f;

    [Header("Phase 1 Movement")]
    [SerializeField] private float phaseOneMoveSpeed = 3f;
    [SerializeField] private float phaseOneStoppingDistance = 5f;

    [Header("Phase 2 Movement")]
    [SerializeField] private float orbitRadius = 12f;
    [SerializeField] private float orbitSpeed = 1.5f;
    [SerializeField] private float approachSpeed = 4f;

    private bool isActive;
    private bool isInPhaseTwo;
    private bool isApproachingOrbit;

    private float orbitAngle;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (player != null)
                target = player.transform;
        }
    }

    private void FixedUpdate()
    {
        if (!isActive || target == null)
            return;

        if (isInPhaseTwo)
        {
            if (isApproachingOrbit)
                MoveTowardsOrbit();
            else
                MoveAroundArena();
        }
        else
        {
            MoveTowardsPlayer();
        }

        RotateTowardsTarget();
    }

    public void Activate()
    {
        isActive = true;

        if (phaseOnePosition != null)
        {
            rb.MovePosition(phaseOnePosition.position);
        }
    }

    public void EnterPhaseTwo()
    {
        if (!isActive || arenaCenter == null)
            return;

        isInPhaseTwo = true;
        isApproachingOrbit = true;

        Vector3 direction = rb.position - arenaCenter.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            direction = Vector3.forward;

        orbitAngle = Mathf.Atan2(direction.x, direction.z);
    }

    private void MoveTowardsOrbit()
    {
        Vector3 orbitPosition = GetOrbitPosition();

        Vector3 newPosition = Vector3.MoveTowards(
            rb.position,
            orbitPosition,
            approachSpeed * Time.fixedDeltaTime
        );

        rb.MovePosition(newPosition);

        if (Vector3.Distance(newPosition, orbitPosition) < 0.1f)
        {
            isApproachingOrbit = false;
        }
    }

    private void MoveAroundArena()
    {
        orbitAngle += orbitSpeed * Time.fixedDeltaTime;

        Vector3 orbitPosition = GetOrbitPosition();

        rb.MovePosition(orbitPosition);
    }

    private Vector3 GetOrbitPosition()
    {
        float x = Mathf.Sin(orbitAngle) * orbitRadius;
        float z = Mathf.Cos(orbitAngle) * orbitRadius;

        return arenaCenter.position + new Vector3(x, 0f, z);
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

    private void MoveTowardsPlayer()
    {
        Vector3 direction = target.position - rb.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance <= phaseOneStoppingDistance)
            return;

        direction.Normalize();

        Vector3 movement = direction * phaseOneMoveSpeed * Time.fixedDeltaTime;

        rb.MovePosition(rb.position + movement);
    }

    public void StopMovement()
    {
        isActive = false;
    }
}
