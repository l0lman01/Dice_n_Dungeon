
using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;

    private static readonly int IsMovingHash =
        Animator.StringToHash("IsMoving");

    private static readonly int Attack1Hash =
        Animator.StringToHash("Attack1");

    private static readonly int Attack2Hash =
        Animator.StringToHash("Attack2");

    private bool useFirstAttack = true;

    public void PlayAttack()
    {
        if (animator == null)
            return;

        if (useFirstAttack)
            animator.SetTrigger(Attack1Hash);
        else
            animator.SetTrigger(Attack2Hash);

        useFirstAttack = !useFirstAttack;
    }

    private void Awake()
    {
        if (animator == null)
            Debug.LogError(
                "PlayerAnimationController: Animator reference is missing.",
                this
            );
    }

    public void SetMoving(bool isMoving)
    {
        if (animator == null)
            return;

        animator.SetBool(IsMovingHash, isMoving);
    }

    public void PlayAttack1()
    {
        if (animator == null)
            return;

        animator.SetTrigger(Attack1Hash);
    }

    public void PlayAttack2()
    {
        if (animator == null)
            return;

        animator.SetTrigger(Attack2Hash);
    }
}
