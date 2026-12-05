using DiceNDungeon.Audio;
using UnityEngine;
using UnityEngine.UIElements;

namespace DiceNDungeon.UI
{
    /// <summary>
    /// Shared set of UI sounds (button presses, splash, end-of-run stings), assigned to the UI controllers.
    /// Every field is optional: an empty one stays silent.
    /// </summary>
    [CreateAssetMenu(menuName = "Dice n Dungeon/Audio/UI Sounds", fileName = "UISounds")]
    public class UISounds : ScriptableObject
    {
        private const string BackButtonSuffix = "BackButton";

        [Tooltip("Played when any button is pressed (except Back buttons).")]
        [SerializeField] private SoundEvent select; // button press sound

        [Tooltip("Played by Back / close buttons (name ending with 'BackButton').")]
        [SerializeField] private SoundEvent back; // back / close sound

        [Tooltip("Played on the splash screen when F is pressed. Empty = silent.")]
        [SerializeField] private SoundEvent pressF; // splash 'Press F' sound

        [Tooltip("Sting played when the game over screen appears.")]
        [SerializeField] private SoundEvent gameOver; // defeat sting

        [Tooltip("Sting played when the victory screen appears.")]
        [SerializeField] private SoundEvent victory; // victory sting

        public SoundEvent Select => select;
        public SoundEvent Back => back;
        public SoundEvent PressF => pressF;
        public SoundEvent GameOver => gameOver;
        public SoundEvent Victory => victory;

        /// <summary>
        /// Adds a click sound to every Button under root: 'back' for buttons named *BackButton, 'select' for the others.
        /// Button.clicked covers mouse, keyboard and gamepad submit. Call once per root (in Start).
        /// </summary>
        public void BindButtons(VisualElement root)
        {
            if (root == null) return;
            root.Query<Button>().ForEach(button =>
            {
                bool isBack = button.name != null && button.name.EndsWith(BackButtonSuffix);
                SoundEvent sound = isBack ? back : select;
                button.clicked += () => PlaySound(sound);
            });
        }

        public void PlaySelect() => PlaySound(select);

        public void PlayBack() => PlaySound(back);

        public void PlayPressF() => PlaySound(pressF);

        public void PlayGameOver() => PlaySound(gameOver);

        public void PlayVictory() => PlaySound(victory);

        // UnityEngine.Object overloads ==, so '?.' would not catch a missing asset: compare explicitly.
        private static void PlaySound(SoundEvent sound)
        {
            if (sound != null) sound.Play();
        }
    }
}
