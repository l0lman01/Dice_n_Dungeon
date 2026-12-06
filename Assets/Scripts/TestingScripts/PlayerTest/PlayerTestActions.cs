
using DiceNDungeon.Combat;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerActions : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference attackAction;
    [SerializeField] private InputActionReference dodgeAction;
    [SerializeField] private PlayerTestInputHandler inputHandler;

    [Header("References")]
    [SerializeField] private Rigidbody rb;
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

    private bool canAttack = true;
    private bool isDodging;

    private bool useFirstAttack = true;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();
        if (playerStats == null)
            playerStats = GetComponent<PlayerStats>();
        if (animationController == null)
            animationController = GetComponent<PlayerAnimationController>();
    }

    private void OnEnable()
    {
        if (attackAction != null)
            attackAction.action.Enable();

        if (dodgeAction != null)
            dodgeAction.action.Enable();
    }

    private void OnDisable()
    {
        if (attackAction != null)
            attackAction.action.Disable();

        if (dodgeAction != null)
            dodgeAction.action.Disable();
    }

    private void Update()
    {
        if (attackAction != null &&
            attackAction.action.WasPressedThisFrame())
        {
            PerformAttack();
        }

        if (dodgeAction != null &&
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

        if (useFirstAttack)
            animationController?.PlayAttack1();
        else
            animationController?.PlayAttack2();

        useFirstAttack = !useFirstAttack;

        StartCoroutine(AttackCooldown());

        // Récupère la direction horizontale de la caméra
        Vector3 attackDirection = cameraTransform.forward;

        // Ignore l'inclinaison verticale de la caméra
        attackDirection.y = 0f;

        // Normalise la direction
        attackDirection.Normalize();

        // Calcule le centre de la zone d'attaque
        Vector3 attackCenter =
            transform.position +
            Vector3.up * attackHeight +
            attackDirection * attackRange;

        // Affichage temporaire de la hitbox
        ShowAttackHitbox(attackCenter);

        Collider[] hitColliders = Physics.OverlapSphere(
            attackCenter,
            attackRadius,
            enemyLayers
        );

        HashSet<IDamageable> damagedTargets =
            new HashSet<IDamageable>();

        foreach (Collider hit in hitColliders)
        {
            IDamageable target =
                hit.GetComponentInParent<IDamageable>();

            if (target == null || damagedTargets.Contains(target))
                continue;

            damagedTargets.Add(target);

            // Applique les dégâts
            float currentDamage = playerStats != null
                ? playerStats.AttackDamage
                : attackDamage;

            target.TakeDamage(currentDamage);

            // Applique le knockback si la cible possède EnemyMovement
            EnemyMovement enemyMovement =
                hit.GetComponentInParent<EnemyMovement>();

            if (enemyMovement != null)
            {
                enemyMovement.ApplyKnockback(transform.position);
            }
        }
    }

    private IEnumerator AttackCooldown()
    {
        canAttack = false;
        yield return new WaitForSeconds(playerStats.AttackSpeed);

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
        if (inputHandler == null ||
            cameraTransform == null ||
            diceVisual == null ||
            playerMovement == null)
        {
            Debug.LogWarning("PlayerActions: Missing Dodge reference.");
            yield break;
        }

        isDodging = true;
        playerMovement.SetDodging(true);

        Vector3 dodgeDirection = GetDodgeDirection();

        // Direction dans le repère local du personnage
        Vector3 localDirection =
            transform.InverseTransformDirection(dodgeDirection);

        localDirection.y = 0f;
        localDirection.Normalize();

        // Détermine l'axe de rotation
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

        Quaternion startRotation = diceVisual.rotation;

        Quaternion targetRotation =
            Quaternion.AngleAxis(
                dodgeRotationAngle,
                worldRotationAxis
            ) * startRotation;

        Vector3 startPosition = rb.position;
        Vector3 targetPosition =
            startPosition + dodgeDirection * dodgeDistance;

        float elapsedTime = 0f;

        while (elapsedTime < dodgeDuration)
        {
            float progress = elapsedTime / dodgeDuration;
            float smoothProgress = Mathf.SmoothStep(0f, 1f, progress);

            rb.MovePosition(
                Vector3.Lerp(startPosition, targetPosition, smoothProgress)
            );

            diceVisual.rotation = Quaternion.Slerp(
                startRotation,
                targetRotation,
                smoothProgress
            );

            elapsedTime += Time.fixedDeltaTime;

            yield return new WaitForFixedUpdate();
        }

        rb.MovePosition(targetPosition);
        diceVisual.rotation = targetRotation;

        playerMovement.SetDodging(false);
        isDodging = false;
    }

    private Vector3 GetDodgeDirection()
    {
        Vector2 input = inputHandler.MoveInput;

        // Sans input : esquive vers l'avant du personnage
        if (input.sqrMagnitude < 0.01f)
            return transform.forward;

        Vector3 cameraForward = cameraTransform.forward;
        Vector3 cameraRight = cameraTransform.right;

        cameraForward.y = 0f;
        cameraRight.y = 0f;

        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 direction =
            cameraForward * input.y +
            cameraRight * input.x;

        return direction.normalized;
    }

    // --------------------------------------------------
    // DEBUG
    // --------------------------------------------------

    private void OnDrawGizmosSelected()
    {
        Vector3 attackCenter =
            transform.position +
            Vector3.up * attackHeight +
            transform.forward * attackRange;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackCenter, attackRadius);
    }
}
