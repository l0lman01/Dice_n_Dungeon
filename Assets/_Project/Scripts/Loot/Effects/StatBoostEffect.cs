using System.Collections;
using DiceNDungeon.Core;
using DiceNDungeon.Player;
using UnityEngine;

namespace DiceNDungeon.Loot
{
    /// <summary>
    /// Adds a stat modifier to the player, for a while (Duration > 0) or for the rest of the run (Duration = 0).
    /// Examples: "+30 % speed for 10 s" = MoveSpeed, PercentAdd 0.3, 10 ; "+1 damage" = Damage, Flat 1, 0.
    /// Picking the same boost twice stacks, each copy with its own timer.
    /// </summary>
    [CreateAssetMenu(menuName = "Dice n Dungeon/Loot/Effects/Stat Boost", fileName = "StatBoost")]
    public class StatBoostEffect : LootEffect
    {
        [Tooltip("Which player stat is changed.")]
        [SerializeField] private StatType stat = StatType.MoveSpeed; // targeted stat

        [Tooltip("How the stat is changed.")]
        [SerializeField] private StatModifier modifier = new(StatModifierType.PercentAdd, 0.3f); // the change applied

        [Tooltip("How long the boost lasts. 0 = permanent (rest of the run). Paused while the game is paused.")]
        [SerializeField, Min(0f)] private float duration = 10f; // seconds

        public StatType Stat => stat;
        public StatModifier Modifier => modifier;
        public float Duration => duration;
        public bool IsPermanent => duration <= 0f;

        public override bool TryApply(PlayerContext context)
        {
            Stat target = context.Stats != null ? context.Stats.Get(stat) : null;
            if (target == null) return false;

            // A new source object per pickup, so each copy can be removed on its own without touching ability modifiers.
            var source = new object();
            target.AddModifier(modifier, source);
            if (!IsPermanent) context.Host.StartCoroutine(RemoveAfter(target, source, duration));
            return true;
        }

        private static IEnumerator RemoveAfter(Stat target, object source, float seconds)
        {
            yield return new WaitForSeconds(seconds); // scaled time: frozen during pause / end screens
            target.RemoveAllFromSource(source);
        }
    }
}
