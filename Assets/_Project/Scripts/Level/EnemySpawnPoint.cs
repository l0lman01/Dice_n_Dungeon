using System.Collections.Generic;
using UnityEngine;

namespace DiceNDungeon.Level
{
    /// <summary>
    /// Spawns enemies when its <see cref="Room"/> is entered for the first time. Put it as a child of the room prefab.
    /// </summary>
    public class EnemySpawnPoint : MonoBehaviour
    {
        [Tooltip("Enemy prefabs; each spawn picks one at random (e.g. MeleeEnemy, RangedEnemy).")]
        [SerializeField] private GameObject[] enemies; // prefabs

        [Tooltip("How many enemies this point spawns.")]
        [SerializeField, Min(1)] private int count = 1; // enemies

        [Tooltip("Enemies after the first are spread on a circle of this radius, in meters.")]
        [SerializeField, Min(0f)] private float radius = 1.5f; // m

        public bool HasSpawned { get; private set; }

        /// <summary>Spawns the enemies once. Returns what was spawned (empty if already done or nothing set).</summary>
        public List<GameObject> Spawn()
        {
            var spawned = new List<GameObject>();
            if (HasSpawned) return spawned;
            HasSpawned = true;
            if (enemies == null || enemies.Length == 0) return spawned;

            Vector3[] offsets = RoomPicker.SpawnOffsets(count, radius, Random.Range(0f, 360f));
            foreach (Vector3 offset in offsets)
            {
                GameObject prefab = enemies[Random.Range(0, enemies.Length)];
                if (prefab == null) continue;
                spawned.Add(Instantiate(prefab, transform.position + offset, transform.rotation));
            }
            return spawned;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.25f, 0.2f);
            Gizmos.DrawWireSphere(transform.position, 0.4f);
            if (count > 1 && radius > 0f) Gizmos.DrawWireSphere(transform.position, radius);
            Gizmos.DrawLine(transform.position, transform.position + transform.forward);
        }
    }
}
