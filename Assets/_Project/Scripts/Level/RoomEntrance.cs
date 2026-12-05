using UnityEngine;

namespace DiceNDungeon.Level
{
    /// <summary>
    /// One-way arrival point of a room, found by ID by <see cref="RoomExit"/> (e.g. where the player appears in an arena
    /// that has no way back). For a way back, target another RoomExit instead: zones linked by ID work both ways.
    /// </summary>
    public class RoomEntrance : MonoBehaviour, IRoomArrival
    {
        [Tooltip("ID that exits use to reach this entrance (e.g. Arena). Several rooms may share one.")]
        [SerializeField] private string id = "Room"; // destination key

        [Tooltip("The player lands this far in front of the entrance (blue axis), in meters.")]
        [SerializeField, Min(0f)] private float arrivalDistance; // m

        public string Id => id;
        public Vector3 ArrivalPoint => RoomIds.InFront(transform, arrivalDistance);
        public Room Room => GetComponentInParent<Room>();

        public bool Matches(string destinationId) => RoomIds.Same(id, destinationId);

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
