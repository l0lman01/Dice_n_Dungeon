
using System;
using System.Collections.Generic;
using UnityEngine;

public class BossSummonController : MonoBehaviour
{
    public enum SpawnAreaShape
    {
        Circle,
        Rectangle
    }

    [Header("Spawn Area")]
    [SerializeField] private Transform spawnAreaOrigin;
    [SerializeField]
    private SpawnAreaShape spawnAreaShape =
        SpawnAreaShape.Circle;

    [Header("Circle Settings")]
    [Min(0f)]
    [SerializeField] private float circleRadius = 10f;

    [Header("Rectangle Settings")]
    [Min(0f)]
    [SerializeField] private float rectangleWidth = 20f;

    [Min(0f)]
    [SerializeField] private float rectangleDepth = 12f;

    [Header("Enemy Prefabs")]
    [SerializeField] private GameObject meleeEnemyPrefab;
    [SerializeField] private GameObject magicianEnemyPrefab;
    [SerializeField] private GameObject specialEnemyPrefab;

    [Header("Meteor")]
    [SerializeField] private BossMeteor meteorPrefab;
    [SerializeField] private float impactRadius = 3f;
    [SerializeField] private float impactDamage = 1f;

    [Header("Summoning Settings")]
    [SerializeField, Min(1)] private int minSummonCount = 1;
    [SerializeField, Min(1)] private int maxSummonCount = 20;
    [SerializeField, Min(0f)] private float arrivalWindow = 5f;

    private Transform AreaOrigin =>
        spawnAreaOrigin != null ? spawnAreaOrigin : transform;

    private readonly HashSet<CharacterHealth> livingSummons = new();

    private readonly Dictionary<CharacterHealth, Action>
        deathHandlers = new();

    private bool hasSummoned;
    private bool isSummoning;
    private bool completionRaised;

    public int LivingSummonCount => livingSummons.Count;

    public event Action OnAllSummonsDefeated;

    // --------------------------------------------------
    // SUMMONING
    // --------------------------------------------------

    public void BeginSummoning()
    {
        if (hasSummoned)
            return;

        if (meteorPrefab == null)
        {
            Debug.LogError(
                $"{name}: Meteor prefab is missing."
            );
            return;
        }

        hasSummoned = true;
        isSummoning = true;

        int summonCount = UnityEngine.Random.Range(
        minSummonCount,
        Mathf.Max(minSummonCount, maxSummonCount) + 1
        );

        Debug.Log(
            $"{name}: Summoning {summonCount} enemies."
        );

        for (int i = 0; i < summonCount; i++)
        {
            SpawnSummon();
        }

        isSummoning = false;

        if (livingSummons.Count == 0)
            CompleteSummoning();
    }

    private void SpawnSummon()
    {
        GameObject enemyPrefab = GetRandomEnemyPrefab();

        if (enemyPrefab == null)
        {
            Debug.LogError(
                $"{name}: One or more enemy prefabs are missing."
            );
            return;
        }

        Vector3 landingPosition = GetRandomSpawnPosition();

        GameObject enemy = Instantiate(
            enemyPrefab,
            landingPosition,
            Quaternion.identity
        );

        CharacterHealth health =
            enemy.GetComponent<CharacterHealth>();

        if (health == null)
        {
            Debug.LogError(
                $"{enemy.name}: CharacterHealth is missing."
            );

            Destroy(enemy);
            return;
        }

        Action deathHandler = () =>
            HandleSummonedEnemyDeath(health);

        livingSummons.Add(health);
        deathHandlers.Add(health, deathHandler);

        health.OnDeath += deathHandler;

        float launchDelay = UnityEngine.Random.Range(
            0f,
            arrivalWindow
        );

        BossMeteor meteor = Instantiate(
            meteorPrefab,
            landingPosition,
            Quaternion.identity
        );

        meteor.Initialize(
            enemy,
            landingPosition,
            launchDelay,
            impactRadius,
            impactDamage
        );
    }

    // --------------------------------------------------
    // ENEMY SELECTION
    // --------------------------------------------------

    private GameObject GetRandomEnemyPrefab()
    {
        float roll = UnityEngine.Random.value;

        if (roll < 0.50f)
            return meleeEnemyPrefab;

        if (roll < 0.75f)
            return magicianEnemyPrefab;

        return specialEnemyPrefab;
    }

    // --------------------------------------------------
    // ENEMY DEATH TRACKING
    // --------------------------------------------------

