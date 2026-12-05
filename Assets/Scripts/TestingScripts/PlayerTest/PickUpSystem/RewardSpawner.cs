using UnityEngine;

public class RewardSpawner : MonoBehaviour
{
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