using DiceNDungeon.Player;
using UnityEngine;

namespace DiceNDungeon.Level
{
    /// <summary>
    /// Base of trigger zones that react to the player (sound pads, exits...). Makes its colliders triggers and adds a
    /// kinematic Rigidbody so trigger events fire with the player's CharacterController.
    /// </summary>
    public abstract class PlayerZone : MonoBehaviour
    {
        [Tooltip("React only the first time the player enters.")]
        [SerializeField] private bool once; // single use

        private bool used;

        protected virtual void Awake() => MakeTrigger(gameObject);

        /// <summary>Turns every collider under <paramref name="target"/> into a trigger and ensures a kinematic Rigidbody.</summary>
        public static void MakeTrigger(GameObject target)
        {
            foreach (Collider c in target.GetComponentsInChildren<Collider>()) c.isTrigger = true;
            if (target.GetComponentInChildren<Rigidbody>() != null) return;
            var body = target.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (used || other.GetComponentInParent<PlayerDie>() == null) return;
            if (once) used = true;
            OnPlayerEnter(other.GetComponentInParent<PlayerDie>().gameObject);
        }

        /// <param name="player">The player's root GameObject.</param>
        protected abstract void OnPlayerEnter(GameObject player);
    }
}
