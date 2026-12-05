using DiceNDungeon.Player;
using UnityEngine;

namespace DiceNDungeon.Loot
{
    /// <summary>
    /// Base of every loot effect (heal, stat boost...). To add a new kind of loot, subclass this in one new file
    /// with a [CreateAssetMenu] and implement <see cref="TryApply"/>; nothing else needs to change.
    /// Effects are shared assets: never store per-player state in fields (use context.Host for timers).
    /// </summary>
    public abstract class LootEffect : ScriptableObject
    {
        /// <summary>Applies the effect to the player who touched the pickup.</summary>
        /// <returns>False if it had no use (e.g. heal at full HP), so the pickup can stay on the ground.</returns>
        public abstract bool TryApply(PlayerContext context);
    }
}
