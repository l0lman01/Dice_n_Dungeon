using System;

namespace DiceNDungeon.Audio
{
    /// <summary>
    /// Randomization rules for sound effects (pure C#, tested). The caller passes the random numbers (0..1).
    /// </summary>
    public static class SoundVariation
    {
        /// <summary>
        /// Picks a clip index, never the same as <paramref name="lastIndex"/> when there is a choice,
        /// so repeated hits don't sound like a machine gun. Returns -1 when there is no clip.
        /// </summary>
        public static int PickClip(int clipCount, int lastIndex, double roll01)
        {
            if (clipCount <= 0) return -1;
            if (clipCount == 1) return 0;

            bool skipLast = lastIndex >= 0 && lastIndex < clipCount;
            int candidates = skipLast ? clipCount - 1 : clipCount;
            int pick = Math.Min((int)(Math.Clamp(roll01, 0.0, 1.0) * candidates), candidates - 1);
            if (skipLast && pick >= lastIndex) pick++; // jump over the last clip
            return pick;
        }

        /// <summary>Pitch between min and max (1 = original pitch).</summary>
        public static float Pitch(float min, float max, double roll01) =>
            min + (max - min) * (float)Math.Clamp(roll01, 0.0, 1.0);

        /// <summary>
        /// True if at least <paramref name="minInterval"/> seconds passed since the last play.
        /// A clock that went back (new Play Mode session) always allows.
        /// </summary>
        public static bool CanPlay(float now, float lastPlayed, float minInterval) =>
            now < lastPlayed || now - lastPlayed >= minInterval;
    }
}
