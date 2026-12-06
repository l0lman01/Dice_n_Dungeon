
using UnityEngine;

public class RewardSpawner : MonoBehaviour
{
    public static RewardSpawner Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError(
                "Multiple RewardSpawner instances detected.",
                this
            );

            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public bool Spawn(PickupData data, Vector3 position)
    {
        if (data == null || data.WorldPrefab == null)
        {
            Debug.LogWarning("Pickup data or world prefab is missing.");
            return false;
        }

        GameObject instance = Instantiate(
            data.WorldPrefab,
            position,
            Quaternion.identity
        );

        WorldPickup worldPickup =
            instance.GetComponent<WorldPickup>();

        if (worldPickup == null)
        {
            Debug.LogError(
                $"Prefab {data.WorldPrefab.name} has no WorldPickup component."
            );

            Destroy(instance);
            return false;
        }

        worldPickup.Initialize(data);
        return true;
    }
}
