
using System;
using UnityEngine;

[Serializable]
public class EnemyDropEntry
{
    [Header("Pickup")]
    [SerializeField] private PickupData pickupData;

    [Header("Drop Chance")]
    [SerializeField, Range(0f, 100f)]
    private float dropChance = 25f;

    [Header("Quantity")]
    [SerializeField, Min(1)]
    private int minQuantity = 1;

    [SerializeField, Min(1)]
    private int maxQuantity = 1;

    public PickupData PickupData => pickupData;
    public float DropChance => dropChance;
    public int MinQuantity => minQuantity;
    public int MaxQuantity => maxQuantity;
}

[CreateAssetMenu(
    fileName = "EnemyDropTable",
    menuName = "Dice N Dungeon/Drops/Enemy Drop Table"
)]
public class EnemyDropTable : ScriptableObject
{
    [SerializeField]
    private EnemyDropEntry[] entries;

    public EnemyDropEntry[] Entries => entries;
}
