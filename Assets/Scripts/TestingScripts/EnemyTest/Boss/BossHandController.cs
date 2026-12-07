
using System.Collections;
using UnityEngine;

public class BossHandController : MonoBehaviour
{
    private enum AttackSequence
    {
        SingleSlam,
        DoubleSlam,
        TwinSlam,
        HandSweep
    }

    [Header("Hands")]
    [SerializeField] private BossHand leftHand;
    [SerializeField] private BossHand rightHand;

    [Header("Target")]
    [SerializeField] private Transform playerTarget;

    [Header("Attack Range")]
    [SerializeField] private float attackRange = 7f;

    [Header("Attack Weights")]
    [Min(0f)]
    [SerializeField] private float singleSlamWeight = 40f;

    [Min(0f)]
    [SerializeField] private float doubleSlamWeight = 25f;

    [Min(0f)]
    [SerializeField] private float twinSlamWeight = 20f;

    [Header("Timing")]
    [SerializeField] private float delayBetweenAttacks = 1.5f;
    [SerializeField] private float delayBetweenDoubleSlams = 0.5f;

    [Min(0f)]
    [SerializeField] private float handSweepWeight = 15f;

    private AttackSequence? previousSequence;
    private Coroutine attackRoutine;
    private bool isActive;

    public void StartAttacks()
    {
        if (isActive)
            return;

        // Fix: find the player by tag when no target is set (boss placed in a generated room).
        if (playerTarget == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerTarget = player.transform;
        }

        if (leftHand == null || rightHand == null || playerTarget == null)
        {
            Debug.LogWarning("BossHandController: Missing references.", this);
            return;
        }

        isActive = true;
        attackRoutine = StartCoroutine(AttackLoop());
    }

    public void StopAttacks()
    {
        isActive = false;

        if (attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
            attackRoutine = null;
        }

        // Fix: null checks (StopAttacks is also called on death / phase change).
        if (leftHand != null) leftHand.ResetHand();
        if (rightHand != null) rightHand.ResetHand();
    }

    private IEnumerator AttackLoop()
    {
        while (isActive)
        {
            // Attend que le joueur soit suffisamment proche.
            while (isActive &&
                   Vector3.Distance(transform.position, playerTarget.position) > attackRange)
            {
                yield return null;
            }

            if (!isActive)
                yield break;

            AttackSequence selectedSequence = ChooseAttackSequence();

            yield return ExecuteAttack(selectedSequence);

            yield return new WaitForSeconds(delayBetweenAttacks);
        }
    }

    private AttackSequence ChooseAttackSequence()
    {
        float[] weights =
        {
        singleSlamWeight,
        doubleSlamWeight,
        twinSlamWeight,
        handSweepWeight
    };

        AttackSequence[] sequences =
        {
        AttackSequence.SingleSlam,
        AttackSequence.DoubleSlam,
        AttackSequence.TwinSlam,
        AttackSequence.HandSweep
    };

        float totalWeight = 0f;

        for (int i = 0; i < weights.Length; i++)
        {
            if (previousSequence == sequences[i])
                continue;

            totalWeight += weights[i];
        }

        // Si aucune autre séquence n'est disponible,
        // on autorise une répétition.
        if (totalWeight <= 0f)
        {
            for (int i = 0; i < weights.Length; i++)
                totalWeight += weights[i];
        }

        if (totalWeight <= 0f)
            return AttackSequence.SingleSlam;

        float roll = Random.Range(0f, totalWeight);

        for (int i = 0; i < weights.Length; i++)
        {
            if (previousSequence == sequences[i])
                continue;

            roll -= weights[i];

            if (roll < 0f)
            {
                previousSequence = sequences[i];
                return sequences[i];
            }
        }

        return AttackSequence.SingleSlam;
    }

    private IEnumerator ExecuteAttack(AttackSequence sequence)
    {
        switch (sequence)
        {
            case AttackSequence.SingleSlam:
                yield return ExecuteSingleSlam();
                break;

            case AttackSequence.DoubleSlam:
                yield return ExecuteDoubleSlam();
                break;

            case AttackSequence.TwinSlam:
                yield return ExecuteTwinSlam();
                break;

            case AttackSequence.HandSweep:
                yield return ExecuteHandSweep();
                break;
        }
    }

    private IEnumerator ExecuteSingleSlam()
    {
        BossHand selectedHand =
            Random.value < 0.5f ? leftHand : rightHand;

        yield return selectedHand.PerformSlam(playerTarget.position);
    }

    private IEnumerator ExecuteDoubleSlam()
    {
        BossHand firstHand =
            Random.value < 0.5f ? leftHand : rightHand;

        BossHand secondHand =
            firstHand == leftHand ? rightHand : leftHand;

        // Première frappe.
        yield return firstHand.PerformSlam(playerTarget.position);

        yield return new WaitForSeconds(delayBetweenDoubleSlams);

        // Deuxième frappe : récupère la nouvelle position du joueur.
        yield return secondHand.PerformSlam(playerTarget.position);
    }

    private IEnumerator ExecuteTwinSlam()
    {
        Vector3 targetPosition = playerTarget.position;

        // Les deux mains commencent leur attaque simultanément.
        StartCoroutine(leftHand.PerformSlam(targetPosition));
        StartCoroutine(rightHand.PerformSlam(targetPosition));

        // Attend que les deux attaques soient terminées.
        while (leftHand.IsAttacking || rightHand.IsAttacking)
            yield return null;
    }

    private IEnumerator ExecuteHandSweep()
    {
        BossHand selectedHand =
            Random.value < 0.5f ? leftHand : rightHand;

        Vector3 sweepDirection = transform.right;

        yield return selectedHand.PerformSweep(
            playerTarget.position,
            sweepDirection
        );
    }

    private void OnDisable()
    {
        StopAttacks();
    }
}
