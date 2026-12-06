using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DiceNDungeon.Level
{
    /// <summary>
    /// For grid layouts with rooms spread apart (e.g. the MapMaker with a large spacing): once the rooms exist, puts a
    /// linked pair of teleport zones (<see cref="RoomExit"/>) on the facing doorways of every two neighbouring rooms.
    /// Stepping on the east door of a room lands you at the west door of the room to its east, and back.
    /// Put it anywhere in the scene; it runs one frame after start, when the generator has placed the rooms.
    /// </summary>
    public class RoomLinker : MonoBehaviour
    {
        [Tooltip("Width of a room's floor (rooms are assumed square), in meters. Doors go on its edges.")]
        [SerializeField, Min(1f)] private float roomSize = 60f; // m

        [Tooltip("How far inside the room's edge the door zones sit.")]
        [SerializeField, Min(0f)] private float doorInset = 4f; // m

        [Tooltip("Side of the door pad.")]
        [SerializeField, Min(0.5f)] private float doorSize = 2.5f; // m

        [Tooltip("Players arriving through a door land this far in front of it, towards the room's center.")]
        [SerializeField, Min(0f)] private float arrivalDistance = 3f; // m

        [Tooltip("Grid step between two neighbouring rooms. 0 = found from the room positions.")]
        [SerializeField, Min(0f)] private float gridStep; // m

        [Tooltip("Material of the door pads (e.g. Prefabs/TestRoom/Portal).")]
        [SerializeField] private Material doorMaterial; // pad look

        public int DoorCount { get; private set; }

        private IEnumerator Start()
        {
            yield return null; // the generator instantiates the rooms in its own Start
            Link();
        }

        /// <summary>Creates the door zones between neighbouring rooms (call once).</summary>
        public void Link()
        {
            var rooms = new List<Room>(FindObjectsByType<Room>());
            var positions = new List<Vector2>(rooms.Count);
            foreach (Room room in rooms) positions.Add(new Vector2(room.transform.position.x, room.transform.position.z));

            float step = gridStep > 0f ? gridStep : RoomGrid.FindStep(positions);
            foreach (RoomNeighbours pair in RoomGrid.Neighbours(positions, step))
            {
                string a = Key(positions[pair.A], step), b = Key(positions[pair.B], step);
                string doorA = a + RoomGrid.DirectionName(pair.Direction);
                string doorB = b + RoomGrid.DirectionName(-pair.Direction);
                CreateDoor(rooms[pair.A], pair.Direction, doorA, doorB);
                CreateDoor(rooms[pair.B], -pair.Direction, doorB, doorA);
            }
        }

        private static string Key(Vector2 position, float step) =>
            step > 0f ? $"R{Mathf.RoundToInt(position.x / step)},{Mathf.RoundToInt(position.y / step)}:" : $"R{position}:";

        private void CreateDoor(Room room, Vector2Int direction, string id, string destination)
        {
            Vector3 outward = new(direction.x, 0f, direction.y);
            GameObject pad = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pad.name = $"Door {id} -> {destination}";
            pad.transform.SetParent(room.transform, true);
            pad.transform.SetPositionAndRotation(
                room.transform.position + outward * (roomSize * 0.5f - doorInset) + Vector3.up * 0.1f,
                Quaternion.LookRotation(-outward)); // blue axis into the room: arrivals land inside
            pad.transform.localScale = new Vector3(doorSize, 0.2f, doorSize);
            pad.GetComponent<BoxCollider>().size = new Vector3(1f, 15f, 1f); // 3 m tall trigger
            if (doorMaterial != null) pad.GetComponent<Renderer>().sharedMaterial = doorMaterial;
            pad.AddComponent<RoomExit>().Link(id, destination, arrivalDistance);
            DoorCount++;
        }
    }
}
