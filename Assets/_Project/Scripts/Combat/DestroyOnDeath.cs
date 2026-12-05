using UnityEngine;

namespace DiceNDungeon.Combat
{
    /// <summary>Destroys the GameObject when its <see cref="Health"/> dies (enemies, breakables, training dummies).</summary>
    [RequireComponent(typeof(Health))]
    public class DestroyOnDeath : MonoBehaviour
    {
        [Tooltip("Delay before destroying, e.g. to let a death animation play.")]
        [SerializeField, Min(0f)] private float delay = 0f; // seconds

        private Health health;

        private void Awake() => health = GetComponent<Health>();
        private void OnEnable() => health.Died += OnDied;
        private void OnDisable() => health.Died -= OnDied;

        private void OnDied() => Destroy(gameObject, delay);
    }
}
