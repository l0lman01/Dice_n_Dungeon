using System.Collections.Generic;
using System.Linq;
using DiceNDungeon.Level;
using NUnit.Framework;
using UnityEngine;

namespace DiceNDungeon.Tests
{
    public class FloorShapeAndGridTests
    {
        private static FloorShape Shape(params string[] rowsTopDown)
        {
            // rowsTopDown[0] is the highest row (largest y), like a picture.
            int h = rowsTopDown.Length, w = rowsTopDown[0].Length;
            var shape = new FloorShape(Vector2.zero, 1f, w, h);
            for (int r = 0; r < h; r++)
                for (int x = 0; x < w; x++)
                    shape[x, h - 1 - r] = rowsTopDown[r][x] == '#';
            return shape;
        }

        private static float Area(IEnumerable<Rect> rects) => rects.Sum(r => r.width * r.height);

        [Test]
        public void FullSquare_IsOneRectAndFourEdges()
        {
            FloorShape s = Shape("###", "###", "###");
            Assert.AreEqual(1, s.ToRects().Count);
            Assert.AreEqual(new Rect(0, 0, 3, 3), s.ToRects()[0]);
            Assert.AreEqual(4, s.Outline().Count);
        }

        [Test]
        public void Rects_CoverExactlyTheWalkableCells()
        {
            FloorShape s = Shape("#.##", "####", "##.#", ".###");
            Assert.AreEqual(s.Count, Area(s.ToRects()), 1e-4);
            foreach (Rect r in s.ToRects())
                for (float x = r.xMin + 0.5f; x < r.xMax; x++)
                    for (float y = r.yMin + 0.5f; y < r.yMax; y++)
                        Assert.IsTrue(s[(int)x, (int)y], $"rect {r} covers a hole at {x},{y}");
        }

        [Test]
        public void Rects_DoNotOverlap()
        {
            FloorShape s = Shape("####", "#..#", "####");
            IReadOnlyList<Rect> rects = s.ToRects();
            for (int i = 0; i < rects.Count; i++)
                for (int j = i + 1; j < rects.Count; j++)
                    Assert.IsFalse(rects[i].Overlaps(rects[j]), $"{rects[i]} overlaps {rects[j]}");
        }

        [Test]
        public void Outline_IncludesInnerHole()
        {
            FloorShape s = Shape("###", "#.#", "###");
            float length = s.Outline().Sum(e => Vector2.Distance(e.Item1, e.Item2));
            Assert.AreEqual(12f + 4f, length, 1e-4); // outer 3x3 square + 1x1 hole
        }

        [Test]
        public void Shape_UsesOriginAndCellSize()
        {
            var s = new FloorShape(new Vector2(10f, -5f), 2f, 2, 1);
            s[0, 0] = true;
            s[1, 0] = true;
            Assert.AreEqual(new Rect(10f, -5f, 4f, 2f), s.ToRects()[0]);
        }

        [Test]
        public void EmptyShape_HasNothing()
        {
            var s = new FloorShape(Vector2.zero, 1f, 3, 3);
            Assert.AreEqual(0, s.ToRects().Count);
            Assert.AreEqual(0, s.Outline().Count);
        }

        [Test]
        public void FindStep_IsSmallestAxisGap()
        {
            var p = new List<Vector2> { new(0, 0), new(100, 0), new(300, 0), new(100, 100) };
            Assert.AreEqual(100f, RoomGrid.FindStep(p), 1e-4);
        }

        [Test]
        public void FindStep_NoAlignedRooms_IsZero()
        {
            Assert.AreEqual(0f, RoomGrid.FindStep(new List<Vector2> { new(0, 0), new(50, 70) }));
            Assert.AreEqual(0f, RoomGrid.FindStep(new List<Vector2> { new(0, 0) }));
        }

        [Test]
        public void Neighbours_OnlyOneStepApartOnOneAxis()
        {
            // (0,0) (1,0) (3,0) (1,1) (2,2) in steps of 100
            var p = new List<Vector2> { new(0, 0), new(100, 0), new(300, 0), new(100, 100), new(200, 200) };
            List<RoomNeighbours> n = RoomGrid.Neighbours(p, 100f);
            Assert.AreEqual(2, n.Count);
            Assert.IsTrue(n.Any(x => x.A == 0 && x.B == 1 && x.Direction == new Vector2Int(1, 0)));
            Assert.IsTrue(n.Any(x => x.A == 1 && x.B == 3 && x.Direction == new Vector2Int(0, 1)));
        }

        [Test]
        public void Neighbours_DirectionPointsFromAToB()
        {
            var p = new List<Vector2> { new(100, 0), new(0, 0) };
            Assert.AreEqual(new Vector2Int(-1, 0), RoomGrid.Neighbours(p, 100f)[0].Direction);
        }

        [Test]
        public void DirectionNames()
        {
            Assert.AreEqual("E", RoomGrid.DirectionName(new Vector2Int(1, 0)));
            Assert.AreEqual("W", RoomGrid.DirectionName(new Vector2Int(-1, 0)));
            Assert.AreEqual("N", RoomGrid.DirectionName(new Vector2Int(0, 1)));
            Assert.AreEqual("S", RoomGrid.DirectionName(new Vector2Int(0, -1)));
        }
    }
}
