using UnityEngine;

namespace DiceNDungeon.Vfx
{
    /// <summary>
    /// One visual effect "event" (e.g. Enemy Hit): a particle prefab plus tint, size and offset, so the same effect can be
    /// reused in several colors. Any script can play it: <c>[SerializeField] VfxEvent hitVfx; ... hitVfx.Play(position);</c>
    /// One-shot effects clean themselves up; looping ones (projectile orb, casting) live until <see cref="Stop"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "Dice n Dungeon/VFX/Vfx Event", fileName = "Vfx")]
    public class VfxEvent : ScriptableObject
    {
        [Tooltip("Particle prefab spawned. Use the one-shot prefabs in _Project/Prefabs/VFX (FX_*).")]
        [SerializeField] private GameObject prefab; // the effect

        [Tooltip("Color multiplied into the particles. White = original colors.")]
        [SerializeField] private Color tint = Color.white; // recolor

        [Tooltip("Particle size multiplier. 1 = prefab size.")]
        [SerializeField, Min(0.01f)] private float size = 1f; // scale factor

        [Tooltip("Offset from the play position (or from the followed object), e.g. Y = 2 to show above the head.")]
        [SerializeField] private Vector3 offset; // m

        public GameObject Prefab => prefab;
        public Color TintColor => tint;
        public float Size => size;

        /// <summary>Spawns the effect at a world position. Returns the instance (null if no prefab).</summary>
        public GameObject Play(Vector3 position) => Play(position, null, null);

        /// <summary>Spawns the effect attached to <paramref name="follow"/> (it moves with it). Null = stays in place.</summary>
        public GameObject Play(Vector3 position, Transform follow) => Play(position, follow, null);

        /// <param name="tintOverride">Replaces the asset's tint for this play (e.g. the color of the face that was rolled).</param>
        public GameObject Play(Vector3 position, Transform follow, Color? tintOverride)
        {
            if (prefab == null) return null;

            GameObject instance = Instantiate(prefab, position + offset, Quaternion.identity, follow);
            Color color = tintOverride ?? tint;
            float lifetime = 0f;
            foreach (ParticleSystem system in instance.GetComponentsInChildren<ParticleSystem>())
            {
                ParticleSystem.MainModule main = system.main;
                main.startSizeMultiplier *= size;
                ParticleSystem.MinMaxGradient start = main.startColor;
                start.colorMin = VfxTiming.Tint(start.colorMin, color);
                start.colorMax = VfxTiming.Tint(start.colorMax, color);
                start.color = VfxTiming.Tint(start.color, color);
                main.startColor = start;
                float seconds = VfxTiming.TotalLifetime(main.loop, main.duration, main.startDelay.constantMax, main.startLifetime.constantMax);
                lifetime = Mathf.Max(lifetime, seconds / Mathf.Max(0.01f, main.simulationSpeed)); // faster playback ends sooner
            }

            if (!float.IsPositiveInfinity(lifetime)) Destroy(instance, lifetime + 0.1f); // one-shot: clean up (game time)
            return instance;
        }

        /// <summary>
        /// Ends a looping effect (projectile orb, casting) right away. The pack's particles live a long time and loop
        /// their flipbook, so waiting for them to fade would keep them on screen: they are cleared instead.
        /// </summary>
        public static void Stop(GameObject instance)
        {
            if (instance != null) Destroy(instance);
        }
    }
}
