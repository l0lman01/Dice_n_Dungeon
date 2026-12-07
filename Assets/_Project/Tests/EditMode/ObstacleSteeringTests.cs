using DiceNDungeon.Core;
using NUnit.Framework;
using UnityEngine;

namespace DiceNDungeon.Tests
{
    public class ObstacleSteeringTests
    {
        private const float Probe = 2f;

        [Test]
        public void Choose_FreePath_KeepsDesiredDirection()
        {
            Vector3 result = ObstacleSteering.Choose(Vector3.forward, Vector3.zero, _ => Probe, Probe);
            Assert.That(Vector3.Angle(result, Vector3.forward), Is.LessThan(0.01f));
        }

        [Test]
        public void Choose_WallAhead_TurnsToTheNearestFreeDirection()
        {
            // Blocked within 50 degrees of forward: the closest free sample is 67.5 degrees off (16 samples).
            Vector3 result = ObstacleSteering.Choose(Vector3.forward, Vector3.zero,
                d => Vector3.Angle(d, Vector3.forward) < 50f ? 0.5f : Probe, Probe);
            Assert.That(Vector3.Angle(result, Vector3.forward), Is.EqualTo(67.5f).Within(0.5f));
        }

        [Test]
        public void Choose_PrefersPreviousSide_WhenBothSidesAreFree()
        {
            Vector3 previous = Quaternion.AngleAxis(-67.5f, Vector3.up) * Vector3.forward;
            Vector3 result = ObstacleSteering.Choose(Vector3.forward, previous,
                d => Vector3.Angle(d, Vector3.forward) < 50f ? 0.5f : Probe, Probe);
            Assert.That(Vector3.Angle(result, previous), Is.LessThan(0.5f));
        }

        [Test]
        public void Choose_EverythingBlocked_ReturnsMostOpenDirection()
        {
            Vector3 open = Vector3.back;
            Vector3 result = ObstacleSteering.Choose(Vector3.forward, Vector3.zero,
                d => Vector3.Angle(d, open) < 1f ? 1.5f : 0.2f, Probe);
            Assert.That(Vector3.Angle(result, open), Is.LessThan(0.5f));
        }

        [Test]
        public void Choose_ZeroDesired_ReturnsZero()
        {
            Assert.That(ObstacleSteering.Choose(Vector3.zero, Vector3.zero, _ => Probe, Probe), Is.EqualTo(Vector3.zero));
        }
    }
}
