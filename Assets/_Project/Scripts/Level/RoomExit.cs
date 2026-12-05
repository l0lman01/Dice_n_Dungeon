using System.Collections.Generic;
using DiceNDungeon.Player;
using UnityEngine;

namespace DiceNDungeon.Level
{
    /// <summary>
    /// Trigger zone that sends the player to a <see cref="RoomEntrance"/> with the matching ID, behind a fade to black
    /// (see <see cref="PlayerTeleporter"/>). The destination room's enemies spawn while the screen is black.
    /// If several entrances share the ID, an unvisited room is preferred, then the nearest.
    /// </summary>
    public class RoomExit : PlayerZone
    {
        [Tooltip("ID of the RoomEntrance to reach (e.g. Corridor). Not case-sensitive. Ignored when Go Back is on.")]
        [SerializeField] private string destinationId = "Room"; // entrance key

        [Tooltip("Send the player back to the door they came into this room from (rooms with a single door). " +
                 "Put a RoomEntrance on the same object so this door is also where the player arrives.")]
        [SerializeField] private bool goBack; // return trip

        public string DestinationId => destinationId;
        public bool GoBack => goBack;

        protected override void OnPlayerEnter(GameObject player)
        {
            var teleporter = player.GetComponent<PlayerTeleporter>();
            if (teleporter == null)
            {
                Debug.LogWarning($"{name}: the player has no PlayerTeleporter, cannot travel.", this);
                return;
            }
            if (teleporter.IsTraveling) return; // also ignores the arrival when an entrance sits on this exit (two-way door)

            Room current = GetComponentInParent<Room>();
            if (goBack)
            {
                if (current == null || !current.HasReturnPoint)
                {
                    Debug.LogWarning($"{name}: Go Back, but the player did not arrive in this room through an exit.", this);
                    return;
                }
                Room previous = current.ReturnRoom;
                // A return trip does not overwrite the previous room's own way back (A -> B -> back keeps A's return).
                teleporter.TryTravel(current.ReturnPoint, () =>
                {
                    if (previous != null) previous.Enter();
                });
                return;
            }

            RoomEntrance entrance = FindDestination();
            if (entrance == null)
            {
                Debug.LogWarning($"{name}: no RoomEntrance with ID '{destinationId}' in the scene.", this);
                return;
            }

            Room room = entrance.Room;
            Vector3 returnPoint = ReturnPoint;
            teleporter.TryTravel(entrance.ArrivalPoint, () =>
            {
                if (room == null) return;
                room.Enter();
                room.SetReturn(returnPoint, current);
            });
        }

        /// <summary>Where "Go Back" from the destination room lands: this door's arrival point, or this exit itself.</summary>
        private Vector3 ReturnPoint
        {
            get
            {
                var ownEntrance = GetComponent<RoomEntrance>();
                return ownEntrance != null ? ownEntrance.ArrivalPoint : transform.position;
            }
        }

        /// <summary>The entrance this exit leads to right now (null if none matches).</summary>
        public RoomEntrance FindDestination()
        {
            Room current = GetComponentInParent<Room>();
            var matches = new List<RoomEntrance>();
            var candidates = new List<RoomCandidate>();
            foreach (RoomEntrance entrance in FindObjectsByType<RoomEntrance>())
            {
                if (!entrance.Matches(destinationId)) continue;
                Room room = entrance.Room;
                matches.Add(entrance);
                candidates.Add(new RoomCandidate(entrance.transform.position,
                    room != null && room.Visited,
                    room != null && room == current));
            }
            int index = RoomPicker.Pick(candidates, transform.position);
            return index >= 0 ? matches[index] : null;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.4f, 0.6f, 1f);
            foreach (Collider c in GetComponentsInChildren<Collider>()) Gizmos.DrawWireCube(c.bounds.center, c.bounds.size);
        }
    }
}
