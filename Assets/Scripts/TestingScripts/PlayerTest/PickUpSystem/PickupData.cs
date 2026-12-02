using UnityEngine;

public abstract class PickupData : ScriptableObject
{
    [Header("General")]
    [SerializeField] private string pickupName;
    [SerializeField] private GameObject worldPrefab;
    [SerializeField] private Sprite icon;

    public string PickupName => pickupName;
    public GameObject WorldPrefab => worldPrefab;
    public Sprite Icon => icon;
}