
using UnityEngine;

public class EnemyAnimationController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;

    private static readonly int IsMovingHash =
        Animator.StringToHash("IsMoving");

    private static readonly int AttackHash =
        Animator.StringToHash("Attack");

    private static readonly int ProjectileHash =
        Animator.StringToHash("Projectile");

    private static readonly int CastingHash =
        Animator.StringToHash("Casting");

    private static readonly int IsCastingHash =
    Animator.StringToHash("IsCasting");

    private void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (animator == null)
        {
            Debug.LogError(
                $"{name}: EnemyAnimationController could not find an Animator.",
                this
            );
        }
    }

    public void SetMoving(bool isMoving)
    {
        if (animator == null)
            return;

        animator.SetBool(IsMovingHash, isMoving);
    }

    public void PlayAttack()
    {
        if (animator == null)
            return;

        animator.SetTrigger(AttackHash);
    }

    public void PlayProjectile()
    {
        if (animator == null)
            return;

        animator.SetTrigger(ProjectileHash);
    }

    public void PlayCasting()
    {
        if (animator == null)
            return;

        animator.SetTrigger(CastingHash);
    }

    public void SetCasting(bool isCasting)
    {
        if (animator == null)
            return;

        animator.SetBool(IsCastingHash, isCasting);
    }
}
