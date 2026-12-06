using UnityEngine;

namespace DiceNDungeon.Player
{
    /// <summary>
    /// Finds the player whichever player prefab the scene uses: ours (<see cref="PlayerDie"/>) or any object tagged
    /// "Player" (e.g. the teammate prefab, which can also be spawned at runtime by the map generator).
    /// </summary>
    public static class PlayerLookup
    {
        public const string PlayerTag = "Player";

        /// <summary>The player's root object, or null if there is none (yet).</summary>
        public static GameObject Find()
        {
            var die = Object.FindAnyObjectByType<PlayerDie>();
            if (die != null) return die.gameObject;
            return GameObject.FindGameObjectWithTag(PlayerTag);
        }

        /// <summary>The player's root object if this collider belongs to the player, else null.</summary>
        public static GameObject FromCollider(Collider other)
        {
            var die = other.GetComponentInParent<PlayerDie>();
            if (die != null) return die.gameObject;
            Transform root = other.attachedRigidbody != null ? other.attachedRigidbody.transform : other.transform;
            return root.CompareTag(PlayerTag) ? root.gameObject : null;
        }
    }
}
