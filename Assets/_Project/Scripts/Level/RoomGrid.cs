using System.Collections.Generic;
using UnityEngine;

namespace DiceNDungeon.Level
{
    /// <summary>Two rooms next to each other on the grid; <see cref="Direction"/> goes from A to B (one axis, length 1).</summary>
    public readonly struct RoomNeighbours
    {
        public readonly int A;
        public readonly int B;
        public readonly Vector2Int Direction;

        public RoomNeighbours(int a, int b, Vector2Int direction)
        {
            A = a;
            B = b;
            Direction = direction;
        }
    }

    /// <summary>
    /// Pure C#: finds which rooms of a grid layout (e.g. the MapMaker's) are neighbours, from their positions only.
    /// Positions are world X/Z; the grid step is the smallest gap between two rooms along an axis.
    /// </summary>
    public static class RoomGrid
    {
        /// <summary>Smallest distance between two positions along X or Z (ignoring gaps under <paramref name="tolerance"/>), 0 if none.</summary>
        public static float FindStep(IReadOnlyList<Vector2> positions, float tolerance = 0.5f)
        {
            float step = float.MaxValue;
            for (int i = 0; i < positions.Count; i++)
                for (int j = i + 1; j < positions.Count; j++)
                {
                    Vector2 d = positions[j] - positions[i];
                    float dx = Mathf.Abs(d.x), dy = Mathf.Abs(d.y);
                    if (dy <= tolerance && dx > tolerance) step = Mathf.Min(step, dx);
                    if (dx <= tolerance && dy > tolerance) step = Mathf.Min(step, dy);
                }
            return step == float.MaxValue ? 0f : step;
        }

        /// <summary>Every pair of positions exactly one <paramref name="step"/> apart along X or Z (each pair once, A &lt; B).</summary>
        public static List<RoomNeighbours> Neighbours(IReadOnlyList<Vector2> positions, float step, float tolerance = 0.5f)
        {
            var result = new List<RoomNeighbours>();
            if (step <= 0f) return result;
            for (int i = 0; i < positions.Count; i++)
                for (int j = i + 1; j < positions.Count; j++)
                {
                    Vector2 d = positions[j] - positions[i];
                    if (Mathf.Abs(d.y) <= tolerance && Mathf.Abs(Mathf.Abs(d.x) - step) <= tolerance)
                        result.Add(new RoomNeighbours(i, j, new Vector2Int(d.x > 0f ? 1 : -1, 0)));
                    else if (Mathf.Abs(d.x) <= tolerance && Mathf.Abs(Mathf.Abs(d.y) - step) <= tolerance)
                        result.Add(new RoomNeighbours(i, j, new Vector2Int(0, d.y > 0f ? 1 : -1)));
                }
            return result;
        }

        /// <summary>Short name of a direction for IDs: E, W, N (+Z) or S.</summary>
        public static string DirectionName(Vector2Int direction) =>
            direction.x > 0 ? "E" : direction.x < 0 ? "W" : direction.y > 0 ? "N" : "S";
    }
}
