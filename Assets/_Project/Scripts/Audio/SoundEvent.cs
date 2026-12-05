using System;
using UnityEngine;

namespace DiceNDungeon.Audio
{
    /// <summary>
    /// One sound effect "event" (e.g. Enemy Hit): one or more clips picked at random, with volume, pitch variation
    /// and a minimum interval. Any script can play it: <c>[SerializeField] SoundEvent hitSound; ... hitSound.Play(position);</c>
    /// Global volume comes from GameSettings (AudioListener.volume).
    /// </summary>
    [CreateAssetMenu(menuName = "Dice n Dungeon/Audio/Sound Event", fileName = "Sound")]
    public class SoundEvent : ScriptableObject
    {
        [Tooltip("Clips picked at random (never the same twice in a row when there are several).")]
        [SerializeField] private AudioClip[] clips = Array.Empty<AudioClip>(); // variations

        [Tooltip("Volume of this sound, before the global volume setting.")]
        [SerializeField, Range(0f, 1f)] private float volume = 1f; // 0-1

        [Tooltip("Random pitch range. 1 = original. e.g. 0.9-1.1 for small variations.")]
        [SerializeField] private Vector2 pitchRange = new(0.95f, 1.05f); // min, max pitch multiplier

        [Tooltip("0 = 2D (same volume everywhere, UI / player), 1 = fully 3D (quieter with distance from the camera).")]
        [SerializeField, Range(0f, 1f)] private float spatialBlend = 0f; // 2D-3D mix

        [Tooltip("3D only: distance from the listener (camera) where the sound starts getting quieter.")]
        [SerializeField, Min(0f)] private float minDistance = 8f; // m

        [Tooltip("3D only: distance from the listener where the sound becomes silent.")]
        [SerializeField, Min(0f)] private float maxDistance = 40f; // m

        [Tooltip("Ignore plays closer together than this, so 10 enemies hit at once don't make 10 sounds.")]
        [SerializeField, Min(0f)] private float minInterval = 0.05f; // seconds (real time)

        // Global throttle shared by every user of the asset (not per-player state, so OK in a ScriptableObject).
        [NonSerialized] private float lastPlayed = float.NegativeInfinity;
        [NonSerialized] private int lastClip = -1;

        public AudioClip[] Clips => clips;
        public float Volume => volume;
        public float SpatialBlend => spatialBlend;
        public float MinDistance => minDistance;
        public float MaxDistance => maxDistance;

        /// <summary>Plays at a world position (matters only for 3D sounds). Returns false if skipped (no clip or too soon).</summary>
        public bool Play(Vector3 position)
        {
            float now = Time.unscaledTime;
            if (!SoundVariation.CanPlay(now, lastPlayed, minInterval)) return false;

            int index = SoundVariation.PickClip(clips.Length, lastClip, UnityEngine.Random.value);
            if (index < 0 || clips[index] == null) return false;

            lastPlayed = now;
            lastClip = index;
            float pitch = SoundVariation.Pitch(pitchRange.x, pitchRange.y, UnityEngine.Random.value);
            OneShotAudio.Spawn(this, clips[index], position, pitch);
            return true;
        }

        /// <summary>Plays a 2D sound (UI, stings). Same as Play at the origin.</summary>
        public bool Play() => Play(Vector3.zero);

        private void OnValidate()
        {
            if (pitchRange.y < pitchRange.x) pitchRange.y = pitchRange.x;
            if (maxDistance < minDistance) maxDistance = minDistance;
        }
    }
}
