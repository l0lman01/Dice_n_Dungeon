using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossMeteor : MonoBehaviour
{
    [Header("Fall Settings")]
    [SerializeField] private float fallHeight = 15f;
    [SerializeField] private float fallDuration = 1.5f;

    [Header("Impact Settings")]
    [SerializeField] private float impactRadius = 3f;
    [SerializeField] private float impactDamage = 1f;
    [SerializeField] private string playerTag = "Player";

    [Header("Visual Effects")]
    [SerializeField] private GameObject groundTelegraphPrefab;
    [SerializeField] private GameObject impactEffectPrefab;

    private GameObject summonedEnemy;
    private Transform telegraphInstance;

    private EnemyMovement enemyMovement;
    private Rigidbody enemyRigidbody;

    private readonly List<Behaviour> enemyAI = new();
    private readonly List<bool> previousAIStates = new();

    private Vector3 landingPosition;

    private bool initialized;
    private bool hasLanded;

    private bool previousIsKinematic;
    private bool previousUseGravity;

    public event Action<GameObject> OnEnemyLanded;

    // --------------------------------------------------
    // INITIALIZATION
    // --------------------------------------------------

    public void Initialize(
        GameObject enemy,
        Vector3 targetPosition,
        float launchDelay,
        float radius,
        float damage)
    {
        if (initialized || enemy == null)
            return;

        initialized = true;

        summonedEnemy = enemy;
        landingPosition = targetPosition;

        impactRadius = radius;
        impactDamage = damage;

        PrepareEnemy();

        transform.position =
        landingPosition + Vector3.up * fallHeight;

        // Place l'ennemi au départ de la chute.
        summonedEnemy.transform.position = transform.position;

        // Attache l'ennemi à la météorite.
        summonedEnemy.transform.SetParent(transform, true);

        CreateGroundTelegraph();

        StartCoroutine(FallRoutine(launchDelay));
    }

    // --------------------------------------------------
    // ENEMY PREPARATION
    // --------------------------------------------------

    private void PrepareEnemy()
    {
        enemyMovement =
            summonedEnemy.GetComponent<EnemyMovement>();

        enemyRigidbody =
            summonedEnemy.GetComponent<Rigidbody>();

        if (enemyMovement != null)
            enemyMovement.SetMovementLocked(true);

        if (enemyRigidbody != null)
        {
            previousIsKinematic = enemyRigidbody.isKinematic;
            previousUseGravity = enemyRigidbody.useGravity;

            enemyRigidbody.isKinematic = true;
            enemyRigidbody.useGravity = false;
        }

        DisableEnemyAI<MeleeAI>();
        DisableEnemyAI<RangedAI>();
        DisableEnemyAI<SpecialAI>();
    }

    private void DisableEnemyAI<T>() where T : Behaviour
    {
        T ai = summonedEnemy.GetComponent<T>();

        if (ai == null)
            return;

        enemyAI.Add(ai);
        previousAIStates.Add(ai.enabled);

        ai.enabled = false;
    }

    // --------------------------------------------------
    // TELEGRAPH
    // --------------------------------------------------

    private void CreateGroundTelegraph()
    {
        if (groundTelegraphPrefab == null)
            return;

        GameObject instance = Instantiate(
            groundTelegraphPrefab,
            landingPosition,
            Quaternion.identity
        );

        telegraphInstance = instance.transform;

        telegraphInstance.localScale = new Vector3(
            impactRadius * 2f,
            telegraphInstance.localScale.y,
            impactRadius * 2f
        );
    }

    // --------------------------------------------------
    // FALL
    // --------------------------------------------------

    private IEnumerator FallRoutine(float launchDelay)
    {
        if (launchDelay > 0f)
            yield return new WaitForSeconds(launchDelay);

        float elapsed = 0f;

        Vector3 startPosition = transform.position;
        Vector3 endPosition = landingPosition;

        while (elapsed < fallDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / fallDuration
            );

            transform.position = Vector3.Lerp(
                startPosition,
                endPosition,
                progress
            );

            yield return null;
        }

        transform.position = endPosition;

        Land();
    }

    // --------------------------------------------------
    // IMPACT
    // --------------------------------------------------

    private void Land()
    {
        if (hasLanded)
            return;

        hasLanded = true;

        if (telegraphInstance != null)
            Destroy(telegraphInstance.gameObject);

        if (impactEffectPrefab != null)
        {
            Instantiate(
                impactEffectPrefab,
                landingPosition,
                Quaternion.identity
            );
        }

        DamagePlayer();

        ReleaseEnemy();

        OnEnemyLanded?.Invoke(summonedEnemy);

        Destroy(gameObject);
    }

    // --------------------------------------------------
    // PLAYER DAMAGE
    // --------------------------------------------------

    private void DamagePlayer()
    {
        Collider[] colliders = Physics.OverlapSphere(
            landingPosition,
            impactRadius
        );

        HashSet<CharacterHealth> damagedPlayers = new();

        foreach (Collider col in colliders)
        {
            CharacterHealth health =
                col.GetComponentInParent<CharacterHealth>();

            if (health == null)
                continue;

            if (!health.CompareTag(playerTag))
                continue;

            if (!damagedPlayers.Add(health))
                continue;

            health.TakeDamage(impactDamage);
        }
    }

    // --------------------------------------------------
    // ENEMY RELEASE
    // --------------------------------------------------

    private void ReleaseEnemy()
    {
        if (summonedEnemy == null)
            return;

        summonedEnemy.transform.SetParent(null, true);
        summonedEnemy.transform.position = landingPosition;

        if (enemyRigidbody != null)
        {
            enemyRigidbody.position = landingPosition;

            enemyRigidbody.isKinematic = previousIsKinematic;
            enemyRigidbody.useGravity = previousUseGravity;
        }

        if (enemyMovement != null)
            enemyMovement.SetMovementLocked(false);

        for (int i = 0; i < enemyAI.Count; i++)
        {
            if (enemyAI[i] != null)
                enemyAI[i].enabled = previousAIStates[i];
        }
    }

    // --------------------------------------------------
    // DEBUG
    // --------------------------------------------------

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            landingPosition,
            impactRadius
        );
    }
}
