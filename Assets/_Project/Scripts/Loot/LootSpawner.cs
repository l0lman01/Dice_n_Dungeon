using System.Collections.Generic;
using UnityEngine;

namespace DiceNDungeon.Loot
{
    /// <summary>
    /// Spawns pickups in the world (stateless helper used by LootDropper and debug tools).
    /// Makes any prefab collectable: adds a SphereCollider (if the hierarchy has no collider) and a Pickup component if missing.
    /// </summary>
    public static class LootSpawner
    {
        private const float FallbackSize = 0.4f; // m, sphere shown when a pickup has no prefab

        /// <summary>Spawns each pickup at a random point within <paramref name="scatterRadius"/> meters of <paramref name="center"/> (on the XZ plane).</summary>
        public static void SpawnAll(IReadOnlyList<PickupDefinition> pickups, Vector3 center, float scatterRadius)
        {
            foreach (PickupDefinition definition in pickups)
            {
                Vector2 offset = Random.insideUnitCircle * Mathf.Max(0f, scatterRadius);
                Spawn(definition, center + new Vector3(offset.x, 0f, offset.y));
            }
        }

        /// <summary>Spawns one pickup. Returns the created object (null if the definition is null).</summary>
        public static Pickup Spawn(PickupDefinition definition, Vector3 position)
        {
            if (definition == null) return null;

            GameObject instance;
            if (definition.WorldPrefab != null)
            {
                instance = Object.Instantiate(definition.WorldPrefab, position, Quaternion.identity);
            }
            else
            {
                Debug.LogWarning($"Loot: pickup '{definition.name}' has no World Prefab, spawning a placeholder sphere.", definition);
                instance = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                instance.transform.SetPositionAndRotation(position, Quaternion.identity);
                instance.transform.localScale = Vector3.one * FallbackSize;
            }
            instance.name = $"Pickup ({definition.DisplayName})";

            // Before Pickup.Awake, which turns every collider of the hierarchy into a trigger.
            if (instance.GetComponentInChildren<Collider>() == null) instance.AddComponent<SphereCollider>().isTrigger = true;

            if (!instance.TryGetComponent(out Pickup pickup)) pickup = instance.AddComponent<Pickup>();
            pickup.Initialize(definition);
            return pickup;
        }
    }
}
