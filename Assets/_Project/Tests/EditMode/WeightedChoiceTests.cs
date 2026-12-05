using DiceNDungeon.Loot;
using NUnit.Framework;

namespace DiceNDungeon.Tests
{
    public class WeightedChoiceTests
    {
        [TestCase(0.0, 0)]
        [TestCase(0.24, 0)]   // first 25 % -> index 0 (weight 1 of 4)
        [TestCase(0.25, 1)]   // next 75 % -> index 1 (weight 3 of 4)
        [TestCase(0.99, 1)]
        public void Pick_FollowsWeights(double roll, int expected)
        {
            Assert.AreEqual(expected, WeightedChoice.Pick(new[] { 1f, 3f }, roll));
        }

        [Test]
        public void Pick_SkipsZeroAndNegativeWeights()
        {
            float[] weights = { 0f, -5f, 2f };
            Assert.AreEqual(2, WeightedChoice.Pick(weights, 0.0));
            Assert.AreEqual(2, WeightedChoice.Pick(weights, 0.5));
        }

        [Test]
        public void Pick_RollOfOne_ReturnsLastPositiveWeight()
        {
            // UnityEngine.Random.value can return exactly 1.
            Assert.AreEqual(1, WeightedChoice.Pick(new[] { 1f, 1f, 0f }, 1.0));
        }

        [Test]
        public void Pick_NoPositiveWeight_ReturnsMinusOne()
        {
            Assert.AreEqual(-1, WeightedChoice.Pick(new[] { 0f, 0f }, 0.5));
            Assert.AreEqual(-1, WeightedChoice.Pick(new float[0], 0.5));
        }

        [Test]
        public void Pick_IgnoresNaNAndInfinityWeights()
        {
            float[] weights = { float.NaN, 1f, float.PositiveInfinity, 1f };
            Assert.AreEqual(1, WeightedChoice.Pick(weights, 0.0));
            Assert.AreEqual(3, WeightedChoice.Pick(weights, 0.9));
            Assert.AreEqual(0.5f, WeightedChoice.Chance(weights, 1), 1e-5f);
            Assert.AreEqual(0f, WeightedChoice.Chance(weights, 0));
        }

        [Test]
        public void Chance_IsWeightOverTotal()
        {
            float[] weights = { 1f, 3f, -2f };
            Assert.AreEqual(0.25f, WeightedChoice.Chance(weights, 0), 1e-5f);
            Assert.AreEqual(0.75f, WeightedChoice.Chance(weights, 1), 1e-5f);
            Assert.AreEqual(0f, WeightedChoice.Chance(weights, 2));
            Assert.AreEqual(0f, WeightedChoice.Chance(new[] { 0f }, 0));
        }

        [TestCase(1, 3, 0.0, 1)]
        [TestCase(1, 3, 0.5, 2)]
        [TestCase(1, 3, 0.999, 3)]
        [TestCase(1, 3, 1.0, 3)]   // inclusive max, even for a roll of exactly 1
        [TestCase(2, 2, 0.7, 2)]
        [TestCase(4, 1, 0.5, 4)]   // max below min: min wins
        [TestCase(-3, 0, 0.0, 0)]  // never negative
        public void Count_IsInclusiveRange(int min, int max, double roll, int expected)
        {
            Assert.AreEqual(expected, WeightedChoice.Count(min, max, roll));
        }
    }
}
