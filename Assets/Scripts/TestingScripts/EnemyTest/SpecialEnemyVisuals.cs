
using UnityEngine;

public class SpecialEnemyVisuals : MonoBehaviour
{
    public enum FlightState
    {
        Flying,
        PreparingDash,
        Dashing,
        Retreating
    }

    [Header("References")]
    [SerializeField] private Transform visualRoot;
    [SerializeField] private Transform leftWingPivot;
    [SerializeField] private Transform rightWingPivot;

    [Header("Wing Animation")]
    [SerializeField] private Vector3 leftWingAxis = Vector3.right;
    [SerializeField] private Vector3 rightWingAxis = Vector3.right;

    [SerializeField] private float normalFlapFrequency = 4f;
    [SerializeField] private float normalFlapAmplitude = 15f;

    [SerializeField] private float preparationFlapFrequency = 18f;
    [SerializeField] private float preparationFlapAmplitude = 35f;

    [SerializeField] private float dashFlapFrequency = 10f;
    [SerializeField] private float dashFlapAmplitude = 12f;

    [SerializeField] private float retreatFlapFrequency = 20f;
    [SerializeField] private float retreatFlapAmplitude = 35f;

    [Header("Body Tilt")]
    [SerializeField] private float preparationTilt = 20f;
    [SerializeField] private float dashTilt = 30f;
    [SerializeField] private float retreatTilt = -10f;

    [Header("Transition")]
    [SerializeField] private float transitionSpeed = 8f;

    private Quaternion visualRootInitialRotation;
    private Quaternion leftWingInitialRotation;
    private Quaternion rightWingInitialRotation;

    private FlightState currentState = FlightState.Flying;

    private float currentFlapFrequency;
    private float currentFlapAmplitude;
    private float currentTilt;

    private float flapTimer;

    private void Awake()
    {
        if (visualRoot != null)
            visualRootInitialRotation = visualRoot.localRotation;

        if (leftWingPivot != null)
            leftWingInitialRotation = leftWingPivot.localRotation;

        if (rightWingPivot != null)
            rightWingInitialRotation = rightWingPivot.localRotation;

        currentFlapFrequency = normalFlapFrequency;
        currentFlapAmplitude = normalFlapAmplitude;
    }

    private void Update()
    {
        UpdateAnimationParameters();
        AnimateWings();
        AnimateBody();
    }

    private void UpdateAnimationParameters()
    {
        float targetFrequency = normalFlapFrequency;
        float targetAmplitude = normalFlapAmplitude;
        float targetTilt = 0f;

        switch (currentState)
        {
            case FlightState.Flying:
                break;

            case FlightState.PreparingDash:
                targetFrequency = preparationFlapFrequency;
                targetAmplitude = preparationFlapAmplitude;
                targetTilt = preparationTilt;
                break;

            case FlightState.Dashing:
                targetFrequency = dashFlapFrequency;
                targetAmplitude = dashFlapAmplitude;
                targetTilt = dashTilt;
                break;

            case FlightState.Retreating:
                targetFrequency = retreatFlapFrequency;
                targetAmplitude = retreatFlapAmplitude;
                targetTilt = retreatTilt;
                break;
        }

        float transition = transitionSpeed * Time.deltaTime;

        currentFlapFrequency = Mathf.Lerp(
            currentFlapFrequency,
            targetFrequency,
            transition
        );

        currentFlapAmplitude = Mathf.Lerp(
            currentFlapAmplitude,
            targetAmplitude,
            transition
        );

        currentTilt = Mathf.Lerp(
            currentTilt,
            targetTilt,
            transition
        );
    }


    private void AnimateWings()
    {
        flapTimer += Time.deltaTime * currentFlapFrequency * Mathf.PI * 2f;

        float flap = Mathf.Sin(flapTimer) * currentFlapAmplitude;

        if (leftWingPivot != null)
        {
            Quaternion flapRotation = Quaternion.AngleAxis(
                flap,
                leftWingAxis.normalized
            );

            leftWingPivot.localRotation =
                leftWingInitialRotation * flapRotation;
        }

        if (rightWingPivot != null)
        {
            Quaternion flapRotation = Quaternion.AngleAxis(
                flap,
                rightWingAxis.normalized
            );

            rightWingPivot.localRotation =
                rightWingInitialRotation * flapRotation;
        }
    }


    private void AnimateBody()
    {
        if (visualRoot == null)
            return;

        Quaternion targetRotation =
            visualRootInitialRotation *
            Quaternion.Euler(currentTilt, 0f, 0f);

        visualRoot.localRotation = Quaternion.Slerp(
            visualRoot.localRotation,
            targetRotation,
            transitionSpeed * Time.deltaTime
        );
    }

    public void SetFlying()
    {
        currentState = FlightState.Flying;
    }

    public void SetPreparingDash()
    {
        currentState = FlightState.PreparingDash;
    }

    public void SetDashing()
    {
        currentState = FlightState.Dashing;
    }

    public void SetRetreating()
    {
        currentState = FlightState.Retreating;
    }
}
