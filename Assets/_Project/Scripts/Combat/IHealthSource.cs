using System;

namespace DiceNDungeon.Combat
{
    /// <summary>
    /// Read-only view of a character's health, for UI and game flow. Implemented by <see cref="Health"/>, and by
    /// adapters for other health components (e.g. CharacterHealthSource on the teammate player prefab).
    /// </summary>
    public interface IHealthSource
    {
        float Current { get; }
        float Max { get; }
        bool IsDead { get; }

        /// <summary>Raised once when health reaches zero.</summary>
        event Action Died;
    }
}
