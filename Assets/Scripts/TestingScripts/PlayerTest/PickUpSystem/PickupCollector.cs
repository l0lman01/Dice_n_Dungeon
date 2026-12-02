using UnityEngine;

public interface IResourceReceiver
{
    bool TryReceiveResource(ResourceType type, int amount);
}

public class PickupCollector : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DiceEquipment diceEquipment;
    [SerializeField] private MonoBehaviour resourceReceiverComponent;

    private IResourceReceiver resourceReceiver;

    private void Awake()
    {
        if (diceEquipment == null)
            diceEquipment = GetComponent<DiceEquipment>();

        if (resourceReceiverComponent == null)
            resourceReceiverComponent = GetComponent<CharacterHealth>();

        resourceReceiver =
            resourceReceiverComponent as IResourceReceiver;
    }

    public bool Collect(PickupData data)
    {
        if (data == null)
            return false;

        if (data is PowerUpPickupData powerUp)
            return CollectPowerUp(powerUp);

        if (data is ResourcePickupData resource)
            return CollectResource(resource);

        Debug.LogWarning(
            $"Pickup type not supported: {data.GetType().Name}"
        );

        return false;
    }

    private bool CollectPowerUp(PowerUpPickupData pickup)
    {
        if (diceEquipment == null || pickup.EffectData == null)
            return false;

        diceEquipment.EquipEffect(pickup.EffectData);
        return true;
    }

    private bool CollectResource(ResourcePickupData pickup)
    {
        if (resourceReceiver == null)
        {
            Debug.LogWarning(
                "No IResourceReceiver found on the player."
            );
            return false;
        }

        return resourceReceiver.TryReceiveResource(
            pickup.Type,
            pickup.Amount
        );
    }
}