using System.Collections.Generic;
using DiceNDungeon.Combat;
using UnityEngine;

namespace DiceNDungeon.Level
{
    /// <summary>
    /// Hazard (spikes, fire...): damages every <see cref="IDamageable"/> inside it at a fixed interval.
    /// Rolling through it works thanks to the roll's invulnerability frames.
    /// </summary>
    public class DamageZone : MonoBehaviour
    {
        [Tooltip("Damage dealt on each tick.")]
        [SerializeField, Min(0f)] private float damage = 1f; // damage points

        [Tooltip("Time between two hits on the same target.")]
        [SerializeField, Min(0.05f)] private float interval = 1f; // seconds

        private readonly Dictionary<IDamageable, float> nextHit = new();

        private void Awake() => PlayerZone.MakeTrigger(gameObject);

        private void OnTriggerStay(Collider other)
        {
            var target = other.GetComponentInParent<IDamageable>();
            if (target == null) return;
            if (nextHit.TryGetValue(target, out float time) && Time.time < time) return;

            nextHit[target] = Time.time + interval;
            target.TakeDamage(new DamageInfo(damage, gameObject, other.ClosestPoint(transform.position)));
        }

        private void OnTriggerExit(Collider other)
        {
            var target = other.GetComponentInParent<IDamageable>();
            if (target != null) nextHit.Remove(target); // stepping back in hurts again right away
        }
    }
}
