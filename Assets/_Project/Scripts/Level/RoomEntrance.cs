using UnityEngine;

namespace DiceNDungeon.Level
{
    /// <summary>
    /// Arrival point of a room, found by ID by <see cref="RoomExit"/>. Put it as a child of the room, on the floor,
    /// away from the room's own exit zone.
    /// </summary>
    public class RoomEntrance : MonoBehaviour
    {
        [Tooltip("ID that exits use to reach this entrance (e.g. Corridor, Arena). Several rooms may share one.")]
        [SerializeField] private string id = "Room"; // destination key

        [Tooltip("The player lands this far in front of the entrance (blue axis). Use ~2 m when this object is also a " +
                 "RoomExit (a two-way door), so the player arrives next to the door instead of on it.")]
        [SerializeField, Min(0f)] private float arrivalDistance; // m

        public string Id => id;

        /// <summary>Where the player's feet are placed on arrival.</summary>
        public Vector3 ArrivalPoint => transform.position + Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized * arrivalDistance;

        /// <summary>The room this entrance belongs to (null if it is not under a Room).</summary>
        public Room Room => GetComponentInParent<Room>();

        public bool Matches(string destinationId) =>
            !string.IsNullOrWhiteSpace(destinationId) && string.Equals(id.Trim(), destinationId.Trim(), System.StringComparison.OrdinalIgnoreCase);

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.3f, 0.9f, 0.4f);
            Vector3 arrival = ArrivalPoint + Vector3.up * 0.5f;
            Gizmos.DrawWireSphere(arrival, 0.5f);
            Gizmos.DrawLine(transform.position + Vector3.up * 0.5f, arrival);
            Gizmos.DrawLine(arrival, arrival + transform.forward);
        }
    }
}
