using System.Collections.Generic;
using UnityEngine;

namespace DiceNDungeon.Level
{
    /// <summary>
    /// World (X, Z) -> map panel (pixels, Y down) conversion. World +Z is "up" on the map, so the map reads like a top
    /// view with north at the top.
    /// </summary>
    public readonly struct MapProjection
    {
        public Vector2 WorldCenter { get; }
        public Vector2 PanelCenter { get; }
        /// <summary>Pixels per meter.</summary>
        public float Scale { get; }

        public MapProjection(Vector2 worldCenter, Vector2 panelCenter, float scale)
        {
            WorldCenter = worldCenter;
            PanelCenter = panelCenter;
            Scale = scale;
        }

        public Vector2 ToPanel(Vector2 worldXZ) =>
            new(PanelCenter.x + (worldXZ.x - WorldCenter.x) * Scale, PanelCenter.y - (worldXZ.y - WorldCenter.y) * Scale);

        /// <summary>A world rect (x = X, y = Z) as a panel rect (top-left origin).</summary>
        public Rect ToPanel(Rect worldXZ)
        {
            Vector2 topLeft = ToPanel(new Vector2(worldXZ.xMin, worldXZ.yMax));
            return new Rect(topLeft, worldXZ.size * Scale);
        }
    }

    /// <summary>Pure map maths: find the room under the player, fit the explored area in a panel.</summary>
    public static class MapMath
    {
        /// <summary>A room's footprint on the ground: x = world X, y = world Z.</summary>
        public static Rect Footprint(Bounds bounds) => new(bounds.min.x, bounds.min.z, bounds.size.x, bounds.size.z);

        /// <summary>Index of the smallest room containing <paramref name="pointXZ"/>, or -1 if none does.</summary>
        public static int FindRoomAt(Vector2 pointXZ, IReadOnlyList<Rect> rooms)
        {
            int best = -1;
            float bestArea = float.PositiveInfinity;
            for (int i = 0; i < rooms.Count; i++)
            {
                Rect r = rooms[i];
                if (!r.Contains(pointXZ)) continue;
                float area = r.width * r.height;
                if (area < bestArea) { best = i; bestArea = area; }
            }
            return best;
        }

        /// <summary>Smallest rect containing all the given rects (zero rect if there are none).</summary>
        public static Rect Encapsulate(IEnumerable<Rect> rects)
        {
            bool any = false;
            float xMin = 0f, yMin = 0f, xMax = 0f, yMax = 0f;
            foreach (Rect r in rects)
            {
                if (!any) { xMin = r.xMin; yMin = r.yMin; xMax = r.xMax; yMax = r.yMax; any = true; continue; }
                xMin = Mathf.Min(xMin, r.xMin); yMin = Mathf.Min(yMin, r.yMin);
                xMax = Mathf.Max(xMax, r.xMax); yMax = Mathf.Max(yMax, r.yMax);
            }
            return any ? Rect.MinMaxRect(xMin, yMin, xMax, yMax) : Rect.zero;
        }

        /// <summary>
        /// Projection that shows all of <paramref name="world"/> centered in a panel of <paramref name="panelSize"/>
        /// pixels with <paramref name="padding"/> pixels of margin, keeping proportions. Never zooms in past
        /// <paramref name="maxScale"/> pixels per meter (a single small room would otherwise fill the screen).
        /// </summary>
        public static MapProjection Fit(Rect world, Vector2 panelSize, float padding, float maxScale)
        {
            Vector2 usable = Vector2.Max(panelSize - 2f * padding * Vector2.one, Vector2.one);
            float scaleX = world.width > 0f ? usable.x / world.width : float.PositiveInfinity;
            float scaleY = world.height > 0f ? usable.y / world.height : float.PositiveInfinity;
            float scale = Mathf.Min(scaleX, scaleY, maxScale);
            return new MapProjection(world.center, panelSize * 0.5f, scale);
        }

        /// <summary>Projection centered on <paramref name="worldXZ"/> at a fixed zoom (the minimap follows the player).</summary>
        public static MapProjection Centered(Vector2 worldXZ, Vector2 panelSize, float pixelsPerMeter) =>
            new(worldXZ, panelSize * 0.5f, pixelsPerMeter);
    }
}
