using UnityEngine;

[CreateAssetMenu(
    fileName = "PowerUpPickup",
    menuName = "Dice N Dungeon/Pickups/Power-Up"
)]
public class PowerUpPickupData : PickupData
{
    [Header("Power-Up")]
    [SerializeField] private EffectData effectData;

    public EffectData EffectData => effectData;
}