
using System.Collections;
using UnityEngine;

public class BossHand : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float preparationHeight = 1.5f;
    [SerializeField] private float preparationDuration = 0.4f;
    [SerializeField] private float attackDuration = 0.2f;
    [SerializeField] private float recoveryDuration = 0.4f;

    [Header("Attack")]
    [SerializeField] private float attackDamage = 1f;
    [SerializeField] private float attackRadius = 1.5f;
    [SerializeField] private LayerMask playerLayer;

    [Header("Sweep")]
    [SerializeField] private float sweepWidth = 6f;
    [SerializeField] private float sweepDuration = 0.6f;

    private Vector3 restingPosition;
    private Quaternion restingRotation;
    private bool isAttacking;

    public bool IsAttacking => isAttacking;

    private void Awake()
    {
        restingPosition = transform.localPosition;
        restingRotation = transform.localRotation;
    }

    public IEnumerator PerformSlam(Vector3 targetWorldPosition)
    {
        if (isAttacking)
            yield break;

        isAttacking = true;

        Vector3 raisedPosition =
            restingPosition + Vector3.up * preparationHeight;

        yield return MoveHand(raisedPosition, preparationDuration);

        Vector3 impactLocalPosition = WorldToLocalPosition(targetWorldPosition);
        impactLocalPosition.y = restingPosition.y;

        yield return MoveHand(impactLocalPosition, attackDuration);

        DealDamageAtPosition(transform.position);

        yield return MoveHand(restingPosition, recoveryDuration);

        transform.localRotation = restingRotation;
        isAttacking = false;
    }

    public IEnumerator PerformSweep(
        Vector3 targetWorldPosition,
        Vector3 sweepDirection)
    {
        if (isAttacking)
            yield break;

        isAttacking = true;

        sweepDirection.y = 0f;

        if (sweepDirection.sqrMagnitude < 0.001f)
            sweepDirection = transform.right;

        sweepDirection.Normalize();

        // La main se soulève avant de commencer son balayage.
        Vector3 raisedPosition =
            restingPosition + Vector3.up * preparationHeight;

        yield return MoveHand(raisedPosition, preparationDuration);

        // Le balayage commence d'un côté de la cible.
        Vector3 startWorldPosition =
            targetWorldPosition - sweepDirection * (sweepWidth * 0.5f);

        Vector3 endWorldPosition =
            targetWorldPosition + sweepDirection * (sweepWidth * 0.5f);

        Vector3 startLocalPosition = WorldToLocalPosition(startWorldPosition);
        Vector3 endLocalPosition = WorldToLocalPosition(endWorldPosition);

        startLocalPosition.y = restingPosition.y;
        endLocalPosition.y = restingPosition.y;

        yield return MoveHand(startLocalPosition, 0.15f);

        Vector3 actualStart = transform.position;

        // La main traverse la zone ciblée.
        yield return MoveHand(endLocalPosition, sweepDuration);

        Vector3 actualEnd = transform.position;

        DealSweepDamage(actualStart, actualEnd);

        yield return MoveHand(restingPosition, recoveryDuration);

        transform.localRotation = restingRotation;
        isAttacking = false;
    }

    private Vector3 WorldToLocalPosition(Vector3 worldPosition)
    {
        if (transform.parent == null)
            return worldPosition;

        return transform.parent.InverseTransformPoint(worldPosition);
    }

    private IEnumerator MoveHand(Vector3 destination, float duration)
    {
        Vector3 startPosition = transform.localPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float progress = duration > 0f ? elapsed / duration : 1f;
            float smoothProgress = Mathf.SmoothStep(0f, 1f, progress);

            transform.localPosition =
                Vector3.Lerp(startPosition, destination, smoothProgress);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = destination;
    }

    private void DealDamageAtPosition(Vector3 position)
    {
        Collider[] hits = Physics.OverlapSphere(
            position,
            attackRadius,
            playerLayer
        );

        ApplyDamage(hits);
    }

    private void DealSweepDamage(Vector3 start, Vector3 end)
    {
        Collider[] hits = Physics.OverlapCapsule(
            start,
            end,
            attackRadius,
            playerLayer
        );

        ApplyDamage(hits);
    }

    private void ApplyDamage(Collider[] hits)
    {
        foreach (Collider hit in hits)
        {
            CharacterHealth health =
                hit.GetComponentInParent<CharacterHealth>();

            if (health != null)
            {
                health.TakeDamage(attackDamage);
                break;
            }
        }
    }

    public void ResetHand()
    {
        StopAllCoroutines();

        transform.localPosition = restingPosition;
        transform.localRotation = restingRotation;

        isAttacking = false;
    }
}
