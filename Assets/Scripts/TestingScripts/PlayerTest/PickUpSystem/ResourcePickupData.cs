using UnityEngine;

public enum ResourceType
{
    Health,
    Shield
}

[CreateAssetMenu(
    fileName = "ResourcePickup",
    menuName = "Dice N Dungeon/Pickups/Resource"
)]
public class ResourcePickupData : PickupData
{
    [Header("Resource")]
    [SerializeField] private ResourceType resourceType;
    [Min(1)]
    [SerializeField] private int amount = 1;

    public ResourceType Type => resourceType;
    public int Amount => amount;
}