    private void HandleSummonedEnemyDeath(
        CharacterHealth health)
    {
        if (!livingSummons.Remove(health))
            return;

        if (deathHandlers.TryGetValue(
            health,
            out Action handler))
        {
            health.OnDeath -= handler;
            deathHandlers.Remove(health);
        }

        Debug.Log(
            $"{name}: Summoned enemy defeated. " +
            $"{livingSummons.Count} remaining."
        );

        if (!isSummoning && livingSummons.Count == 0)
            CompleteSummoning();
    }

    private void CompleteSummoning()
    {
        if (completionRaised)
            return;

        completionRaised = true;

        Debug.Log(
            $"{name}: All summoned enemies defeated."
        );

        OnAllSummonsDefeated?.Invoke();
    }

    private void OnDestroy()
    {
        foreach (var pair in deathHandlers)
        {
            if (pair.Key != null)
                pair.Key.OnDeath -= pair.Value;
        }

        deathHandlers.Clear();
        livingSummons.Clear();
    }

    // --------------------------------------------------
    // SPAWN POSITION
    // --------------------------------------------------

    public Vector3 GetRandomSpawnPosition()
    {
        Vector3 localOffset;

        switch (spawnAreaShape)
        {
            case SpawnAreaShape.Circle:

                Vector2 circlePoint =
                    UnityEngine.Random.insideUnitCircle *
                    circleRadius;

                localOffset = new Vector3(
                    circlePoint.x,
                    0f,
                    circlePoint.y
                );

                break;

            case SpawnAreaShape.Rectangle:

                localOffset = new Vector3(
                    UnityEngine.Random.Range(
                        -rectangleWidth * 0.5f,
                        rectangleWidth * 0.5f
                    ),
                    0f,
                    UnityEngine.Random.Range(
                        -rectangleDepth * 0.5f,
                        rectangleDepth * 0.5f
                    )
                );

                break;

            default:

                localOffset = Vector3.zero;
                break;
        }

        // Fix: AreaOrigin defaults to the boss, which rises 8 m in phase 2, so summons spawned in the air
        // (SpecialEnemy freezes its Y position and stayed up there, out of reach: phase 2 never ended).
        // Snap the point to the first static, non-trigger surface below it.
        Vector3 point = AreaOrigin.TransformPoint(localOffset);
        float best = float.NegativeInfinity;
        foreach (RaycastHit hit in Physics.RaycastAll(point + Vector3.up * 2f, Vector3.down, 60f, ~0, QueryTriggerInteraction.Ignore))
        {
            if (hit.rigidbody != null) continue; // characters, boss, projectiles
            if (hit.point.y > best) best = hit.point.y;
        }
        if (!float.IsNegativeInfinity(best)) point.y = best;
        return point;
    }

    // --------------------------------------------------
    // GIZMOS
    // --------------------------------------------------

    private void OnDrawGizmosSelected()
    {
        Transform origin = AreaOrigin;

        if (spawnAreaShape == SpawnAreaShape.Circle)
        {
            DrawCircleGizmo(origin, circleRadius);
        }
        else
        {
            DrawRectangleGizmo(
                origin,
                rectangleWidth,
                rectangleDepth
            );
        }
    }

    private void DrawCircleGizmo(
        Transform origin,
        float radius)
    {
        const int segments = 64;

        Vector3 previousPoint = origin.TransformPoint(
            new Vector3(radius, 0f, 0f)
        );

        for (int i = 1; i <= segments; i++)
        {
            float angle =
                (i / (float)segments) * Mathf.PI * 2f;

            Vector3 localPoint = new Vector3(
                Mathf.Cos(angle) * radius,
                0f,
                Mathf.Sin(angle) * radius
            );

            Vector3 currentPoint =
                origin.TransformPoint(localPoint);

            Gizmos.DrawLine(
                previousPoint,
                currentPoint
            );

            previousPoint = currentPoint;
        }
    }

    private void DrawRectangleGizmo(
        Transform origin,
        float width,
        float depth)
    {
        float halfWidth = width * 0.5f;
        float halfDepth = depth * 0.5f;

        Vector3[] corners =
        {
            new Vector3(-halfWidth, 0f, -halfDepth),
            new Vector3( halfWidth, 0f, -halfDepth),
            new Vector3( halfWidth, 0f,  halfDepth),
            new Vector3(-halfWidth, 0f,  halfDepth)
        };

        for (int i = 0; i < corners.Length; i++)
        {
            Vector3 start =
                origin.TransformPoint(corners[i]);

            Vector3 end = origin.TransformPoint(
                corners[(i + 1) % corners.Length]
            );

            Gizmos.DrawLine(start, end);
        }
    }
}
