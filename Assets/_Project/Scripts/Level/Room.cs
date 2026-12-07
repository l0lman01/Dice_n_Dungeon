using System;
using UnityEngine;

namespace DiceNDungeon.Level
{
    /// <summary>
    /// Root of a room prefab. Entering it the first time (through a <see cref="RoomExit"/>, or by walking in) spawns the
    /// enemies of every <see cref="EnemySpawnPoint"/> below it. Rooms can be placed by hand or by the MapMaker.
    /// </summary>
    public class Room : MonoBehaviour
    {
        [Tooltip("The room the player starts in: counts as visited and spawns its enemies when the scene starts.")]
        [SerializeField] private bool isStartRoom; // start room

        [Tooltip("Also enter the room when the player walks into its floor area (rooms placed side by side, e.g. by the " +
                 "MapMaker). Off = only teleport zones enter it.")]
        [SerializeField] private bool enterOnWalkIn = true; // walk-in detection

        [Tooltip("The walk-in area is the room's floor shrunk by this margin on each side, so standing in a doorway " +
                 "doesn't enter the next room yet.")]
        [SerializeField, Min(0f)] private float walkInInset = 1.5f; // m

        [Tooltip("Height of the walk-in area above the floor.")]
        [SerializeField, Min(0.5f)] private float walkInHeight = 4f; // m

        [Header("Map")]
        [Tooltip("Size of a map cell when the room's walkable floor is sampled for the map (smaller = finer, slower).")]
        [SerializeField, Min(0.25f)] private float mapCellSize = 1f; // m

        [Tooltip("A cell is floor if the highest solid surface there is within this height of the room's root.")]
        [SerializeField, Min(0.05f)] private float floorTolerance = 0.4f; // m

        public bool Visited { get; private set; }

        /// <summary>Raised the first time the player enters the room.</summary>
        public event Action<Room> FirstEntered;

        private Bounds? bounds;
        private FloorShape floor;
        private RoomWalkInZone walkInZone;
        private static readonly RaycastHit[] Hits = new RaycastHit[16];

        /// <summary>
        /// World-space extent of the room (its renderers, labels and particles excluded), used by the map.
        /// Computed once: rooms don't move.
        /// </summary>
        public Bounds WorldBounds => bounds ??= ComputeBounds();

        /// <summary>
        /// Walkable floor seen from above (for the map), sampled once with raycasts the first time it's asked for:
        /// walls, invisible walls and pits are holes; characters (dynamic rigidbodies) and triggers are ignored.
        /// </summary>
        public FloorShape Floor => floor ??= SampleFloor();

        private void Start()
        {
            Bounds area = WorldBounds; // measured now, before any enemy spawns inside
            if (enterOnWalkIn && !isStartRoom)
            {
                float ground = transform.position.y; // the root is at floor level (decor can hang far below it)
                var walkIn = new Bounds(
                    new Vector3(area.center.x, ground + walkInHeight * 0.5f, area.center.z),
                    new Vector3(Mathf.Max(0.5f, area.size.x - 2f * walkInInset), walkInHeight,
                                Mathf.Max(0.5f, area.size.z - 2f * walkInInset)));
                walkInZone = RoomWalkInZone.Create(this, walkIn);
            }
            if (isStartRoom) Enter();
        }

        private Bounds ComputeBounds()
        {
            Bounds? result = null;
            foreach (Renderer r in GetComponentsInChildren<Renderer>())
            {
                if (r is ParticleSystemRenderer || r.GetComponent<TextMesh>() != null) continue;
                if (result is Bounds b) { b.Encapsulate(r.bounds); result = b; }
                else result = r.bounds;
            }
            return result ?? new Bounds(transform.position, new Vector3(10f, 1f, 10f)); // no visuals: 10 x 10 m guess
        }

        private FloorShape SampleFloor()
        {
            Bounds area = WorldBounds;
            int width = Mathf.Max(1, Mathf.CeilToInt(area.size.x / mapCellSize));
            int height = Mathf.Max(1, Mathf.CeilToInt(area.size.z / mapCellSize));
            var shape = new FloorShape(new Vector2(area.min.x, area.min.z), mapCellSize, width, height);
            float floorY = transform.position.y;
            float top = area.max.y + 2f, distance = area.size.y + 6f;
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    var origin = new Vector3(area.min.x + (x + 0.5f) * mapCellSize, top, area.min.z + (y + 0.5f) * mapCellSize);
                    int count = Physics.RaycastNonAlloc(origin, Vector3.down, Hits, distance, ~0, QueryTriggerInteraction.Ignore);
                    float highest = float.NegativeInfinity;
                    for (int i = 0; i < count; i++)
                    {
                        Rigidbody body = Hits[i].collider.attachedRigidbody;
                        if (body != null && !body.isKinematic) continue; // player, enemies
                        highest = Mathf.Max(highest, Hits[i].point.y);
                    }
                    shape[x, y] = Mathf.Abs(highest - floorY) <= floorTolerance;
                }
            return shape;
        }

        /// <summary>Marks the room visited; the first time, spawns its enemies.</summary>
        public void Enter()
        {
            if (Visited) return;
            Visited = true;
            // The walk-in trigger is only needed for the first entry; removing it keeps enemy projectiles
            // (destroyed by any trigger they touch) from vanishing as soon as they are fired inside the room.
            if (walkInZone != null) Destroy(walkInZone.gameObject);
            foreach (EnemySpawnPoint point in GetComponentsInChildren<EnemySpawnPoint>()) point.Spawn();
            FirstEntered?.Invoke(this);
        }
    }
}
