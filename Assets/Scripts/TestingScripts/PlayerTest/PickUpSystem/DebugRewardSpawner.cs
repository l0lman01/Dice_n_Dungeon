using UnityEngine;
using UnityEngine.UI;

public class DebugRewardSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private RewardSpawner rewardSpawner;

    [Header("Spawn Position")]
    [SerializeField] private float spawnDistance = 2f;
    [SerializeField] private float spawnHeightOffset = 0.5f;

    [Header("Power-Ups")]
    [SerializeField] private PowerUpPickupData[] powerUps;

    [Header("Resources")]
    [SerializeField] private ResourcePickupData[] resources;

    [Header("UI Buttons")]
    [SerializeField] private Button spawnPowerUpButton;
    [SerializeField] private Button spawnResourceButton;

    private void Awake()
    {
        if (spawnPowerUpButton != null)
            spawnPowerUpButton.onClick.AddListener(SpawnRandomPowerUp);

        if (spawnResourceButton != null)
            spawnResourceButton.onClick.AddListener(SpawnRandomResource);
    }

    private void OnDestroy()
    {
        if (spawnPowerUpButton != null)
            spawnPowerUpButton.onClick.RemoveListener(SpawnRandomPowerUp);

        if (spawnResourceButton != null)
            spawnResourceButton.onClick.RemoveListener(SpawnRandomResource);
    }

    public void SpawnRandomPowerUp()
    {
        if (powerUps == null || powerUps.Length == 0)
        {
            Debug.LogWarning("No Power-Ups configured for debug spawning.");
            return;
        }

        PowerUpPickupData pickup =
            powerUps[Random.Range(0, powerUps.Length)];

        SpawnInFrontOfPlayer(pickup);
    }

    public void SpawnRandomResource()
    {
        if (resources == null || resources.Length == 0)
        {
            Debug.LogWarning("No Resources configured for debug spawning.");
            return;
        }

        ResourcePickupData pickup =
            resources[Random.Range(0, resources.Length)];

        SpawnInFrontOfPlayer(pickup);
    }

    private void SpawnInFrontOfPlayer(PickupData data)
    {
        if (player == null || rewardSpawner == null)
        {
            Debug.LogWarning(
                "DebugRewardSpawner is missing a player or RewardSpawner reference."
            );
            return;
        }

        Vector3 spawnPosition =
            player.position +
            player.forward * spawnDistance +
            Vector3.up * spawnHeightOffset;

        rewardSpawner.Spawn(data, spawnPosition);
    }
}