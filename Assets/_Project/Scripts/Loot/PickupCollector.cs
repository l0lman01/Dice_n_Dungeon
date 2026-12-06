using System;
using DiceNDungeon.Player;
using UnityEngine;

namespace DiceNDungeon.Loot
{
    /// <summary>
    /// Put on the player root (same GameObject as Health / PlayerStats): lets it collect <see cref="Pickup"/>s.
    /// Effects receive a <see cref="PlayerContext"/> built from this GameObject.
    /// </summary>
    public class PickupCollector : MonoBehaviour
    {
        [Tooltip("Log each collected pickup in the Console.")]
        [SerializeField] private bool debugLogs = true; // console feedback while prototyping

        private PlayerContext context;

        /// <summary>Raised after a pickup was applied (SFX, UI, stats).</summary>
        public event Action<PickupDefinition> Collected;

        private void Awake()
        {
            context = new PlayerContext(this);
        }

        /// <summary>Applies the pickup. False if none of its effects applied (the pickup stays in the world).</summary>
        public bool TryCollect(PickupDefinition definition)
        {
            if (definition == null || !definition.TryApply(context)) return false;

            if (definition.CollectSound != null) definition.CollectSound.Play(transform.position);
            if (definition.CollectVfx != null) definition.CollectVfx.Play(transform.position, transform);
            if (debugLogs) Debug.Log($"Loot: collected {definition.DisplayName}", this);
            Collected?.Invoke(definition);
            return true;
        }
    }
}
