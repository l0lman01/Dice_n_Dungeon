using System.Collections.Generic;
using UnityEngine;

namespace DiceNDungeon.Level
{
    /// <summary>
    /// Pure C#: top-down shape of a room's walkable floor as a grid of cells (world X/Z, cell (0,0) at
    /// <see cref="Origin"/>). The map draws it as filled rectangles (<see cref="ToRects"/>) and an outline
    /// (<see cref="Outline"/>), both merged so a 60 x 60 room is a handful of shapes, not 3600 squares.
    /// </summary>
    public sealed class FloorShape
    {
        private readonly bool[] cells;
        private List<Rect> rects;
        private List<(Vector2, Vector2)> outline;

        public Vector2 Origin { get; }
        public float CellSize { get; }
        public int Width { get; }
        public int Height { get; }

        public FloorShape(Vector2 origin, float cellSize, int width, int height)
        {
            Origin = origin;
            CellSize = Mathf.Max(0.01f, cellSize);
            Width = Mathf.Max(0, width);
            Height = Mathf.Max(0, height);
            cells = new bool[Width * Height];
        }

        /// <summary>Walkable cell? Outside the grid = false. Setting a cell clears the cached shapes.</summary>
        public bool this[int x, int y]
        {
            get => x >= 0 && y >= 0 && x < Width && y < Height && cells[y * Width + x];
            set
            {
                cells[y * Width + x] = value;
                rects = null;
                outline = null;
            }
        }

        public int Count
        {
            get
            {
                int n = 0;
                foreach (bool c in cells) if (c) n++;
                return n;
            }
        }

        /// <summary>Non-overlapping world rectangles covering the walkable cells (row runs, merged with identical runs below).</summary>
        public IReadOnlyList<Rect> ToRects()
        {
            if (rects != null) return rects;
            rects = new List<Rect>();
            var open = new Dictionary<(int, int), int>(); // run (start, end) in the previous row -> index in rects
            for (int y = 0; y < Height; y++)
            {
                var next = new Dictionary<(int, int), int>();
                for (int x = 0; x < Width; x++)
                {
                    if (!this[x, y]) continue;
                    int start = x;
                    while (x + 1 < Width && this[x + 1, y]) x++;
                    (int, int) run = (start, x);
                    if (open.TryGetValue(run, out int index))
                    {
                        Rect r = rects[index];
                        r.height += CellSize; // same run as the row below: grow that rectangle
                        rects[index] = r;
                        next[run] = index;
                    }
                    else
                    {
                        rects.Add(new Rect(Origin.x + start * CellSize, Origin.y + y * CellSize, (x - start + 1) * CellSize, CellSize));
                        next[run] = rects.Count - 1;
                    }
                }
                open = next;
            }
            return rects;
        }

        /// <summary>Edges between walkable and non-walkable cells, as world segments (collinear neighbours merged).</summary>
        public IReadOnlyList<(Vector2, Vector2)> Outline()
        {
            if (outline != null) return outline;
            outline = new List<(Vector2, Vector2)>();
            // Horizontal edges: the line under row y separates (x, y - 1) and (x, y).
            for (int y = 0; y <= Height; y++)
                for (int x = 0; x < Width; x++)
                {
                    if (this[x, y - 1] == this[x, y]) continue;
                    int start = x;
                    while (x + 1 < Width && this[x + 1, y - 1] != this[x + 1, y]) x++;
                    float wy = Origin.y + y * CellSize;
                    outline.Add((new Vector2(Origin.x + start * CellSize, wy), new Vector2(Origin.x + (x + 1) * CellSize, wy)));
                }
            // Vertical edges: the line left of column x separates (x - 1, y) and (x, y).
            for (int x = 0; x <= Width; x++)
                for (int y = 0; y < Height; y++)
                {
                    if (this[x - 1, y] == this[x, y]) continue;
                    int start = y;
                    while (y + 1 < Height && this[x - 1, y + 1] != this[x, y + 1]) y++;
                    float wx = Origin.x + x * CellSize;
                    outline.Add((new Vector2(wx, Origin.y + start * CellSize), new Vector2(wx, Origin.y + (y + 1) * CellSize)));
                }
            return outline;
        }
    }
}
