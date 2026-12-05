using UnityEngine;

namespace DiceNDungeon.Audio
{
    /// <summary>
    /// Temporary AudioSource created by <see cref="SoundEvent.Play(Vector3)"/>: plays one clip, then destroys itself.
    /// Survives scene loads (a menu click is not cut by the scene change) and uses real time (works while paused).
    /// </summary>
    public class OneShotAudio : MonoBehaviour
    {
        private const float Margin = 0.1f; // s, extra time before destroying

        private float destroyAt; // unscaled time

        public AudioSource Source { get; private set; }
        public SoundEvent Sound { get; private set; }

        public static OneShotAudio Spawn(SoundEvent sound, AudioClip clip, Vector3 position, float pitch)
        {
            var go = new GameObject($"SFX {sound.name}");
            go.transform.position = position;
            DontDestroyOnLoad(go);

            var oneShot = go.AddComponent<OneShotAudio>();
            oneShot.Sound = sound;
            AudioSource source = oneShot.Source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.clip = clip;
            source.volume = sound.Volume;
            source.pitch = Mathf.Max(0.01f, pitch);
            source.spatialBlend = sound.SpatialBlend;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = sound.MinDistance;
            source.maxDistance = sound.MaxDistance;
            source.ignoreListenerPause = true; // UI sounds keep playing if AudioListener.pause is used
            source.Play();

            oneShot.destroyAt = Time.unscaledTime + clip.length / source.pitch + Margin;
            return oneShot;
        }

        private void Update()
        {
            if (Time.unscaledTime >= destroyAt) Destroy(gameObject);
        }
    }
}
