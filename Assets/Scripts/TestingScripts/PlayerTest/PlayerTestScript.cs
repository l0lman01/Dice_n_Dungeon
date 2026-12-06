
using System.Collections;
using UnityEditor.Rendering;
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

    [Header("Health")]
    [SerializeField] private CharacterHealth playerHealth;

    private Rigidbody rb;
    private PlayerTestInputHandler inputHandler;

    private Vector3 movementDirection;
    private Vector3 facingDirection;

    private Timer healthRegenTimer = new();
    private bool timerIsRunning = false;
    private float timeRemaining;

    public bool IsDodging { get; private set; }

    private void Start()
    {
        timeRemaining = playerStats.HealthRegenerationTimer;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        inputHandler = GetComponent<PlayerTestInputHandler>();
        if (playerStats == null)
            playerStats = GetComponent<PlayerStats>();
    }

    private void Update()
    {
        CalculateMovement();
    }

    private void FixedUpdate()
    {
        Move();
        Rotate();
        ApplyRegeneration();
    }

    public void SetDodging(bool value)
    {
        IsDodging = value;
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

    private void ApplyRegeneration()
    {
        //Regeneration Effect
        //if (playerStats.IsInCombat)
        //if(true)
        //{
        //
        //}
        /*else
        {
            healthRegenTimer.timerIsRunning = false;
        }*/
        //healthRegenTimer.timerIsRunning = true;
        //print($"timer: {healthRegenTimer.timeRemaining}");
        if (timeRemaining > 0 && !timerIsRunning)
        {
            timerIsRunning = true;
            StartCoroutine(RegenTimer(healthRegenTimer.timeRemaining));
            timerIsRunning = false;
        }
        else
        {
            timeRemaining = playerStats.HealthRegenerationTimer;
        }
        //yield return new WaitForSeco  nds(playerStats.HealthRegenerationTimer);
        //print(healthRegenTimer.timeRemaining);
        //if (healthRegenTimer.timeRemaining == 0)
        /*{
            healthRegenTimer.timeRemaining = playerStats.HealthRegenerationTimer;
        }*/
    }
    public IEnumerator RegenTimer(float wait)
    {
        yield return new WaitForSeconds(wait);
        timeRemaining = playerStats.HealthRegenerationTimer;
        playerHealth.RestoreHealth(1);
        timerIsRunning = false;
        print("Happened");
    }
    private void Temp()
    {
        timerIsRunning = false;
    }
}
