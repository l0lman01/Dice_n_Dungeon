using DiceNDungeon.Combat;
using UnityEngine;

namespace DiceNDungeon.Audio
{
    /// <summary>
    /// Plays sounds when a <see cref="Health"/> takes damage or dies. Works for the player and for enemies:
    /// put it next to the Health and assign the sound assets (empty = silent).
    /// </summary>
    public class HealthSounds : MonoBehaviour
    {
        [Tooltip("Health to listen to. Empty = looks on this GameObject.")]
        [SerializeField] private Health health; // event source

        [Tooltip("Played on each hit that is not lethal.")]
        [SerializeField] private SoundEvent damaged; // hit sound

        [Tooltip("Played when hit points reach 0 (instead of the damaged sound).")]
        [SerializeField] private SoundEvent died; // death sound

        private void Awake()
        {
            if (health == null) health = GetComponent<Health>();
        }

        private void OnEnable()
        {
            if (health == null) return;
            health.Damaged += OnDamaged;
            health.Died += OnDied;
        }

        private void OnDisable()
        {
            if (health == null) return;
            health.Damaged -= OnDamaged;
            health.Died -= OnDied;
        }

        private void OnDamaged(DamageInfo info)
        {
            if (health.IsDead || damaged == null) return; // the death sound covers the lethal hit
            damaged.Play(transform.position);
        }

        private void OnDied()
        {
            if (died != null) died.Play(transform.position);
        }
    }
}
