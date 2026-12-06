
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

    private Transform AreaOrigin =>
        spawnAreaOrigin != null ? spawnAreaOrigin : transform;

    /// <summary>
    /// Returns a random position inside the configured spawn area.
    /// The position is calculated on the horizontal XZ plane.
    /// </summary>
    public Vector3 GetRandomSpawnPosition()
    {
        Vector3 localOffset;

        switch (spawnAreaShape)
        {
            case SpawnAreaShape.Circle:
                Vector2 circlePoint =
                    Random.insideUnitCircle * circleRadius;

                localOffset = new Vector3(
                    circlePoint.x,
                    0f,
                    circlePoint.y
                );
                break;

            case SpawnAreaShape.Rectangle:
                localOffset = new Vector3(
                    Random.Range(-rectangleWidth * 0.5f,
                                 rectangleWidth * 0.5f),
                    0f,
                    Random.Range(-rectangleDepth * 0.5f,
                                 rectangleDepth * 0.5f)
                );
                break;

            default:
                localOffset = Vector3.zero;
                break;
        }

        return AreaOrigin.TransformPoint(localOffset);
    }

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

    private void DrawCircleGizmo(Transform origin, float radius)
    {
        const int segments = 64;

        Vector3 previousPoint = origin.TransformPoint(
            new Vector3(radius, 0f, 0f)
        );

        for (int i = 1; i <= segments; i++)
        {
            float angle = (i / (float)segments) * Mathf.PI * 2f;

            Vector3 localPoint = new Vector3(
                Mathf.Cos(angle) * radius,
                0f,
                Mathf.Sin(angle) * radius
            );

            Vector3 currentPoint = origin.TransformPoint(localPoint);

            Gizmos.DrawLine(previousPoint, currentPoint);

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
            Vector3 start = origin.TransformPoint(corners[i]);

            Vector3 end = origin.TransformPoint(
                corners[(i + 1) % corners.Length]
            );

            Gizmos.DrawLine(start, end);
        }
    }
}
