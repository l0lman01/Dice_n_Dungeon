using UnityEngine;
using DiceNDungeon.Combat;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class EnemyProjectile : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody rb;

    [Header("Projectile")]
    [SerializeField] private float speed = 12f;
    [SerializeField] private float damage = 0.5f;
    [SerializeField] private float lifetime = 4f;

    private Transform owner;
    private bool initialized;
    private bool hasHit;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        rb.useGravity = false;
    }

    public void Initialize(
        Transform projectileOwner,
        Vector3 direction,
        float projectileSpeed,
        float projectileDamage,
        float projectileLifetime)
    {
        owner = projectileOwner;

        speed = projectileSpeed;
        damage = projectileDamage;
        lifetime = projectileLifetime;

        direction.Normalize();

        if (direction.sqrMagnitude < 0.001f)
            direction = transform.forward;

        transform.rotation = Quaternion.LookRotation(direction);

        rb.linearVelocity = direction * speed;

        initialized = true;

        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!initialized || hasHit)
            return;

        if (owner != null &&
            other.transform.root == owner.root)
            return;

        IDamageable target =
            other.GetComponentInParent<IDamageable>();

        if (target != null)
        {
            hasHit = true;
            target.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}