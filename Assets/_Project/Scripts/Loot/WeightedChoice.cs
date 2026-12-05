using System;
using System.Collections.Generic;

namespace DiceNDungeon.Loot
{
    /// <summary>
    /// Weighted random helpers (pure C#, tested). The caller passes the random number (0..1),
    /// so the same roll always gives the same result: easy to test and to seed.
    /// </summary>
    public static class WeightedChoice
    {
        /// <summary>
        /// Picks an index with probability weight / total. Zero, negative, NaN and infinite weights are never picked.
        /// Returns -1 when no weight is positive.
        /// </summary>
        /// <param name="roll01">Random number in [0, 1] (1 is accepted).</param>
        public static int Pick(IReadOnlyList<float> weights, double roll01)
        {
            double total = Total(weights);
            if (total <= 0.0) return -1;

            double target = Math.Clamp(roll01, 0.0, 1.0) * total;
            int lastPositive = -1;
            double cumulative = 0.0;
            for (int i = 0; i < weights.Count; i++)
            {
                if (!IsUsable(weights[i])) continue;
                lastPositive = i;
                cumulative += weights[i];
                if (target < cumulative) return i;
            }
            return lastPositive; // roll01 == 1
        }

        /// <summary>Probability (0..1) that <see cref="Pick"/> returns <paramref name="index"/>.</summary>
        public static float Chance(IReadOnlyList<float> weights, int index)
        {
            double total = Total(weights);
            if (total <= 0.0 || index < 0 || index >= weights.Count || !IsUsable(weights[index])) return 0f;
            return (float)(weights[index] / total);
        }

        /// <summary>Uniform integer in [min, max] (both inclusive), never negative. Max below min gives min.</summary>
        public static int Count(int min, int max, double roll01)
        {
            min = Math.Max(0, min);
            max = Math.Max(min, max);
            int span = max - min + 1;
            int offset = (int)(Math.Clamp(roll01, 0.0, 1.0) * span);
            return min + Math.Min(offset, span - 1);
        }

        /// <summary>Positive and finite: NaN, infinity, zero and negative weights are never picked.</summary>
        private static bool IsUsable(float weight) => weight > 0f && !float.IsInfinity(weight);

        private static double Total(IReadOnlyList<float> weights)
        {
            double total = 0.0;
            for (int i = 0; i < weights.Count; i++)
            {
                if (IsUsable(weights[i])) total += weights[i];
            }
            return total;
        }
    }
}
