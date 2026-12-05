using DiceNDungeon.Abilities;
using DiceNDungeon.Dice;
using DiceNDungeon.Player;
using UnityEngine;

namespace DiceNDungeon.Vfx
{
    /// <summary>
    /// Player action effects: attack, roll denied, face landed (tinted with the face color). Listens to the player's
    /// C# events like PlayerSounds. Damage effects: add a <see cref="HealthVfx"/>.
    /// </summary>
    public class PlayerVfx : MonoBehaviour
    {
        [Header("Effects (empty = none)")]
        [Tooltip("Played where the player stands when an active ability fires (e.g. the Shockwave nova).")]
        [SerializeField] private VfxEvent attack; // ability used

        [Tooltip("Played on the player when Roll is pressed but not possible.")]
        [SerializeField] private VfxEvent rollDenied; // locked roll

        [Tooltip("Played on the player when the die lands, tinted with the color of the new face.")]
        [SerializeField] private VfxEvent faceLanded; // face flash

        [Header("References (empty = looks on this GameObject)")]
        [Tooltip("Source of RollDenied / RollStarted.")]
        [SerializeField] private PlayerRoll playerRoll; // roll events

        [Tooltip("Source of FaceRolled.")]
        [SerializeField] private PlayerDie playerDie; // face events

        [Tooltip("Source of Activated.")]
        [SerializeField] private PlayerAbilities abilities; // ability events

        private bool hasRolled; // the starting face is set without a roll: no flash for it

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

        private void OnRollStarted() => hasRolled = true;

        private void OnRollDenied()
        {
            if (rollDenied != null) rollDenied.Play(transform.position, transform);
        }

        private void OnFaceRolled(DieFaceData face)
        {
            if (!hasRolled || faceLanded == null) return;
            faceLanded.Play(transform.position, transform, face != null ? face.Color : (Color?)null);
        }

        private void OnActivated(ActiveAbility ability)
        {
            if (attack != null) attack.Play(transform.position); // stays where it was cast
        }
    }
}
