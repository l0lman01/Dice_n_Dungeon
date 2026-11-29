using DiceNDungeon.Core;
using NUnit.Framework;

namespace DiceNDungeon.Tests
{
    public class RunStatsTests
    {
        [TestCase(0f, "0:00")]
        [TestCase(7.9f, "0:07")]
        [TestCase(222f, "3:42")]
        [TestCase(3599f, "59:59")]
        [TestCase(3723f, "1:02:03")]
        [TestCase(-5f, "0:00")]
        public void FormatTime_FormatsMinutesAndHours(float seconds, string expected)
        {
            Assert.AreEqual(expected, RunStats.FormatTime(seconds));
        }

        [Test]
        public void RecordRoll_CountsEachRoll()
        {
            var stats = new RunStats();
            stats.RecordRoll();
            stats.RecordRoll();
            stats.RecordRoll();
            Assert.AreEqual(3, stats.Rolls);
        }

        [Test]
        public void Finish_ClampsNegativeTimeToZero()
        {
            var stats = new RunStats();
            stats.Finish(-1f);
            Assert.AreEqual(0f, stats.Seconds);
        }
    }
}
