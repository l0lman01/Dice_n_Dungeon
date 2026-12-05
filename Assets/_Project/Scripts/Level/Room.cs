using System;
using UnityEngine;

namespace DiceNDungeon.Level
{
    /// <summary>
    /// Root of a room prefab. Entering it the first time (through a <see cref="RoomExit"/>) spawns the enemies of every
    /// <see cref="EnemySpawnPoint"/> below it. Rooms can be placed by hand or by the MapMaker.
    /// </summary>
    public class Room : MonoBehaviour
    {
        [Tooltip("The room the player starts in: counts as visited and spawns its enemies when the scene starts.")]
        [SerializeField] private bool isStartRoom; // start room

        public bool Visited { get; private set; }

        /// <summary>True once the player arrived here through an exit: "Go Back" exits of this room lead to <see cref="ReturnPoint"/>.</summary>
        public bool HasReturnPoint { get; private set; }
        /// <summary>Where "Go Back" exits send the player (the door they came in from).</summary>
        public Vector3 ReturnPoint { get; private set; }
        /// <summary>The room <see cref="ReturnPoint"/> belongs to (null if it is not in a Room).</summary>
        public Room ReturnRoom { get; private set; }

        /// <summary>Raised the first time the player enters the room.</summary>
        public event Action<Room> FirstEntered;

        private Bounds? bounds;

        /// <summary>
        /// World-space extent of the room (its renderers, labels and particles excluded), used by the map.
        /// Computed once: rooms don't move.
        /// </summary>
        public Bounds WorldBounds => bounds ??= ComputeBounds();

        private void Start()
        {
            if (isStartRoom) Enter();
        }

        /// <summary>Remembers where the player came from, for "Go Back" exits. Called by the exit used to arrive here.</summary>
        public void SetReturn(Vector3 point, Room from)
        {
            HasReturnPoint = true;
            ReturnPoint = point;
            ReturnRoom = from;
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

        /// <summary>Marks the room visited; the first time, spawns its enemies.</summary>
        public void Enter()
        {
            if (Visited) return;
            Visited = true;
            foreach (EnemySpawnPoint point in GetComponentsInChildren<EnemySpawnPoint>()) point.Spawn();
            FirstEntered?.Invoke(this);
        }
    }
}
