using System.Collections.Generic;
using DiceNDungeon.Combat;
using UnityEngine;

namespace DiceNDungeon.Loot
{
    /// <summary>
    /// Drops loot from a <see cref="LootTable"/>: automatically when its Health dies (enemies, breakables),
    /// or when <see cref="Drop"/> is called (chests, scripted rewards, UnityEvents).
    /// </summary>
    public class LootDropper : MonoBehaviour
    {
        [Tooltip("Table rolled when dropping.")]
        [SerializeField] private LootTable lootTable; // what can drop

        [Tooltip("Drop when this Health dies. Empty = looks on this GameObject. None found = only Drop() drops.")]
        [SerializeField] private Health health; // death trigger

        [Tooltip("Height above this object's pivot where loot appears.")]
        [SerializeField] private float spawnHeight = 0.5f; // m

        [Tooltip("Loot is scattered randomly within this radius around the object.")]
        [SerializeField, Min(0f)] private float scatterRadius = 1f; // m

        private readonly List<PickupDefinition> results = new();

        public LootTable LootTable => lootTable;

        private void Awake()
        {
            if (health == null) health = GetComponent<Health>();
        }

        private void OnEnable()
        {
            if (health != null) health.Died += Drop;
        }

        private void OnDisable()
        {
            if (health != null) health.Died -= Drop;
        }

        /// <summary>Rolls the table and spawns the result around this object.</summary>
        public void Drop()
        {
            if (lootTable == null)
            {
                Debug.LogWarning($"{name}: LootDropper has no Loot Table.", this);
                return;
            }

            results.Clear();
            lootTable.Roll(() => Random.value, results);
            LootSpawner.SpawnAll(results, transform.position + Vector3.up * spawnHeight, scatterRadius);
        }
    }
}
