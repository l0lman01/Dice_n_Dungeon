using System;
using System.Collections.Generic;
using DiceNDungeon.Loot;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiceNDungeon.Tests
{
    public class LootTableTests
    {
        private readonly List<Object> created = new();

        [TearDown]
        public void TearDown()
        {
            foreach (Object o in created) Object.DestroyImmediate(o);
            created.Clear();
        }

        private T Make<T>() where T : ScriptableObject
        {
            var asset = ScriptableObject.CreateInstance<T>();
            created.Add(asset);
            return asset;
        }

        /// <summary>Fills the private serialized fields like the Inspector would.</summary>
        private LootTable MakeTable(float nothingWeight, int rolls, params (PickupDefinition pickup, float weight, int min, int max)[] entries)
        {
            var table = Make<LootTable>();
            var so = new SerializedObject(table);
            SerializedProperty list = so.FindProperty("entries");
            list.arraySize = entries.Length;
            for (int i = 0; i < entries.Length; i++)
            {
                SerializedProperty e = list.GetArrayElementAtIndex(i);
                e.FindPropertyRelative("pickup").objectReferenceValue = entries[i].pickup;
                e.FindPropertyRelative("weight").floatValue = entries[i].weight;
                e.FindPropertyRelative("minCount").intValue = entries[i].min;
                e.FindPropertyRelative("maxCount").intValue = entries[i].max;
            }
            so.FindProperty("nothingWeight").floatValue = nothingWeight;
            so.FindProperty("rolls").intValue = rolls;
            so.ApplyModifiedPropertiesWithoutUndo();
            return table;
        }

        /// <summary>Returns the given numbers in order, so each roll is predictable.</summary>
        private static Func<double> Sequence(params double[] values)
        {
            int i = 0;
            return () => values[i++ % values.Length];
        }

        [Test]
        public void Roll_PicksByWeight_ThenRollsTheCount()
        {
            PickupDefinition a = Make<PickupDefinition>(), b = Make<PickupDefinition>();
            LootTable table = MakeTable(0f, 1, (a, 1f, 1, 1), (b, 1f, 2, 3));
            var results = new List<PickupDefinition>();

            table.Roll(Sequence(0.75, 0.99), results); // 0.75 -> b, count roll 0.99 -> 3

            CollectionAssert.AreEqual(new[] { b, b, b }, results);
        }

        [Test]
        public void Roll_NothingWeight_CanDropNothing()
        {
            PickupDefinition a = Make<PickupDefinition>();
            LootTable table = MakeTable(3f, 1, (a, 1f, 1, 1));
            var results = new List<PickupDefinition>();

            table.Roll(Sequence(0.5), results); // first 25 % = a, rest = nothing

            Assert.IsEmpty(results);
            Assert.AreEqual(0.25f, table.ChanceOf(0), 1e-5f);
            Assert.AreEqual(0.75f, table.NothingChance, 1e-5f);
        }

        [Test]
        public void Roll_RollsSeveralTimes_AndSkipsEntriesWithoutPickup()
        {
            PickupDefinition a = Make<PickupDefinition>();
            LootTable table = MakeTable(0f, 3, (null, 1f, 1, 1), (a, 1f, 1, 1));
            var results = new List<PickupDefinition>();

            // Roll 1: 0.1 -> empty entry (no count roll). Rolls 2 and 3: 0.9 -> a, count 0.0 -> 1.
            table.Roll(Sequence(0.1, 0.9, 0.0, 0.9, 0.0), results);

            CollectionAssert.AreEqual(new[] { a, a }, results);
        }
    }
}
