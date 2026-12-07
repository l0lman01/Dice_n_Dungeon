namespace DiceNDungeon.Combat
{
    /// <summary>A boss fight the UI can follow (boss HP bar): implemented by the boss arena adapter.</summary>
    public interface IBossFight
    {
        /// <summary>Name shown above the boss HP bar.</summary>
        string BossName { get; }

        /// <summary>True from the start of the fight until the boss is defeated.</summary>
        bool InProgress { get; }

        /// <summary>The boss's health (null if the boss is missing).</summary>
        IHealthSource Health { get; }
    }
}
