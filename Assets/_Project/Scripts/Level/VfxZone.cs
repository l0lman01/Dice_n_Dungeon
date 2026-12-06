using DiceNDungeon.Vfx;
using UnityEngine;

namespace DiceNDungeon.Level
{
    /// <summary>Plays a visual effect when the player enters (test pads, traps, scripted moments).</summary>
    public class VfxZone : PlayerZone
    {
        [Tooltip("Effect played at this zone's position when the player enters.")]
        [SerializeField] private VfxEvent effect; // played on enter

        [Tooltip("Looping effects only (projectile orb, casting): seconds before stopping it.")]
        [SerializeField, Min(0.1f)] private float loopDuration = 2f; // seconds

        private GameObject looping; // current looping instance, if any

        protected override void OnPlayerEnter(GameObject player)
        {
            if (effect == null) return;
            GameObject instance = effect.Play(transform.position);
            if (instance == null) return;

            ParticleSystem system = instance.GetComponentInChildren<ParticleSystem>();
            if (system == null || !system.main.loop) return; // one-shot: cleans itself up
            VfxEvent.Stop(looping);
            looping = instance;
            Destroy(instance, loopDuration);
        }
    }
}
