using System.Collections.Generic;
using DiceNDungeon.Level;
using DiceNDungeon.Player;
using UnityEngine;
using UnityEngine.UIElements;

namespace DiceNDungeon.UI
{
    /// <summary>
    /// Fog-of-war map: a room appears once the player has stood in it, and a line links two rooms once the player went
    /// from one to the other. Drives the corner minimap (follows the player) and the full map (whole explored area,
    /// opened with the Map action by <see cref="GameMenusController"/>). Rooms are found in the scene, so it works with
    /// MapMaker-generated rooms and hand-placed ones alike. Hidden when nothing is explored (scenes without rooms).
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class MapController : MonoBehaviour
    {
        [Tooltip("Player tracked on the map. Empty = found automatically (our die player or any \"Player\"-tagged " +
                 "object, also once it spawns).")]
        [SerializeField] private PlayerDie player; // position and facing

        [Tooltip("Seconds between two scans for rooms (rooms generated after the start are picked up).")]
        [SerializeField, Min(0.1f)] private float roomScanInterval = 1f; // seconds, real time

        private readonly MapReveal<Room> reveal = new();
        private readonly List<Room> rooms = new();
        private readonly List<Rect> footprints = new();
        private readonly MapData data = new();
        private VisualElement minimapHost;
        private Label emptyLabel;
        private MapView minimap;
        private MapView fullMap;
        private float nextScan;
        private Transform target; // the tracked player
        private float nextLookup; // unscaled time of the next player search while none is found

        private const float LookupInterval = 0.5f; // s

        public int RevealedCount => reveal.Revealed.Count;
        public Room CurrentRoom => reveal.Current;

        private void Awake()
        {
            if (player == null) player = FindAnyObjectByType<PlayerDie>();
            if (player != null) target = player.transform;
        }

        private void Start()
        {
            // Query in Start: UIDocument builds its visual tree in its own OnEnable.
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            minimapHost = root.Q("minimapHost");
            VisualElement fullMapHost = root.Q("fullMapHost");
            emptyLabel = root.Q<Label>("mapEmptyLabel");
            if (minimapHost == null || fullMapHost == null)
            {
                Debug.LogWarning("MapController: 'minimapHost' / 'fullMapHost' missing from the UI.", this);
                enabled = false;
                return;
            }

            minimap = new MapView { Data = data, FollowPlayer = true };
            fullMap = new MapView { Data = data, FollowPlayer = false };
            minimapHost.Add(minimap);
            fullMapHost.Insert(0, fullMap); // under the "nothing explored" label
            Refresh();
        }

        private void Update()
        {
            if (target == null && Time.unscaledTime >= nextLookup)
            {
                nextLookup = Time.unscaledTime + LookupInterval;
                GameObject found = PlayerLookup.Find();
                if (found != null) target = found.transform;
            }
            if (target == null) return;
            if (Time.unscaledTime >= nextScan) ScanRooms();

            Vector3 position = target.position;
            int index = MapMath.FindRoomAt(new Vector2(position.x, position.z), footprints);
            reveal.SetCurrent(index >= 0 ? rooms[index] : null);
            Refresh();
        }

        private void ScanRooms()
        {
            nextScan = Time.unscaledTime + roomScanInterval;
            rooms.Clear();
            footprints.Clear();
            foreach (Room room in FindObjectsByType<Room>())
            {
                rooms.Add(room);
                footprints.Add(MapMath.Footprint(room.WorldBounds));
            }
            reveal.RemoveWhere(room => room == null); // destroyed rooms (Unity null)
        }

        private void Refresh()
        {
            data.Rooms.Clear();
            data.Shapes.Clear();
            data.Links.Clear();
            data.Current = -1;
            foreach (Room room in reveal.Revealed)
            {
                if (room == null) continue;
                if (room == reveal.Current) data.Current = data.Rooms.Count;
                data.Rooms.Add(MapMath.Footprint(room.WorldBounds));
                FloorShape floor = room.Floor; // sampled once, the first time the room is revealed
                data.Shapes.Add(floor.Count > 0 ? floor : null);
            }
            foreach ((Room from, Room to) in reveal.Links)
            {
                if (from == null || to == null) continue;
                data.Links.Add((MapMath.Footprint(from.WorldBounds).center, MapMath.Footprint(to.WorldBounds).center));
            }
            data.Explored = MapMath.Encapsulate(data.Rooms);
            if (target != null)
            {
                Transform t = target;
                data.Player = new Vector2(t.position.x, t.position.z);
                Vector2 forward = new(t.forward.x, t.forward.z);
                if (forward.sqrMagnitude > 1e-4f) data.PlayerForward = forward.normalized;
            }

            bool anything = data.Rooms.Count > 0;
            minimapHost.EnableInClassList("is-hidden", !anything);
            if (emptyLabel != null) emptyLabel.EnableInClassList("is-hidden", anything);
            minimap.MarkDirtyRepaint();
            fullMap.MarkDirtyRepaint();
        }
    }
}
