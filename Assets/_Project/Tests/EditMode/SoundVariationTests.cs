using DiceNDungeon.Audio;
using NUnit.Framework;

namespace DiceNDungeon.Tests
{
    public class SoundVariationTests
    {
        [Test]
        public void PickClip_NoClips_ReturnsMinusOne()
        {
            Assert.AreEqual(-1, SoundVariation.PickClip(0, -1, 0.5));
        }

        [Test]
        public void PickClip_OneClip_AlwaysZero_EvenIfItWasLast()
        {
            Assert.AreEqual(0, SoundVariation.PickClip(1, 0, 0.9));
        }

        [TestCase(0.0, 1)]   // last = 0 is skipped: candidates are 1, 2
        [TestCase(0.49, 1)]
        [TestCase(0.5, 2)]
        [TestCase(1.0, 2)]
        public void PickClip_NeverRepeatsTheLastClip(double roll, int expected)
        {
            Assert.AreEqual(expected, SoundVariation.PickClip(3, 0, roll));
        }

        [TestCase(0.0, 0)]
        [TestCase(0.99, 2)]
        public void PickClip_NoLastClip_UsesAllClips(double roll, int expected)
        {
            Assert.AreEqual(expected, SoundVariation.PickClip(3, -1, roll));
        }

        [TestCase(0.0, 0.9f)]
        [TestCase(0.5, 1.0f)]
        [TestCase(1.0, 1.1f)]
        public void Pitch_LerpsInsideTheRange(double roll, float expected)
        {
            Assert.AreEqual(expected, SoundVariation.Pitch(0.9f, 1.1f, roll), 1e-5f);
        }

        [Test]
        public void CanPlay_RespectsMinInterval()
        {
            Assert.IsTrue(SoundVariation.CanPlay(now: 10f, lastPlayed: float.NegativeInfinity, minInterval: 0.1f));
            Assert.IsFalse(SoundVariation.CanPlay(now: 10.05f, lastPlayed: 10f, minInterval: 0.1f));
            Assert.IsTrue(SoundVariation.CanPlay(now: 10.15f, lastPlayed: 10f, minInterval: 0.1f));
        }

        [Test]
        public void CanPlay_ClockWentBack_Allows()
        {
            // New Play Mode session: the clock restarts at 0 but the asset still remembers the old session.
            Assert.IsTrue(SoundVariation.CanPlay(now: 1f, lastPlayed: 500f, minInterval: 0.1f));
        }
    }
}
