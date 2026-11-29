using System;

namespace DiceNDungeon.Core
{
    /// <summary>
    /// Numbers shown on the end-of-run screens (game over, victory). Pure C#: the owner feeds it
    /// events (a roll landed) and the final time, the screens read and format it.
    /// </summary>
    public class RunStats
    {
        public int Rolls { get; private set; }
        public float Seconds { get; private set; }

        public void RecordRoll() => Rolls++;

        /// <summary>Stores the run duration in seconds (negative values count as 0).</summary>
        public void Finish(float seconds) => Seconds = Math.Max(0f, seconds);

        /// <summary>"m:ss" under an hour, "h:mm:ss" above. Fractions of a second are dropped.</summary>
        public static string FormatTime(float seconds)
        {
            int total = (int)Math.Floor(Math.Max(0f, seconds));
            int hours = total / 3600;
            int minutes = total / 60 % 60;
            int secs = total % 60;
            return hours > 0 ? $"{hours}:{minutes:00}:{secs:00}" : $"{minutes}:{secs:00}";
        }
    }
}
