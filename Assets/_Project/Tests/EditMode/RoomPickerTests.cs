using DiceNDungeon.Level;
using NUnit.Framework;
using UnityEngine;

namespace DiceNDungeon.Tests
{
    public class RoomPickerTests
    {
        private static RoomCandidate At(float x, bool visited = false, bool current = false) =>
            new(new Vector3(x, 0f, 0f), visited, current);

        [Test]
        public void Pick_NoCandidates_ReturnsMinusOne()
        {
            Assert.AreEqual(-1, RoomPicker.Pick(new RoomCandidate[0], Vector3.zero));
        }

        [Test]
        public void Pick_SameState_ChoosesNearest()
        {
            Assert.AreEqual(1, RoomPicker.Pick(new[] { At(30f), At(10f), At(20f) }, Vector3.zero));
        }

        [Test]
        public void Pick_PrefersUnvisited_EvenIfFarther()
        {
            Assert.AreEqual(1, RoomPicker.Pick(new[] { At(5f, visited: true), At(50f) }, Vector3.zero));
        }

        [Test]
        public void Pick_AvoidsCurrentRoom_EvenIfUnvisitedOrNearer()
        {
            Assert.AreEqual(1, RoomPicker.Pick(new[] { At(1f, current: true), At(50f, visited: true) }, Vector3.zero));
        }

        [Test]
        public void Pick_OnlyCurrentRoom_StillReturnsIt()
        {
            Assert.AreEqual(0, RoomPicker.Pick(new[] { At(1f, current: true) }, Vector3.zero));
        }

        [Test]
        public void SpawnOffsets_OneEnemy_IsAtCenter()
        {
            Vector3[] offsets = RoomPicker.SpawnOffsets(1, 3f, 45f);
            Assert.AreEqual(1, offsets.Length);
            Assert.AreEqual(Vector3.zero, offsets[0]);
        }

        [Test]
        public void SpawnOffsets_Several_AreOnTheCircleAndApart()
        {
            Vector3[] offsets = RoomPicker.SpawnOffsets(4, 2f, 0f);
            Assert.AreEqual(4, offsets.Length);
            foreach (Vector3 o in offsets)
            {
                Assert.AreEqual(2f, o.magnitude, 1e-4f);
                Assert.AreEqual(0f, o.y);
            }
            Assert.AreEqual(2f * Mathf.Sqrt(2f), Vector3.Distance(offsets[0], offsets[1]), 1e-4f); // 90 degrees apart
        }

        [Test]
        public void SpawnOffsets_ZeroOrNegativeCount_IsEmpty()
        {
            Assert.AreEqual(0, RoomPicker.SpawnOffsets(0, 2f, 0f).Length);
            Assert.AreEqual(0, RoomPicker.SpawnOffsets(-3, 2f, 0f).Length);
        }
    }
}
