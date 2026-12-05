using DiceNDungeon.Audio;
using UnityEngine;

namespace DiceNDungeon.Level
{
    /// <summary>Plays a sound when the player enters (sound test pads, door creaks, ambience stingers).</summary>
    public class SoundZone : PlayerZone
    {
        [Tooltip("Sound played at this zone's position when the player enters.")]
        [SerializeField] private SoundEvent sound; // played on enter

        public SoundEvent Sound => sound;

        protected override void OnPlayerEnter(GameObject player)
        {
            if (sound != null) sound.Play(transform.position);
        }
    }
}
