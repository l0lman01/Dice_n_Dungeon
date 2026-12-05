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

        public string Id => id;

        /// <summary>The room this entrance belongs to (null if it is not under a Room).</summary>
        public Room Room => GetComponentInParent<Room>();

        public bool Matches(string destinationId) =>
            !string.IsNullOrWhiteSpace(destinationId) && string.Equals(id.Trim(), destinationId.Trim(), System.StringComparison.OrdinalIgnoreCase);

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.3f, 0.9f, 0.4f);
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.5f, 0.5f);
            Gizmos.DrawLine(transform.position + Vector3.up * 0.5f, transform.position + Vector3.up * 0.5f + transform.forward);
        }
    }
}
