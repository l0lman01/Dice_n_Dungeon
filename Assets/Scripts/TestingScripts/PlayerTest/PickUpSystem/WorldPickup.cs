using UnityEngine;

[RequireComponent(typeof(Collider))]
public class WorldPickup : MonoBehaviour
{
    [SerializeField] private PickupData pickupData;

    private bool hasBeenCollected;

    public void Initialize(PickupData data)
    {
        pickupData = data;
        hasBeenCollected = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasBeenCollected)
            return;

        PickupCollector collector =
            other.GetComponentInParent<PickupCollector>();

        if (collector == null)
            return;

        if (collector.Collect(pickupData))
        {
            hasBeenCollected = true;
            Destroy(gameObject);
        }
    }
}