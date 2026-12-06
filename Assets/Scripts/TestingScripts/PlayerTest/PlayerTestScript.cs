
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PlayerTestInputHandler))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 720f;
    [SerializeField] private float diagonalInputThreshold = 0.1f;

    [Header("Camera")]
    [SerializeField] private Transform cameraTransform;

    [Header("Stats")]
    [SerializeField] private PlayerStats playerStats;

    [Header("Animation")]
    [SerializeField] private PlayerAnimationController animationController;

    private Rigidbody rb;
    private PlayerTestInputHandler inputHandler;

    private Vector3 movementDirection;
    private Vector3 facingDirection;

    public bool IsDodging { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        inputHandler = GetComponent<PlayerTestInputHandler>();
        if (playerStats == null)
            playerStats = GetComponent<PlayerStats>();
        if (animationController == null)
            animationController = GetComponent<PlayerAnimationController>();
    }

    private void Update()
    {
        CalculateMovement();
    }

    private void FixedUpdate()
    {
        Move();
        Rotate();
    }

    public void SetDodging(bool value)
    {
        IsDodging = value;

        if (value)
            animationController?.SetMoving(false);
    }

    private void CalculateMovement()
    {
        if (cameraTransform == null)
            return;

        Vector2 input = inputHandler.MoveInput;

        Vector3 cameraForward = cameraTransform.forward;
        Vector3 cameraRight = cameraTransform.right;

        cameraForward.y = 0f;
        cameraRight.y = 0f;

        if (cameraForward.sqrMagnitude < 0.001f)
            return;

        cameraForward.Normalize();
        cameraRight.Normalize();

        movementDirection =
            cameraForward * input.y +
            cameraRight * input.x;

        movementDirection =
            Vector3.ClampMagnitude(movementDirection, 1f);

        animationController?.SetMoving(
        movementDirection.sqrMagnitude > 0.01f
        );

        bool isDiagonal =
            Mathf.Abs(input.x) > diagonalInputThreshold &&
            Mathf.Abs(input.y) > diagonalInputThreshold;

        if (isDiagonal)
        {
            if (input.y > 0f)
                facingDirection = movementDirection;
            else
                facingDirection = -movementDirection;
        }
        else
        {
            facingDirection = cameraForward;
        }
    }

    private void Move()
    {
        if (IsDodging)
            return;

        float currentMoveSpeed = playerStats != null
            ? playerStats.MoveSpeed
            : moveSpeed;

        Vector3 movement =
            movementDirection * currentMoveSpeed * Time.fixedDeltaTime;

        rb.MovePosition(rb.position + movement);
    }

    private void Rotate()
    {
        if (IsDodging)
            return;

        if (facingDirection.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(facingDirection);

        Quaternion newRotation = Quaternion.RotateTowards(
            rb.rotation,
            targetRotation,
            rotationSpeed * Time.fixedDeltaTime
        );

        rb.MoveRotation(newRotation);
    }
}
