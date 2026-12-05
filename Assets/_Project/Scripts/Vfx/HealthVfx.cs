using DiceNDungeon.Combat;
using UnityEngine;

namespace DiceNDungeon.Vfx
{
    /// <summary>
    /// Plays effects when a <see cref="Health"/> takes damage or dies (player and enemies), like HealthSounds for sound.
    /// </summary>
    public class HealthVfx : MonoBehaviour
    {
        [Tooltip("Health to listen to. Empty = looks on this GameObject.")]
        [SerializeField] private Health health; // event source

        [Tooltip("Played at the hit point on each hit that is not lethal.")]
        [SerializeField] private VfxEvent damaged; // hit effect

        [Tooltip("Played when hit points reach 0 (instead of the damaged effect).")]
        [SerializeField] private VfxEvent died; // death effect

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
            if (health.IsDead || damaged == null) return; // the death effect covers the lethal hit
            Vector3 at = info.HitPoint != Vector3.zero ? info.HitPoint : transform.position;
            damaged.Play(at);
        }

        private void OnDied()
        {
            if (died != null) died.Play(transform.position);
        }
    }
}
