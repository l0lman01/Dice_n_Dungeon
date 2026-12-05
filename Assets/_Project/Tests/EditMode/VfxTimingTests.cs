using DiceNDungeon.Vfx;
using NUnit.Framework;
using UnityEngine;

namespace DiceNDungeon.Tests
{
    public class VfxTimingTests
    {
        [Test]
        public void TotalLifetime_OneShot_IsDurationPlusDelayPlusLifetime()
        {
            Assert.AreEqual(3.5f, VfxTiming.TotalLifetime(loop: false, duration: 1f, maxStartDelay: 0.5f, maxLifetime: 2f), 1e-5f);
        }

        [Test]
        public void TotalLifetime_Looping_IsInfinite()
        {
            Assert.IsTrue(float.IsPositiveInfinity(VfxTiming.TotalLifetime(loop: true, duration: 1f, maxStartDelay: 0f, maxLifetime: 2f)));
        }

        [Test]
        public void TotalLifetime_NegativeValues_CountAsZero()
        {
            Assert.AreEqual(1f, VfxTiming.TotalLifetime(false, 1f, -3f, -1f), 1e-5f);
        }

        [Test]
        public void Tint_White_KeepsTheColor()
        {
            var c = new Color(0.2f, 0.4f, 0.6f, 0.8f);
            Assert.AreEqual(c, VfxTiming.Tint(c, Color.white));
        }

        [Test]
        public void Tint_MultipliesEachChannel()
        {
            Color result = VfxTiming.Tint(new Color(1f, 0.5f, 1f, 1f), new Color(1f, 0.2f, 0f, 0.5f));
            Assert.AreEqual(new Color(1f, 0.1f, 0f, 0.5f), result);
        }
    }
}
