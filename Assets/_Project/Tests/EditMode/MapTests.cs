using DiceNDungeon.Level;
using NUnit.Framework;
using UnityEngine;

namespace DiceNDungeon.Tests
{
    public class MapTests
    {
        // ---- MapReveal

        [Test]
        public void Reveal_StartsEmpty()
        {
            var map = new MapReveal<string>();
            Assert.IsNull(map.Current);
            Assert.AreEqual(0, map.Revealed.Count);
            Assert.AreEqual(0, map.Links.Count);
        }

        [Test]
        public void Reveal_EnteringRooms_RevealsAndLinksThem()
        {
            var map = new MapReveal<string>();
            map.SetCurrent("A");
            map.SetCurrent("B");
            Assert.IsTrue(map.IsRevealed("A"));
            Assert.IsTrue(map.IsRevealed("B"));
            Assert.IsFalse(map.IsRevealed("C"));
            Assert.AreEqual("B", map.Current);
            Assert.IsTrue(map.HasLink("B", "A")); // either direction
        }

        [Test]
        public void Reveal_BetweenRooms_KeepsLastRoomForTheNextLink()
        {
            var map = new MapReveal<string>();
            map.SetCurrent("A");
            map.SetCurrent(null); // walking in a corridor that is not a Room
            Assert.IsNull(map.Current);
            Assert.AreEqual("A", map.Last);
            map.SetCurrent("B");
            Assert.IsTrue(map.HasLink("A", "B"));
        }

        [Test]
        public void Reveal_GoingBackAndForth_AddsTheLinkOnce()
        {
            var map = new MapReveal<string>();
            map.SetCurrent("A");
            map.SetCurrent("B");
            map.SetCurrent("A");
            map.SetCurrent("B");
            Assert.AreEqual(1, map.Links.Count);
        }

        [Test]
        public void Reveal_SameRoomAgain_IsNoChange()
        {
            var map = new MapReveal<string>();
            Assert.IsTrue(map.SetCurrent("A"));
            Assert.IsFalse(map.SetCurrent("A"));
        }

        [Test]
        public void Reveal_RemoveWhere_ForgetsRoomsAndTheirLinks()
        {
            var map = new MapReveal<string>();
            map.SetCurrent("A");
            map.SetCurrent("B");
            Assert.AreEqual(1, map.RemoveWhere(r => r == "B"));
            Assert.IsFalse(map.IsRevealed("B"));
            Assert.AreEqual(0, map.Links.Count);
            Assert.IsNull(map.Current);
        }

        // ---- MapMath

        [Test]
        public void FindRoomAt_ReturnsContainingRoom_OrMinusOne()
        {
            var rooms = new[] { new Rect(0, 0, 10, 10), new Rect(50, 0, 10, 10) };
            Assert.AreEqual(1, MapMath.FindRoomAt(new Vector2(55, 5), rooms));
            Assert.AreEqual(-1, MapMath.FindRoomAt(new Vector2(30, 5), rooms));
        }

        [Test]
        public void FindRoomAt_Overlapping_PicksSmallest()
        {
            var rooms = new[] { new Rect(0, 0, 100, 100), new Rect(10, 10, 5, 5) };
            Assert.AreEqual(1, MapMath.FindRoomAt(new Vector2(12, 12), rooms));
        }

        [Test]
        public void Encapsulate_CoversAll_AndEmptyIsZero()
        {
            Rect all = MapMath.Encapsulate(new[] { new Rect(0, 0, 10, 10), new Rect(40, -20, 10, 10) });
            Assert.AreEqual(Rect.MinMaxRect(0, -20, 50, 10), all);
            Assert.AreEqual(Rect.zero, MapMath.Encapsulate(new Rect[0]));
        }

        [Test]
        public void Fit_KeepsProportions_AndCentersTheArea()
        {
            // 100 x 50 m area in a 220 x 220 px panel with 10 px padding: limited by width -> 2 px/m.
            MapProjection p = MapMath.Fit(new Rect(0, 0, 100, 50), new Vector2(220, 220), 10f, 100f);
            Assert.AreEqual(2f, p.Scale, 1e-4f);
            Assert.AreEqual(new Vector2(110, 110), p.ToPanel(new Vector2(50, 25))); // world center -> panel center
        }

        [Test]
        public void Fit_NeverZoomsPastMaxScale()
        {
            MapProjection p = MapMath.Fit(new Rect(0, 0, 1, 1), new Vector2(500, 500), 0f, 8f);
            Assert.AreEqual(8f, p.Scale);
        }

        [Test]
        public void ToPanel_WorldNorthIsUp()
        {
            var p = new MapProjection(Vector2.zero, new Vector2(100, 100), 1f);
            Assert.AreEqual(new Vector2(100, 90), p.ToPanel(new Vector2(0, 10)));  // +Z (north) -> up (smaller y)
            Assert.AreEqual(new Vector2(110, 100), p.ToPanel(new Vector2(10, 0))); // +X -> right
            Rect r = p.ToPanel(new Rect(0, 0, 10, 10));
            Assert.AreEqual(new Rect(100, 90, 10, 10), r);
        }
    }
}
