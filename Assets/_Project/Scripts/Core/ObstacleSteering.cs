using System;
using UnityEngine;

namespace DiceNDungeon.Core
{
    /// <summary>
    /// Simple wall avoidance without a NavMesh (pure C#): among directions sampled around the wanted one, picks the free
    /// direction closest to it, slightly preferring the previous choice so the walker doesn't jitter along a wall.
    /// The caller measures free distance per direction (e.g. a SphereCast against walls).
    /// </summary>
    public static class ObstacleSteering
    {
        private const float KeepPreviousWeight = 0.35f; // bias toward the last direction (0 = none)

        /// <param name="desired">Wanted direction on the ground plane (normalized).</param>
        /// <param name="previous">Direction chosen last time (zero if none).</param>
        /// <param name="clearance">Free distance in a direction, in meters.</param>
        /// <param name="probeDistance">Distance that counts as "free", in meters.</param>
        /// <param name="samples">Number of directions tried around the circle.</param>
        /// <returns>The direction to walk (normalized), or the most open one if every direction is blocked.</returns>
        public static Vector3 Choose(Vector3 desired, Vector3 previous, Func<Vector3, float> clearance,
                                     float probeDistance, int samples = 16)
        {
            if (desired.sqrMagnitude < 1e-6f) return Vector3.zero;
            desired.y = 0f;
            desired.Normalize();
            if (clearance(desired) >= probeDistance) return desired;

            Vector3 best = desired, mostOpen = desired;
            float bestScore = float.NegativeInfinity, mostOpenDistance = float.NegativeInfinity;
            for (int i = 1; i < samples; i++)
            {
                Vector3 direction = Quaternion.AngleAxis(360f * i / samples, Vector3.up) * desired;
                float free = clearance(direction);
                if (free > mostOpenDistance)
                {
                    mostOpenDistance = free;
                    mostOpen = direction;
                }
                if (free < probeDistance) continue;

                float score = Vector3.Dot(direction, desired) + KeepPreviousWeight * Vector3.Dot(direction, previous);
                if (score > bestScore)
                {
                    bestScore = score;
                    best = direction;
                }
            }
            return float.IsNegativeInfinity(bestScore) ? mostOpen : best;
        }
    }
}
