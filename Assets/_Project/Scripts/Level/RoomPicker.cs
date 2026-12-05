using System.Collections.Generic;
using UnityEngine;

namespace DiceNDungeon.Level
{
    /// <summary>One entrance that matches a room exit's destination ID.</summary>
    public readonly struct RoomCandidate
    {
        public Vector3 Position { get; }
        public bool Visited { get; }
        public bool IsCurrentRoom { get; }

        public RoomCandidate(Vector3 position, bool visited, bool isCurrentRoom)
        {
            Position = position;
            Visited = visited;
            IsCurrentRoom = isCurrentRoom;
        }
    }

    /// <summary>
    /// Pure logic: which entrance a room exit leads to when several share the destination ID (generated maps repeat
    /// room prefabs). Order: another room before the current one, unvisited before visited, then nearest.
    /// </summary>
    public static class RoomPicker
    {
        /// <returns>Index of the chosen candidate, or -1 if there is none.</returns>
        public static int Pick(IReadOnlyList<RoomCandidate> candidates, Vector3 from)
        {
            int best = -1;
            for (int i = 0; i < candidates.Count; i++)
            {
                if (best < 0 || IsBetter(candidates[i], candidates[best], from)) best = i;
            }
            return best;
        }

        private static bool IsBetter(RoomCandidate a, RoomCandidate b, Vector3 from)
        {
            if (a.IsCurrentRoom != b.IsCurrentRoom) return !a.IsCurrentRoom;
            if (a.Visited != b.Visited) return !a.Visited;
            return (a.Position - from).sqrMagnitude < (b.Position - from).sqrMagnitude;
        }

        /// <summary>
        /// Offsets (on the ground plane) for <paramref name="count"/> spawns: one at the center, more spread evenly on a
        /// circle of <paramref name="radius"/> starting at <paramref name="startAngle"/> degrees.
        /// </summary>
        public static Vector3[] SpawnOffsets(int count, float radius, float startAngle)
        {
            var offsets = new Vector3[Mathf.Max(0, count)];
            if (offsets.Length <= 1 || radius <= 0f) return offsets;
            float step = 360f / offsets.Length;
            for (int i = 0; i < offsets.Length; i++)
            {
                float angle = (startAngle + i * step) * Mathf.Deg2Rad;
                offsets[i] = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
            }
            return offsets;
        }
    }
}
