using DiceNDungeon.Abilities;
using DiceNDungeon.Dice;
using DiceNDungeon.Player;
using UnityEngine;

namespace DiceNDungeon.Audio
{
    /// <summary>
    /// Player action sounds: roll, roll denied, face landed, ability used. Listens to the player's C# events,
    /// so gameplay code never references audio. Damage / death sounds: add a <see cref="HealthSounds"/>.
    /// </summary>
    public class PlayerSounds : MonoBehaviour
    {
        [Header("Sounds (empty = silent)")]
        [Tooltip("Played when a dodge roll starts.")]
        [SerializeField] private SoundEvent roll; // die rolling

        [Tooltip("Played when Roll is pressed but the roll is not possible (cooldown, locked...).")]
        [SerializeField] private SoundEvent rollDenied; // chain / deny

        [Tooltip("Played when the die lands on a face after a roll (not for the starting face).")]
        [SerializeField] private SoundEvent faceLanded; // die settling

        [Tooltip("Played when an active ability (Attack button) fires.")]
        [SerializeField] private SoundEvent attack; // ability used

        [Header("References (empty = looks on this GameObject)")]
        [Tooltip("Source of RollStarted / RollDenied.")]
        [SerializeField] private PlayerRoll playerRoll; // roll events

        [Tooltip("Source of FaceRolled.")]
        [SerializeField] private PlayerDie playerDie; // face events

        [Tooltip("Source of Activated.")]
        [SerializeField] private PlayerAbilities abilities; // ability events

        private bool hasRolled; // the starting face is set without a roll: stay silent for it

        private void Awake()
        {
            if (playerRoll == null) playerRoll = GetComponent<PlayerRoll>();
            if (playerDie == null) playerDie = GetComponent<PlayerDie>();
            if (abilities == null) abilities = GetComponent<PlayerAbilities>();
        }

        private void OnEnable()
        {
            if (playerRoll != null)
            {
                playerRoll.RollStarted += OnRollStarted;
                playerRoll.RollDenied += OnRollDenied;
            }
            if (playerDie != null) playerDie.FaceRolled += OnFaceRolled;
            if (abilities != null) abilities.Activated += OnActivated;
        }

        private void OnDisable()
        {
            if (playerRoll != null)
            {
                playerRoll.RollStarted -= OnRollStarted;
                playerRoll.RollDenied -= OnRollDenied;
            }
            if (playerDie != null) playerDie.FaceRolled -= OnFaceRolled;
            if (abilities != null) abilities.Activated -= OnActivated;
        }

        private void OnRollStarted()
        {
            hasRolled = true;
            PlayHere(roll);
        }

        private void OnRollDenied() => PlayHere(rollDenied);

        private void OnFaceRolled(DieFaceData face)
        {
            if (hasRolled) PlayHere(faceLanded);
        }

        private void OnActivated(ActiveAbility ability) => PlayHere(attack);

        private void PlayHere(SoundEvent sound)
        {
            if (sound != null) sound.Play(transform.position);
        }
    }
}
