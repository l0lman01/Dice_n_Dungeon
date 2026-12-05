using UnityEngine;

namespace DiceNDungeon.Core
{
    /// <summary>Ask the screen fade to reach <see cref="Alpha"/> (0 = clear, 1 = black) in <see cref="Seconds"/>.</summary>
    public readonly struct FadeRequest
    {
        public float Alpha { get; }
        public float Seconds { get; }

        public FadeRequest(float alpha, float seconds)
        {
            Alpha = Mathf.Clamp01(alpha);
            Seconds = Mathf.Max(0f, seconds);
        }

        public override string ToString() => $"alpha {Alpha:F2} in {Seconds:F2}s";
    }

    /// <summary>Event channel for screen fades: gameplay raises it (room transitions), the UI listens and animates.</summary>
    [CreateAssetMenu(menuName = "Dice n Dungeon/Events/Screen Fade Channel", fileName = "ScreenFadeEvent")]
    public class ScreenFadeChannel : EventChannel<FadeRequest>
    {
    }
}
