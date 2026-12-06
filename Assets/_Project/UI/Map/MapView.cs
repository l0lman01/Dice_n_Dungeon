using System.Collections.Generic;
using DiceNDungeon.Level;
using UnityEngine;
using UnityEngine.UIElements;

namespace DiceNDungeon.UI
{
    /// <summary>What the map shows, in world units (x = world X, y = world Z). Filled by <see cref="MapController"/>.</summary>
    public class MapData
    {
        public readonly List<Rect> Rooms = new();             // revealed rooms' footprints
        public readonly List<(Vector2, Vector2)> Links = new(); // room center -> room center, once traveled
        public int Current = -1;                               // index in Rooms of the room the player is in
        public Vector2 Player;                                 // player position
        public Vector2 PlayerForward = Vector2.up;             // player facing (normalized)
        public Rect Explored;                                  // all revealed rooms together
    }

    /// <summary>
    /// Draws a <see cref="MapData"/> with painter2D: links, rooms (current one highlighted) and a player arrow.
    /// Follow mode = minimap centered on the player at a fixed zoom; otherwise the explored area is fitted.
    /// Colors and zoom come from USS custom properties (--map-*), see Map.uss.
    /// </summary>
    public class MapView : VisualElement
    {
        private static readonly CustomStyleProperty<Color> RoomColorProperty = new("--map-room");
        private static readonly CustomStyleProperty<Color> CurrentColorProperty = new("--map-room-current");
        private static readonly CustomStyleProperty<Color> OutlineColorProperty = new("--map-outline");
        private static readonly CustomStyleProperty<Color> LinkColorProperty = new("--map-link");
        private static readonly CustomStyleProperty<Color> PlayerColorProperty = new("--map-player");
        private static readonly CustomStyleProperty<float> ZoomProperty = new("--map-zoom");

        private const float FitPadding = 24f;   // px around the explored area (full map)
        private const float FitMaxScale = 12f;  // px per meter at most (full map)

        private Color roomColor = new(0.64f, 0.61f, 0.7f, 0.55f);
        private Color currentColor = new(0.91f, 0.71f, 0.3f, 0.85f);
        private Color outlineColor = Color.white;
        private Color linkColor = Color.gray;
        private Color playerColor = Color.white;
        private float zoom = 6f; // px per meter (follow mode), overridden by --map-zoom

        public MapData Data { get; set; }
        public bool FollowPlayer { get; set; }

        public MapView()
        {
            AddToClassList("map-view");
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
            RegisterCallback<CustomStyleResolvedEvent>(OnStylesResolved);
        }

        private void OnStylesResolved(CustomStyleResolvedEvent evt)
        {
            ICustomStyle style = evt.customStyle;
            if (style.TryGetValue(RoomColorProperty, out Color c)) roomColor = c;
            if (style.TryGetValue(CurrentColorProperty, out c)) currentColor = c;
            if (style.TryGetValue(OutlineColorProperty, out c)) outlineColor = c;
            if (style.TryGetValue(LinkColorProperty, out c)) linkColor = c;
            if (style.TryGetValue(PlayerColorProperty, out c)) playerColor = c;
            if (style.TryGetValue(ZoomProperty, out float z) && z > 0f) zoom = z;
            MarkDirtyRepaint();
        }

        private void Draw(MeshGenerationContext context)
        {
            if (Data == null || Data.Rooms.Count == 0) return;
            Vector2 size = contentRect.size;
            if (size.x <= 0f || size.y <= 0f) return;

            MapProjection projection = FollowPlayer
                ? MapMath.Centered(Data.Player, size, zoom)
                : MapMath.Fit(Data.Explored, size, FitPadding, FitMaxScale);
            Painter2D painter = context.painter2D;

            // Links first, so rooms cover their ends.
            painter.strokeColor = linkColor;
            painter.lineWidth = 3f;
            foreach ((Vector2 from, Vector2 to) in Data.Links)
            {
                painter.BeginPath();
                painter.MoveTo(projection.ToPanel(from));
                painter.LineTo(projection.ToPanel(to));
                painter.Stroke();
            }

            painter.lineWidth = 2f;
            painter.strokeColor = outlineColor;
            for (int i = 0; i < Data.Rooms.Count; i++)
            {
                Rect r = projection.ToPanel(Data.Rooms[i]);
                painter.BeginPath();
                painter.MoveTo(new Vector2(r.xMin, r.yMin));
                painter.LineTo(new Vector2(r.xMax, r.yMin));
                painter.LineTo(new Vector2(r.xMax, r.yMax));
                painter.LineTo(new Vector2(r.xMin, r.yMax));
                painter.ClosePath();
                painter.fillColor = i == Data.Current ? currentColor : roomColor;
                painter.Fill();
                painter.Stroke();
            }

            DrawPlayer(painter, projection.ToPanel(Data.Player));
        }

        private void DrawPlayer(Painter2D painter, Vector2 center)
        {
            // Arrow pointing where the player faces. Panel Y is down, world Z is up: flip Y.
            Vector2 forward = new Vector2(Data.PlayerForward.x, -Data.PlayerForward.y).normalized;
            if (forward == Vector2.zero) forward = Vector2.down;
            Vector2 right = new(-forward.y, forward.x);
            const float length = 10f, halfWidth = 6f;
            painter.BeginPath();
            painter.MoveTo(center + forward * length);
            painter.LineTo(center - forward * length * 0.6f + right * halfWidth);
            painter.LineTo(center - forward * length * 0.3f);
            painter.LineTo(center - forward * length * 0.6f - right * halfWidth);
            painter.ClosePath();
            painter.fillColor = playerColor;
            painter.Fill();
        }
    }
}
