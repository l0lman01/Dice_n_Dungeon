using System.Collections.Generic;
using DiceNDungeon.Loot;
using UnityEditor;
using UnityEngine;

namespace DiceNDungeon.Editor
{
    /// <summary>
    /// LootTable inspector: shows the drop chance of each entry per roll, warns about broken entries,
    /// and simulates 1000 drops with a fixed seed to preview the average loot.
    /// </summary>
    [CustomEditor(typeof(LootTable))]
    public class LootTableEditor : UnityEditor.Editor
    {
        private const int SimulatedDrops = 1000;
        private const int SimulationSeed = 12345; // fixed so the results are stable between clicks

        private string simulationResult; // last simulation text, null until the button is pressed

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var table = (LootTable)target;
            DrawChances(table);
            DrawWarnings(table);
            DrawSimulation(table);
        }

        private static void DrawChances(LootTable table)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Drop chances (per roll)", EditorStyles.boldLabel);

            IReadOnlyList<LootTable.Entry> entries = table.Entries;
            for (int i = 0; i < entries.Count; i++)
            {
                LootTable.Entry entry = entries[i];
                if (entry == null) continue;
                string name = entry.Pickup != null ? entry.Pickup.DisplayName : "(empty)";
                string count = entry.MinCount == entry.MaxCount ? $"x{entry.MinCount}" : $"x{entry.MinCount}-{entry.MaxCount}";
                EditorGUILayout.LabelField(name, $"{table.ChanceOf(i) * 100f:0.0}%  {count}");
            }
            EditorGUILayout.LabelField("Nothing", $"{table.NothingChance * 100f:0.0}%");
            EditorGUILayout.LabelField($"Rolled {table.Rolls} time(s) per drop");
        }

        private static void DrawWarnings(LootTable table)
        {
            IReadOnlyList<LootTable.Entry> entries = table.Entries;
            bool anyWeight = table.NothingWeight > 0f;
            for (int i = 0; i < entries.Count; i++)
            {
                LootTable.Entry entry = entries[i];
                if (entry == null) continue;
                if (entry.Weight > 0f) anyWeight = true;

                if (entry.Pickup == null)
                    EditorGUILayout.HelpBox($"Entry {i} has no pickup: it drops nothing.", MessageType.Warning);
                else if (entry.Pickup.WorldPrefab == null)
                    EditorGUILayout.HelpBox($"Pickup '{entry.Pickup.DisplayName}' (entry {i}) has no World Prefab.", MessageType.Warning);

                if (entry.MinCount > entry.MaxCount)
                    EditorGUILayout.HelpBox($"Entry {i}: Min Count ({entry.MinCount}) is greater than Max Count ({entry.MaxCount}).", MessageType.Warning);
            }

            if (!anyWeight)
                EditorGUILayout.HelpBox("All weights are 0 (entries and nothing): this table never drops anything.", MessageType.Warning);
        }

        private void DrawSimulation(LootTable table)
        {
            EditorGUILayout.Space();
            if (GUILayout.Button($"Simulate {SimulatedDrops} drops")) simulationResult = Simulate(table);
            if (simulationResult != null) EditorGUILayout.HelpBox(simulationResult, MessageType.Info);
        }

        /// <summary>Rolls the table many times with a seeded random and summarizes the average loot per drop.</summary>
        private static string Simulate(LootTable table)
        {
            var rng = new System.Random(SimulationSeed);
            var results = new List<PickupDefinition>();
            var totals = new Dictionary<PickupDefinition, int>();
            var order = new List<PickupDefinition>(); // first-seen order, for a stable display
            int emptyDrops = 0;

            for (int d = 0; d < SimulatedDrops; d++)
            {
                results.Clear();
                table.Roll(rng.NextDouble, results);
                if (results.Count == 0) emptyDrops++;
                foreach (PickupDefinition pickup in results)
                {
                    if (!totals.ContainsKey(pickup))
                    {
                        totals[pickup] = 0;
                        order.Add(pickup);
                    }
                    totals[pickup]++;
                }
            }

            var text = new System.Text.StringBuilder();
            text.AppendLine($"Average items per drop ({SimulatedDrops} drops, seed {SimulationSeed}):");
            foreach (PickupDefinition pickup in order)
            {
                text.AppendLine($"  {pickup.DisplayName}: {(float)totals[pickup] / SimulatedDrops:0.00}");
            }
            text.Append($"Drops with nothing at all: {100f * emptyDrops / SimulatedDrops:0.0}%");
            return text.ToString();
        }
    }
}
