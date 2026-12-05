using System;
using DiceNDungeon.Audio;
using DiceNDungeon.Player;
using DiceNDungeon.Vfx;
using UnityEngine;

namespace DiceNDungeon.Loot
{
    /// <summary>
    /// One kind of pickup: how it looks in the world and which effects it applies when collected.
    /// Example: "Heart" = Heart prefab + Heal 3 HP.
    /// </summary>
    [CreateAssetMenu(menuName = "Dice n Dungeon/Loot/Pickup", fileName = "Pickup")]
    public class PickupDefinition : ScriptableObject
    {
        [Tooltip("Name shown in logs / UI.")]
        [SerializeField] private string displayName = "New Pickup"; // UI label

        [Tooltip("Icon for UI. Optional.")]
        [SerializeField] private Sprite icon; // UI icon

        [Tooltip("Object spawned in the world. Any visual works: colliders become triggers; a SphereCollider and a Pickup component are added if missing.")]
        [SerializeField] private GameObject worldPrefab; // visual dropped on the ground

        [Tooltip("Applied in order when collected. The pickup is consumed if at least one effect applies.")]
        [SerializeField] private LootEffect[] effects = Array.Empty<LootEffect>(); // what the pickup does

        [Tooltip("Played when collected. Optional.")]
        [SerializeField] private SoundEvent collectSound; // pickup feedback

        [Tooltip("Effect played on the player when collected. Optional.")]
        [SerializeField] private VfxEvent collectVfx; // pickup visual feedback

        public string DisplayName => displayName;
        public SoundEvent CollectSound => collectSound;
        public VfxEvent CollectVfx => collectVfx;
        public Sprite Icon => icon;
        public GameObject WorldPrefab => worldPrefab;
        public LootEffect[] Effects => effects;

        /// <summary>Applies every effect. True if at least one applied (the pickup is then consumed). Always false for a dead player.</summary>
        public bool TryApply(PlayerContext context)
        {
            if (context.Health != null && context.Health.IsDead) return false; // no looting after death

            bool anyApplied = false;
            foreach (LootEffect effect in effects)
            {
                if (effect != null && effect.TryApply(context)) anyApplied = true;
            }
            return anyApplied;
        }

        public override string ToString() => displayName;
    }
}
