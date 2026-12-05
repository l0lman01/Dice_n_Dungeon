using System.Collections.Generic;

namespace DiceNDungeon.Level
{
    /// <summary>
    /// Pure logic of the fog-of-war map: rooms are revealed when the player stands in them, and a link is drawn between
    /// two rooms once the player went from one to the other (by walking or through an exit). Generic so it can be tested
    /// without scene objects (the game uses <see cref="Room"/>).
    /// </summary>
    public class MapReveal<T> where T : class
    {
        private readonly HashSet<T> revealed = new();
        private readonly List<(T From, T To)> links = new();

        /// <summary>The room the player is in right now (null: between rooms or outside the map).</summary>
        public T Current { get; private set; }
        /// <summary>The last room the player was in (kept while between rooms, to link it with the next one).</summary>
        public T Last { get; private set; }
        public IReadOnlyCollection<T> Revealed => revealed;
        public IReadOnlyList<(T From, T To)> Links => links;

        public bool IsRevealed(T room) => room != null && revealed.Contains(room);

        /// <summary>Call every frame (or on change) with the room under the player. Returns true if the map changed.</summary>
        public bool SetCurrent(T room)
        {
            if (room == Current) return false;
            Current = room;
            if (room == null) return true; // still a change: no room highlighted any more

            revealed.Add(room);
            if (Last != null && Last != room && !HasLink(Last, room)) links.Add((Last, room));
            Last = room;
            return true;
        }

        /// <summary>True if the player went between <paramref name="a"/> and <paramref name="b"/>, in either direction.</summary>
        public bool HasLink(T a, T b)
        {
            foreach ((T from, T to) in links)
                if ((from == a && to == b) || (from == b && to == a)) return true;
            return false;
        }

        /// <summary>Forgets rooms that no longer exist (e.g. a map regenerated). Returns how many were removed.</summary>
        public int RemoveWhere(System.Predicate<T> gone)
        {
            int removed = revealed.RemoveWhere(gone);
            links.RemoveAll(l => gone(l.From) || gone(l.To));
            if (Current != null && gone(Current)) Current = null;
            if (Last != null && gone(Last)) Last = null;
            return removed;
        }
    }
}
