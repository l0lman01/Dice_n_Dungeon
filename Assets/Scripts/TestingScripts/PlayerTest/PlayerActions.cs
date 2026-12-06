
using DiceNDungeon.Combat;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(BoxCollider))]
public class PlayerActions : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference attackAction;
    [SerializeField] private InputActionReference dodgeAction;
    [SerializeField] private PlayerInputHandler inputHandler;

    [Header("References")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private BoxCollider playerCollider;
    [SerializeField] private Transform diceVisual;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private PlayerAnimationController animationController;

    [Header("Melee Attack")]
    [SerializeField] private float attackDamage = 1f;
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private float attackRadius = 0.6f;
    [SerializeField] private float attackHeight = 0.5f;
    [SerializeField] private float attackCooldown = 1f;
    [SerializeField] private LayerMask enemyLayers;

    [Header("Attack Hitbox Visualization")]
    [SerializeField] private GameObject attackHitboxVisual;
    [SerializeField] private float hitboxDisplayDuration = 0.2f;

    [Header("Dodge")]
    [SerializeField] private float dodgeDistance = 2.5f;
    [SerializeField] private float dodgeDuration = 0.3f;
    [SerializeField] private float dodgeRotationAngle = 90f;

    [Header("Dodge Collision")]
    [SerializeField] private LayerMask dodgeObstacleLayers;
    [SerializeField] private float collisionSkinWidth = 0.05f;

    private bool canAttack = true;
    private bool isDodging;
    [Header("Attack Animation")]
    [SerializeField] private float attack2Window = 0.7f;

    private float lastAttackTime = -Mathf.Infinity;
    private bool lastAttackWasFirst;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        if (playerCollider == null)
            playerCollider = GetComponent<BoxCollider>();

        if (inputHandler == null)
            inputHandler = GetComponent<PlayerInputHandler>();

        if (playerMovement == null)
            playerMovement = GetComponent<PlayerMovement>();

        if (playerStats == null)
            playerStats = GetComponent<PlayerStats>();

        if (animationController == null)
            animationController = GetComponent<PlayerAnimationController>();
    }

    private void OnEnable()
    {
        if (attackAction != null && attackAction.action != null)
            attackAction.action.Enable();

        if (dodgeAction != null && dodgeAction.action != null)
            dodgeAction.action.Enable();
    }

    private void OnDisable()
    {
        if (attackAction != null && attackAction.action != null)
            attackAction.action.Disable();

        if (dodgeAction != null && dodgeAction.action != null)
            dodgeAction.action.Disable();

        canAttack = true;

        if (isDodging)
        {
            isDodging = false;

            if (playerMovement != null)
                playerMovement.SetDodging(false);
        }
    }

    private void Update()
    {
        if (attackAction != null &&
            attackAction.action != null &&
            attackAction.action.WasPressedThisFrame())
        {
            PerformAttack();
        }

        if (dodgeAction != null &&
            dodgeAction.action != null &&
            dodgeAction.action.WasPressedThisFrame() &&
            !isDodging)
        {
            StartCoroutine(PerformDodge());
        }
    }

    // --------------------------------------------------
    // MELEE ATTACK
    // --------------------------------------------------

    private void PerformAttack()
    {
        if (!canAttack || isDodging)
            return;

        if (rb == null)
            return;

        Vector3 attackDirection = GetAttackDirection();

        if (attackDirection.sqrMagnitude < 0.001f)
            return;

        float timeSinceLastAttack = Time.time - lastAttackTime;

        bool playAttack2 =
            lastAttackWasFirst &&
            timeSinceLastAttack <= attack2Window;

        if (animationController != null)
        {
            if (playAttack2)
                animationController.PlayAttack2();
            else
                animationController.PlayAttack1();
        }

        lastAttackWasFirst = !playAttack2;
        lastAttackTime = Time.time;

        StartCoroutine(AttackCooldown());

        Vector3 attackCenter =
            transform.position +
            Vector3.up * attackHeight +
            attackDirection * attackRange;

        ShowAttackHitbox(attackCenter);

        Collider[] hitColliders = Physics.OverlapSphere(
            attackCenter,
            attackRadius,
            enemyLayers
        );

        HashSet<IDamageable> damagedTargets =
            new HashSet<IDamageable>();

        float currentDamage = playerStats != null
            ? playerStats.AttackDamage
            : attackDamage;

        foreach (Collider hit in hitColliders)
        {
            IDamageable target =
                hit.GetComponentInParent<IDamageable>();

            if (target == null || damagedTargets.Contains(target))
                continue;

            damagedTargets.Add(target);
            target.TakeDamage(currentDamage);

            EnemyMovement enemyMovement =
                hit.GetComponentInParent<EnemyMovement>();

            if (enemyMovement != null)
                enemyMovement.ApplyKnockback(transform.position);
        }
    }

    private Vector3 GetAttackDirection()
    {
        Vector3 direction = cameraTransform != null
            ? cameraTransform.forward
            : transform.forward;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            direction = transform.forward;

        direction.y = 0f;

        return direction.normalized;
    }

    private IEnumerator AttackCooldown()
    {
        canAttack = false;

        float cooldown = attackCooldown;

        if (playerStats != null)
        {
            cooldown = 1f / Mathf.Max(
                0.1f,
                playerStats.AttackSpeed
            );
        }

        yield return new WaitForSeconds(cooldown);

        canAttack = true;
    }

    private void ShowAttackHitbox(Vector3 position)
    {
        if (attackHitboxVisual == null)
            return;

        attackHitboxVisual.transform.position = position;

        attackHitboxVisual.transform.localScale =
            Vector3.one * attackRadius * 2f;

        attackHitboxVisual.SetActive(true);

        StartCoroutine(HideAttackHitbox());
    }

    private IEnumerator HideAttackHitbox()
    {
        yield return new WaitForSeconds(hitboxDisplayDuration);

        if (attackHitboxVisual != null)
            attackHitboxVisual.SetActive(false);
    }

    // --------------------------------------------------
    // DODGE / ROLL
    // --------------------------------------------------

    private IEnumerator PerformDodge()
    {
        if (rb == null ||
            playerCollider == null ||
            inputHandler == null ||
            cameraTransform == null ||
            diceVisual == null ||
            playerMovement == null)
        {
            Debug.LogWarning("PlayerActions: Missing Dodge reference.");
            yield break;
        }

        if (dodgeDuration <= 0f || dodgeDistance <= 0f)
            yield break;

        Vector3 dodgeDirection = GetDodgeDirection();

        if (dodgeDirection.sqrMagnitude < 0.001f)
            yield break;

        isDodging = true;
        playerMovement.SetDodging(true);

        // Direction dans le repère local du personnage.
        // Cette logique est conservée depuis le script original.
        Quaternion targetFacingRotation =
    Quaternion.LookRotation(playerMovement.FacingDirection);

        Vector3 localDirection =
    transform.InverseTransformDirection(dodgeDirection);

        localDirection.y = 0f;
        localDirection.Normalize();

        Vector3 localRotationAxis;

        if (Mathf.Abs(localDirection.z) >= Mathf.Abs(localDirection.x))
        {
            localRotationAxis =
                Vector3.right * Mathf.Sign(localDirection.z);
        }
        else
        {
            localRotationAxis =
                Vector3.back * Mathf.Sign(localDirection.x);
        }

        Vector3 worldRotationAxis =
            transform.TransformDirection(localRotationAxis);

        Debug.Log($"Dodge axis: {worldRotationAxis}");
        Debug.Log($"Player rotation start: {rb.rotation.eulerAngles}");
        Debug.Log($"Dice rotation start: {diceVisual.rotation.eulerAngles}");

        // Rotation originale de 90 degrés.
        Quaternion startRotation = diceVisual.rotation;

        Quaternion targetRotation =
            Quaternion.AngleAxis(
                dodgeRotationAngle,
                worldRotationAxis
            ) * startRotation;

        // Position de départ.
        Vector3 startPosition = rb.position;

        // Calcul de la géométrie du BoxCollider.
        Vector3 colliderCenterOffset =
            playerCollider.bounds.center - startPosition;

        Vector3 scale = playerCollider.transform.lossyScale;

        Vector3 halfExtents = new Vector3(
            playerCollider.size.x * Mathf.Abs(scale.x) * 0.5f,
            playerCollider.size.y * Mathf.Abs(scale.y) * 0.5f,
            playerCollider.size.z * Mathf.Abs(scale.z) * 0.5f
        );

        Quaternion colliderRotation =
            playerCollider.transform.rotation;

        float elapsedTime = 0f;
        float traveledDistance = 0f;

        bool movementBlocked = false;

        while (elapsedTime < dodgeDuration)
        {
            float deltaTime = Time.fixedDeltaTime;

            float progress = Mathf.Clamp01(
                elapsedTime / dodgeDuration
            );

            float smoothProgress =
                Mathf.SmoothStep(0f, 1f, progress);

            // ------------------------------------------
            // PHYSICAL MOVEMENT
            // ------------------------------------------

            if (!movementBlocked)
            {
                float targetDistance =
                    dodgeDistance * smoothProgress;

                float stepDistance =
                    targetDistance - traveledDistance;

                if (stepDistance > 0.001f)
                {
                    Vector3 boxCenter =
                        rb.position + colliderCenterOffset;

                    bool hitObstacle = false;

                    float allowedDistance = stepDistance;

                    if (dodgeObstacleLayers.value != 0 &&
                        Physics.BoxCast(
                            boxCenter,
                            halfExtents,
                            dodgeDirection,
                            out RaycastHit hit,
                            colliderRotation,
                            stepDistance + collisionSkinWidth,
                            dodgeObstacleLayers,
                            QueryTriggerInteraction.Ignore))
                    {
                        hitObstacle = true;

                        allowedDistance = Mathf.Clamp(
                            hit.distance - collisionSkinWidth,
                            0f,
                            stepDistance
                        );
                    }

                    if (allowedDistance > 0.001f)
                    {
                        Vector3 nextPosition =
                            rb.position +
                            dodgeDirection * allowedDistance;

                        rb.MovePosition(nextPosition);

                        traveledDistance += allowedDistance;
                    }

                    if (hitObstacle)
                        movementBlocked = true;
                }
            }

            // ------------------------------------------
            // VISUAL ROLL
            // ------------------------------------------

            // La rotation continue indépendamment
            // du déplacement physique.
            diceVisual.rotation = Quaternion.Slerp(
                startRotation,
                targetRotation,
                smoothProgress
            );

            elapsedTime += deltaTime;

            yield return new WaitForFixedUpdate();
        }

        // Termine exactement la rotation.
        diceVisual.rotation = targetRotation;

        Debug.Log($"Player rotation end: {rb.rotation.eulerAngles}");
        Debug.Log($"Dice rotation end: {diceVisual.rotation.eulerAngles}");

        EndDodge();
    }

    private Vector3 GetDodgeDirection()
    {
        Vector2 input = inputHandler.MoveInput;

        if (input.sqrMagnitude < 0.01f)
            return transform.forward;

        Vector3 cameraForward = cameraTransform.forward;
        Vector3 cameraRight = cameraTransform.right;

        cameraForward.y = 0f;
        cameraRight.y = 0f;

        if (cameraForward.sqrMagnitude < 0.001f)
            return transform.forward;

        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 direction =
            cameraForward * input.y +
            cameraRight * input.x;

        direction.y = 0f;

        return direction.normalized;
    }

    private void EndDodge()
    {
        isDodging = false;

        if (playerMovement != null)
            playerMovement.SetDodging(false);
    }

    // --------------------------------------------------
    // DEBUG
    // --------------------------------------------------

    private void OnDrawGizmosSelected()
    {
        Vector3 direction = cameraTransform != null
            ? cameraTransform.forward
            : transform.forward;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            direction = transform.forward;

        direction.Normalize();

        Vector3 attackCenter =
            transform.position +
            Vector3.up * attackHeight +
            direction * attackRange;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackCenter, attackRadius);
    }
}
