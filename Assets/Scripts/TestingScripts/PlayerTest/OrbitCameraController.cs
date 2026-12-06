
using UnityEngine;
using UnityEngine.InputSystem;

public class OrbitCameraController : MonoBehaviour
{
    [Header("Targets")]
    [SerializeField] private Transform target;
    [SerializeField] private Transform bossTarget;

    [Header("Camera Position")]
    [SerializeField] private Vector3 targetOffset = new Vector3(0f, 1f, 0f);

    [Header("Boss Focus")]
    [SerializeField, Range(0f, 1f)]
    private float bossFocusWeight = 0.25f;

    [SerializeField, Range(0f, 1f)]
    private float bossLookWeight = 0.5f;

    [SerializeField] private float focusSmoothSpeed = 5f;
    [SerializeField] private float rotationSmoothSpeed = 4f;
    [SerializeField] private bool lockInputDuringBossFocus = true;

    [Header("Mouse Rotation")]
    [SerializeField] private float sensitivity = 0.15f;
    [SerializeField] private float minPitch = -20f;
    [SerializeField] private float maxPitch = 70f;

    private float yaw;
    private float pitch;

    private bool isBossFocusActive;

    private void Start()
    {
        yaw = transform.eulerAngles.y;
        pitch = transform.eulerAngles.x;

        if (pitch > 180f)
            pitch -= 360f;
    }

    private void Update()
    {
        HandleMouseInput();
    }

    private void LateUpdate()
    {
        UpdateCameraPosition();

        if (isBossFocusActive && bossTarget != null)
            UpdateAutomaticRotation();
        else
            ApplyRotation();
    }

    private void HandleMouseInput()
    {
        if (Mouse.current == null)
            return;

        if (isBossFocusActive && lockInputDuringBossFocus)
            return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        yaw += mouseDelta.x * sensitivity;
        pitch -= mouseDelta.y * sensitivity;

        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
    }

    private void UpdateCameraPosition()
    {
        if (target == null)
            return;

        Vector3 desiredPosition = target.position + targetOffset;

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            focusSmoothSpeed * Time.deltaTime
        );
    }

    private void UpdateAutomaticRotation()
    {
        if (target == null || bossTarget == null)
            return;

        Vector3 playerFocus = target.position + targetOffset;
        Vector3 bossFocus = bossTarget.position;

        Vector3 focusPoint = Vector3.Lerp(
            playerFocus,
            bossFocus,
            bossLookWeight
        );

        Vector3 direction = focusPoint - transform.position;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        float targetPitch = targetRotation.eulerAngles.x;

        if (targetPitch > 180f)
            targetPitch -= 360f;

        targetPitch = Mathf.Clamp(targetPitch, minPitch, maxPitch);

        yaw = Mathf.LerpAngle(
            yaw,
            targetRotation.eulerAngles.y,
            rotationSmoothSpeed * Time.deltaTime
        );

        pitch = Mathf.Lerp(
            pitch,
            targetPitch,
            rotationSmoothSpeed * Time.deltaTime
        );

        ApplyRotation();
    }

    private void ApplyRotation()
    {
        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }

    public void EnableBossFocus()
    {
        isBossFocusActive = true;
    }

    public void DisableBossFocus()
    {
        isBossFocusActive = false;
    }
}
