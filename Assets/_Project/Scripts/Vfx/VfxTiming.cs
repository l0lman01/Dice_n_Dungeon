using UnityEngine;

namespace DiceNDungeon.Vfx
{
    /// <summary>Small pure helpers for visual effects (tested).</summary>
    public static class VfxTiming
    {
        /// <summary>
        /// Seconds until a particle system has surely finished: duration + start delay + particle lifetime.
        /// Infinite for a looping system (it only ends when stopped).
        /// </summary>
        public static float TotalLifetime(bool loop, float duration, float maxStartDelay, float maxLifetime)
        {
            if (loop) return float.PositiveInfinity;
            return Mathf.Max(0f, duration) + Mathf.Max(0f, maxStartDelay) + Mathf.Max(0f, maxLifetime);
        }

        /// <summary>Multiplies a color by a tint (white = unchanged), channel by channel, alpha included.</summary>
        public static Color Tint(Color color, Color tint) => color * tint;
    }
}
