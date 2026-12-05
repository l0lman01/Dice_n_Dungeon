using DiceNDungeon.Player;
using UnityEngine;

namespace DiceNDungeon.Loot
{
    /// <summary>Restores hit points. Refused at full HP, so the pickup stays on the ground for later.</summary>
    [CreateAssetMenu(menuName = "Dice n Dungeon/Loot/Effects/Heal", fileName = "Heal")]
    public class HealEffect : LootEffect
    {
        [Tooltip("Hit points restored (capped at max HP).")]
        [SerializeField, Min(0f)] private float amount = 3f; // HP

        public float Amount => amount;

        public override bool TryApply(PlayerContext context)
        {
            var health = context.Health;
            if (health == null || health.IsDead || health.Current >= health.Max || amount <= 0f) return false;

            health.Heal(amount);
            return true;
        }
    }
}
