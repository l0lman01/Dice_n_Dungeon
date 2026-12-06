
using UnityEngine;

public class EnemyDropController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CharacterHealth characterHealth;
    [SerializeField] private RewardSpawner rewardSpawner;

    [Header("Drop Settings")]
    [SerializeField] private EnemyDropTable dropTable;

    [Header("Spawn Position")]
    [SerializeField] private Vector3 spawnOffset = new Vector3(0f, 0.5f, 0f);

    private bool hasDropped;

    private void Awake()
    {
        if (characterHealth == null)
            characterHealth = GetComponent<CharacterHealth>();

        if (rewardSpawner == null)
            rewardSpawner = RewardSpawner.Instance;
    }

    private void OnEnable()
    {
        if (characterHealth != null)
            characterHealth.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        if (characterHealth != null)
            characterHealth.OnDeath -= HandleDeath;
    }

    private void HandleDeath()
    {
        if (hasDropped)
            return;

        hasDropped = true;

        if (rewardSpawner == null)
            rewardSpawner = RewardSpawner.Instance;

        if (dropTable == null || rewardSpawner == null)
        {
            Debug.LogWarning(
                $"{name}: DropTable or RewardSpawner is missing.",
                this
            );
            return;
        }

        SpawnDrops();
    }

    private void SpawnDrops()
    {
        Vector3 spawnPosition = transform.position + spawnOffset;

        foreach (EnemyDropEntry entry in dropTable.Entries)
        {
            if (entry == null || entry.PickupData == null)
                continue;

            float roll = Random.Range(0f, 100f);

            if (roll >= entry.DropChance)
                continue;

            int quantity = Random.Range(
                entry.MinQuantity,
                Mathf.Max(entry.MinQuantity, entry.MaxQuantity) + 1
            );

            for (int i = 0; i < quantity; i++)
            {
                Vector3 individualOffset = Random.insideUnitSphere * 0.5f;
                individualOffset.y = Mathf.Abs(individualOffset.y);

                rewardSpawner.Spawn(
                    entry.PickupData,
                    spawnPosition + individualOffset
                );
            }
        }
    }
}
