using UnityEngine;

namespace DiceNDungeon.Level
{
    /// <summary>
    /// Trigger covering a room's floor, created at runtime by <see cref="Room"/> (Enter On Walk In): walking into the room
    /// counts as entering it (first visit spawns its enemies), like arriving through a teleport zone.
    /// </summary>
    public class RoomWalkInZone : PlayerZone
    {
        private Room room;

        /// <summary>Creates the trigger under <paramref name="owner"/>, covering <paramref name="area"/> (world space).</summary>
        public static RoomWalkInZone Create(Room owner, Bounds area)
        {
            var go = new GameObject("Walk-in Area") { layer = 2 }; // Ignore Raycast: invisible to ground checks and attacks
            go.transform.SetParent(owner.transform, false);
            go.transform.SetPositionAndRotation(area.center, Quaternion.identity);
            go.transform.localScale = Vector3.one;
            var box = go.AddComponent<BoxCollider>();
            box.size = area.size;
            var zone = go.AddComponent<RoomWalkInZone>(); // Awake makes the collider a trigger
            zone.room = owner;
            return zone;
        }

        protected override void OnPlayerEnter(GameObject player)
        {
            if (room != null) room.Enter();
        }
    }
}
