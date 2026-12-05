using System;
using System.Collections.Generic;
using UnityEngine;

namespace DiceNDungeon.Loot
{
    /// <summary>
    /// What an enemy / chest can drop. Each roll picks one entry by weight (or nothing),
    /// then drops a random count of that pickup. Chance of an entry per roll = weight / (sum of weights + nothing weight).
    /// </summary>
    [CreateAssetMenu(menuName = "Dice n Dungeon/Loot/Loot Table", fileName = "LootTable")]
    public class LootTable : ScriptableObject
    {
        [Serializable]
        public class Entry
        {
            [Tooltip("What drops.")]
            [SerializeField] private PickupDefinition pickup; // dropped pickup

            [Tooltip("Relative chance vs the other entries. 2 = twice as likely as 1. 0 = never.")]
            [SerializeField, Min(0f)] private float weight = 1f; // relative weight

            [Tooltip("Fewest copies dropped when this entry is picked.")]
            [SerializeField, Min(0)] private int minCount = 1; // copies

            [Tooltip("Most copies dropped when this entry is picked (inclusive).")]
            [SerializeField, Min(0)] private int maxCount = 1; // copies

            public PickupDefinition Pickup => pickup;
            public float Weight => weight;
            public int MinCount => minCount;
            public int MaxCount => maxCount;
        }

        [Tooltip("Possible drops.")]
        [SerializeField] private Entry[] entries = Array.Empty<Entry>(); // drop pool

        [Tooltip("Weight of dropping nothing on a roll, compared to the entries' weights. 0 = always drops something.")]
        [SerializeField, Min(0f)] private float nothingWeight = 0f; // relative weight of an empty roll

        [Tooltip("How many times the table is rolled per drop (e.g. 3 = up to 3 different picks).")]
        [SerializeField, Min(1)] private int rolls = 1; // picks per drop

        public IReadOnlyList<Entry> Entries => entries;
        public float NothingWeight => nothingWeight;
        public int Rolls => rolls;

        /// <summary>Chance (0..1) that one roll picks entry <paramref name="index"/>.</summary>
        public float ChanceOf(int index) => WeightedChoice.Chance(BuildWeights(), index);

        /// <summary>Chance (0..1) that one roll drops nothing.</summary>
        public float NothingChance => WeightedChoice.Chance(BuildWeights(), entries.Length);

        /// <summary>Rolls the table and adds every dropped pickup (one item per copy) to <paramref name="results"/>.</summary>
        /// <param name="random01">Source of random numbers in [0, 1], e.g. () => UnityEngine.Random.value.</param>
        public void Roll(Func<double> random01, List<PickupDefinition> results)
        {
            float[] weights = BuildWeights();
            for (int r = 0; r < rolls; r++)
            {
                int index = WeightedChoice.Pick(weights, random01());
                if (index < 0 || index >= entries.Length) continue; // nothing
                Entry entry = entries[index];
                if (entry.Pickup == null) continue;

                int count = WeightedChoice.Count(entry.MinCount, entry.MaxCount, random01());
                for (int i = 0; i < count; i++) results.Add(entry.Pickup);
            }
        }

        /// <summary>Entry weights, plus the nothing weight as the last element.</summary>
        private float[] BuildWeights()
        {
            var weights = new float[entries.Length + 1];
            for (int i = 0; i < entries.Length; i++) weights[i] = entries[i] != null ? entries[i].Weight : 0f;
            weights[entries.Length] = nothingWeight;
            return weights;
        }
    }
}
