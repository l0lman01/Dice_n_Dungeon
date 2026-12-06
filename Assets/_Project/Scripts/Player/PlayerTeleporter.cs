using System;
using System.Collections;
using DiceNDungeon.Audio;
using DiceNDungeon.Combat;
using DiceNDungeon.Core;
using DiceNDungeon.Vfx;
using UnityEngine;

namespace DiceNDungeon.Player
{
    /// <summary>
    /// Moves the player somewhere else in the scene behind a fade to black (room transitions). The player is frozen and
    /// invulnerable during the trip. Work that should happen while the screen is black (spawning the new room's enemies)
    /// is passed to <see cref="TryTravel"/>. Fade timings and sounds live here, so room prefabs only need a destination.
    /// Works with a CharacterController player (ours) or a Rigidbody player (e.g. the teammate prefab: list its movement
    /// scripts in Pause While Traveling).
    /// </summary>
    public class PlayerTeleporter : MonoBehaviour, IInvulnerabilitySource
    {
        [Header("Fade")]
        [Tooltip("Channel listened to by the UI screen fade. Empty = instant cut, no fade.")]
        [SerializeField] private ScreenFadeChannel fadeChannel; // drives the black overlay

        [Tooltip("Seconds to fade to black before moving.")]
        [SerializeField, Min(0f)] private float fadeOutSeconds = 0.25f; // seconds

        [Tooltip("Seconds the screen stays black after moving (enemies spawn at the start of it).")]
        [SerializeField, Min(0f)] private float holdSeconds = 0.2f; // seconds

        [Tooltip("Seconds to fade back in. The player stays invulnerable until it ends.")]
        [SerializeField, Min(0f)] private float fadeInSeconds = 0.35f; // seconds

        [Header("Feedback (empty = none)")]
        [Tooltip("Played where the player leaves.")]
        [SerializeField] private SoundEvent departSound; // whoosh out

        [Tooltip("Played where the player arrives.")]
        [SerializeField] private SoundEvent arriveSound; // whoosh in

        [Tooltip("Effect played on the player when it arrives.")]
        [SerializeField] private VfxEvent arriveVfx; // arrival flash

        [Header("Other player rigs")]
        [Tooltip("Components disabled during the trip (e.g. movement/attack scripts of a player without PlayerMotor).")]
        [SerializeField] private Behaviour[] pauseWhileTraveling; // frozen during the trip

        private CharacterController controller;
        private Rigidbody body;
        private PlayerMotor motor;

        public bool IsTraveling { get; private set; }
        public bool IsInvulnerable => IsTraveling;

        /// <summary>Raised right after the move with the position change (the camera uses it to cut instead of flying).</summary>
        public event Action<Vector3> Teleported;
        public event Action TravelStarted;
        public event Action TravelEnded;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            body = GetComponent<Rigidbody>();
            motor = GetComponent<PlayerMotor>();
        }

        private void OnDisable()
        {
            if (!IsTraveling) return;
            // Interrupted (player disabled/destroyed): never leave the screen black or the player frozen.
            if (fadeChannel != null) fadeChannel.Raise(new FadeRequest(0f, 0f));
            Unfreeze();
            IsTraveling = false;
        }

        /// <summary>
        /// Fades out, puts the feet on <paramref name="destination"/>, runs <paramref name="whileHidden"/>, fades back in.
        /// Returns false (and does nothing) if a trip is already in progress.
        /// </summary>
        public bool TryTravel(Vector3 destination, Action whileHidden = null)
        {
            if (IsTraveling || !isActiveAndEnabled) return false;
            StartCoroutine(Travel(destination, whileHidden));
            return true;
        }

        /// <summary>Instant move, no fade (debug tools, respawns). <paramref name="destination"/> = where the feet go.</summary>
        public void TeleportNow(Vector3 destination)
        {
            Vector3 rootPosition = destination + Vector3.up * RootAboveFeet();
            Vector3 delta = rootPosition - transform.position;
            if (controller != null)
            {
                bool wasEnabled = controller.enabled;
                controller.enabled = false; // a CharacterController overrides transform changes while enabled
                transform.position = rootPosition;
                controller.enabled = wasEnabled;
            }
            else
            {
                transform.position = rootPosition;
                if (body != null)
                {
                    body.position = rootPosition;
                    if (!body.isKinematic) body.linearVelocity = Vector3.zero;
                }
            }
            Physics.SyncTransforms();
            Teleported?.Invoke(delta);
        }

        private IEnumerator Travel(Vector3 destination, Action whileHidden)
        {
            IsTraveling = true;
            TravelStarted?.Invoke();
            Freeze();
            if (departSound != null) departSound.Play(transform.position);

            Fade(1f, fadeOutSeconds);
            if (fadeOutSeconds > 0f) yield return new WaitForSeconds(fadeOutSeconds);

            TeleportNow(destination);
            Freeze(); // a roll ending during the fade clears the motor override
            whileHidden?.Invoke();
            if (holdSeconds > 0f) yield return new WaitForSeconds(holdSeconds);

            if (arriveSound != null) arriveSound.Play(transform.position);
            if (arriveVfx != null) arriveVfx.Play(transform.position, transform);
            Unfreeze(); // can move again while the screen clears
            Fade(0f, fadeInSeconds);
            if (fadeInSeconds > 0f) yield return new WaitForSeconds(fadeInSeconds);

            IsTraveling = false;
            TravelEnded?.Invoke();
        }

        /// <summary>Height of the root above the feet (the root is not always at the feet).</summary>
        private float RootAboveFeet()
        {
            // CharacterController: its bottom (+ skin, to avoid sinking).
            if (controller != null) return controller.height * 0.5f - controller.center.y + controller.skinWidth;
            // Otherwise: the bottom of the root's own collider, if any (+ a little, so physics doesn't push it out).
            var own = GetComponent<Collider>();
            return own != null ? Mathf.Max(0f, transform.position.y - own.bounds.min.y) + 0.05f : 0.05f;
        }

        private void Freeze()
        {
            if (motor != null) motor.SetOverride(Vector3.zero);
            if (body != null && !body.isKinematic) body.linearVelocity = Vector3.zero;
            if (pauseWhileTraveling == null) return;
            foreach (Behaviour b in pauseWhileTraveling)
                if (b != null) b.enabled = false;
        }

        private void Unfreeze()
        {
            if (motor != null) motor.ClearOverride();
            if (pauseWhileTraveling == null) return;
            foreach (Behaviour b in pauseWhileTraveling)
                if (b != null) b.enabled = true;
        }

        private void Fade(float alpha, float seconds)
        {
            if (fadeChannel != null) fadeChannel.Raise(new FadeRequest(alpha, seconds));
        }
    }
}
