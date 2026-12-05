using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DiceNDungeon.Combat;

public class GroundSpell : MonoBehaviour
{
    [Header("Visuals")]
    [SerializeField] private GameObject telegraphVisual;
    [SerializeField] private GameObject eruptionVisual;

    [Header("Damage")]
    [SerializeField] private LayerMask targetLayers;

    [Header("Cleanup")]
    [SerializeField] private float eruptionVisualDuration = 0.5f;

    private void Awake()
    {
        if (telegraphVisual != null)
            telegraphVisual.SetActive(true);

        if (eruptionVisual != null)
            eruptionVisual.SetActive(false);
    }

    public IEnumerator Execute(
        Transform target,
        Transform owner,
        float trackingDuration,
        float castDuration,
        float radius,
        float damage)
    {
        // --------------------------------------
        // 1. TRACKING
        // --------------------------------------

        float elapsed = 0f;

        while (elapsed < trackingDuration)
        {
            if (target != null)
            {
                transform.position = target.position;
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        // La position actuelle devient définitive.
        Vector3 lockedPosition = transform.position;

        // --------------------------------------
        // 2. CASTING
        // --------------------------------------

        yield return new WaitForSeconds(castDuration);

        // --------------------------------------
        // 3. EXPLOSION
        // --------------------------------------

        transform.position = lockedPosition;

        if (telegraphVisual != null)
            telegraphVisual.SetActive(false);

        if (eruptionVisual != null)
            eruptionVisual.SetActive(true);

        ApplyAreaDamage(lockedPosition, owner, radius, damage);

        // --------------------------------------
        // 4. CLEANUP
        // --------------------------------------

        yield return new WaitForSeconds(eruptionVisualDuration);

        Destroy(gameObject);
    }

    private void ApplyAreaDamage(
        Vector3 position,
        Transform owner,
        float radius,
        float damage)
    {
        Collider[] hits = Physics.OverlapSphere(
            position,
            radius,
            targetLayers,
            QueryTriggerInteraction.Ignore
        );

        HashSet<IDamageable> damagedTargets = new();

        foreach (Collider hit in hits)
        {
            IDamageable damageable =
                hit.GetComponentInParent<IDamageable>();

            if (damageable == null ||
                damagedTargets.Contains(damageable))
                continue;

            Component damageableComponent = damageable as Component;

            if (damageableComponent != null &&
                owner != null &&
                damageableComponent.transform.root == owner.root)
                continue;

            damagedTargets.Add(damageable);
            damageable.TakeDamage(damage);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 2f);
    }
}