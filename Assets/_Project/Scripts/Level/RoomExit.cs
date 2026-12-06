using System.Collections.Generic;
using DiceNDungeon.Player;
using UnityEngine;

namespace DiceNDungeon.Level
{
    /// <summary>
    /// Teleport trigger zone. Linked zones work both ways: zone A (ID "A", Destination "B") sends the player to zone B,
    /// and zone B sends them back to A, either with Destination "A" or with an empty Destination (= back to the zone that
    /// leads here). The player lands in front of the destination zone; stepping on it again takes them back. The trip is a
    /// fade to black (see <see cref="PlayerTeleporter"/>), and the destination room's enemies spawn while the screen is black.
    /// If several zones/entrances share the destination ID, an unvisited room is preferred, then the nearest.
    /// </summary>
    public class RoomExit : PlayerZone, IRoomArrival
    {
        [Tooltip("This zone's name, so other zones can send the player here (e.g. Hall_North). Not case-sensitive.")]
        [SerializeField] private string id; // own key

        [Tooltip("Zone (or RoomEntrance) to reach. Empty = back to the zone that leads here (the other end of the pair).")]
        [SerializeField] private string destinationId; // target key

        [Tooltip("When the player arrives at this zone, they land this far in front of it (blue axis), in meters. " +
                 "0 = on the zone itself (they step off and back on to use it).")]
        [SerializeField, Min(0f)] private float arrivalDistance = 2.5f; // m

        private RoomExit cameFrom; // last zone that sent the player here (used when Destination is empty)

        public string Id => id;
        public string DestinationId => destinationId;
        public Vector3 ArrivalPoint => RoomIds.InFront(transform, arrivalDistance);
        public Room Room => GetComponentInParent<Room>();

        /// <summary>Sets the IDs of a zone created at runtime (e.g. by <see cref="RoomLinker"/>).</summary>
        public void Link(string ownId, string destination, float arrival)
        {
            id = ownId;
            destinationId = destination;
            arrivalDistance = Mathf.Max(0f, arrival);
        }

        protected override void OnPlayerEnter(GameObject player)
        {
            var teleporter = player.GetComponent<PlayerTeleporter>();
            if (teleporter == null)
            {
                Debug.LogWarning($"{name}: the player has no PlayerTeleporter, cannot travel.", this);
                return;
            }
            if (teleporter.IsTraveling) return; // also ignores arriving on this zone

            IRoomArrival target = FindDestination();
            if (target == null)
            {
                Debug.LogWarning(string.IsNullOrWhiteSpace(destinationId)
                    ? $"{name}: empty Destination and no zone leads to '{id}': nowhere to go back to."
                    : $"{name}: no RoomExit or RoomEntrance with ID '{destinationId}' in the scene.", this);
                return;
            }

            Room room = target.Room;
            var targetZone = target as RoomExit;
            teleporter.TryTravel(target.ArrivalPoint, () =>
            {
                if (targetZone != null) targetZone.cameFrom = this; // its way back is this zone
                if (room != null) room.Enter();
            });
        }

        /// <summary>Where this zone sends the player right now (null if nowhere).</summary>
        public IRoomArrival FindDestination()
        {
            if (!string.IsNullOrWhiteSpace(destinationId)) return Pick(Arrivals(destinationId));

            // Empty destination: back where the player came from, or else to a zone whose destination is this one.
            if (cameFrom != null) return cameFrom;
            var pointingHere = new List<IRoomArrival>();
            foreach (RoomExit exit in FindObjectsByType<RoomExit>())
                if (exit != this && RoomIds.Same(exit.destinationId, id)) pointingHere.Add(exit);
            return Pick(pointingHere);
        }

        private List<IRoomArrival> Arrivals(string wanted)
        {
            var found = new List<IRoomArrival>();
            foreach (RoomEntrance entrance in FindObjectsByType<RoomEntrance>())
                if (entrance.Matches(wanted)) found.Add(entrance);
            foreach (RoomExit exit in FindObjectsByType<RoomExit>())
                if (exit != this && RoomIds.Same(exit.id, wanted)) found.Add(exit);
            return found;
        }

        private IRoomArrival Pick(List<IRoomArrival> options)
        {
            Room current = Room;
            var candidates = new List<RoomCandidate>(options.Count);
            foreach (IRoomArrival option in options)
            {
                Room room = option.Room;
                candidates.Add(new RoomCandidate(option.ArrivalPoint, room != null && room.Visited, room != null && room == current));
            }
            int index = RoomPicker.Pick(candidates, transform.position);
            return index >= 0 ? options[index] : null;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.4f, 0.6f, 1f);
            foreach (Collider c in GetComponentsInChildren<Collider>()) Gizmos.DrawWireCube(c.bounds.center, c.bounds.size);
            Vector3 arrival = ArrivalPoint + Vector3.up * 0.5f;
            Gizmos.DrawWireSphere(arrival, 0.4f); // where arriving players land
            Gizmos.DrawLine(transform.position + Vector3.up * 0.5f, arrival);
        }
    }
}
