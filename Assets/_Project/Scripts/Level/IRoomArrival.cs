using UnityEngine;

namespace DiceNDungeon.Level
{
    /// <summary>Somewhere a <see cref="RoomExit"/> can send the player: a <see cref="RoomEntrance"/> or another RoomExit.</summary>
    public interface IRoomArrival
    {
        string Id { get; }
        /// <summary>Where the player's feet are placed on arrival.</summary>
        Vector3 ArrivalPoint { get; }
        /// <summary>The room it belongs to (null if it is not under a Room).</summary>
        Room Room { get; }
    }

    /// <summary>ID comparison shared by entrances and exits: trimmed, not case-sensitive, empty never matches.</summary>
    public static class RoomIds
    {
        public static bool Same(string a, string b) =>
            !string.IsNullOrWhiteSpace(a) && !string.IsNullOrWhiteSpace(b) &&
            string.Equals(a.Trim(), b.Trim(), System.StringComparison.OrdinalIgnoreCase);

        /// <summary>Arrival point <paramref name="distance"/> meters in front of <paramref name="t"/> (on the ground plane).</summary>
        public static Vector3 InFront(Transform t, float distance) =>
            t.position + Vector3.ProjectOnPlane(t.forward, Vector3.up).normalized * distance;
    }
}
