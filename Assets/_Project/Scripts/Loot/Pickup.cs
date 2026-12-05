using UnityEngine;

namespace DiceNDungeon.Loot
{
    /// <summary>
    /// A pickup lying in the world. When a <see cref="PickupCollector"/> touches its trigger it applies the
    /// <see cref="PickupDefinition"/>; if nothing applied (e.g. heal at full HP) it stays and retries while touched.
    /// Can be placed by hand in a scene (set the definition) or spawned by <see cref="LootSpawner"/>.
    /// </summary>
    public class Pickup : MonoBehaviour
    {
        [Tooltip("What this pickup gives. Set automatically when spawned from a loot table.")]
        [SerializeField] private PickupDefinition definition; // collected content

        [Tooltip("Time after spawning before it can be collected, so drops are visible for a moment.")]
        [SerializeField, Min(0f)] private float armDelay = 0.3f; // seconds

        [Tooltip("Spin around the vertical axis, to make loot easy to notice. 0 = no spin.")]
        [SerializeField] private float spinSpeed = 90f; // degrees per second

        private float armedAt;
        private bool collected;

        public PickupDefinition Definition => definition;

        private void Awake()
        {
            armedAt = Time.time + armDelay;

            // Every collider (root or child) becomes a trigger, so the player walks through the loot instead of bumping into it.
            Collider[] colliders = GetComponentsInChildren<Collider>();
            if (colliders.Length == 0) Debug.LogWarning($"{name}: Pickup has no Collider, it can't be collected.", this);
            foreach (Collider c in colliders) c.isTrigger = true;

            // Trigger events need a Rigidbody on one side. Keep the designer's own Rigidbody (e.g. loot that falls) if there is one.
            if (GetComponentInChildren<Rigidbody>() == null)
            {
                var body = gameObject.AddComponent<Rigidbody>();
                body.isKinematic = true;
                body.useGravity = false;
            }
        }

        /// <summary>Sets the content (used by LootSpawner right after instantiating).</summary>
        public void Initialize(PickupDefinition pickupDefinition) => definition = pickupDefinition;

        private void Update()
        {
            if (spinSpeed != 0f) transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
        }

        // Stay (not Enter) so a refused pickup is collected as soon as it becomes useful while the player stands on it.
        private void OnTriggerStay(Collider other)
        {
            if (collected || definition == null || Time.time < armedAt) return;

            PickupCollector collector = other.GetComponentInParent<PickupCollector>();
            if (collector == null || !collector.TryCollect(definition)) return;

            collected = true;
            Destroy(gameObject);
        }
    }
}
