using System.Collections;
using DiceNDungeon.Core;
using DiceNDungeon.Inputs;
using UnityEngine;
using UnityEngine.UIElements;

namespace DiceNDungeon.UI
{
    /// <summary>
    /// "Press F Studio" opening screen: shows the logo, then the game waits until the player presses F.
    /// No timer, no other key: only F starts the game.
    /// </summary>
    [RequireComponent(typeof(UIDocument), typeof(MenuInputReader))]
    public class SplashController : MonoBehaviour
    {
        [Tooltip("Scene loaded after F is pressed (must be in Build Profiles scene list).")]
        [SerializeField] private string nextSceneName = "MainMenu"; // scene to open after the splash

        [Tooltip("Seconds before F is accepted (avoids skipping the splash by accident).")]
        [SerializeField] private float promptDelay = 1.2f; // seconds

        [Tooltip("Seconds of fade-out after F is pressed, before the next scene loads.")]
        [SerializeField] private float exitDuration = 0.6f; // seconds

        [Tooltip("Plays the 'Press F' sound when F is accepted. Empty = silent.")]
        [SerializeField] private UISounds uiSounds; // shared UI sounds asset (optional)

        private MenuInputReader input;
        private VisualElement root;
        private VisualElement studioLogo;
        private Label prompt;
        private bool acceptingInput;
        private bool leaving;

        private void Awake() => input = GetComponent<MenuInputReader>();

        private void OnEnable() => input.PressFPressed += OnPressF;

        private void OnDisable() => input.PressFPressed -= OnPressF;

        private void Start()
        {
            GameFlow.ResetState();
            InputMaps.SetCursorLocked(false);

            root = GetComponent<UIDocument>().rootVisualElement.Q("splashRoot");
            studioLogo = root.Q("studioLogo");
            prompt = root.Q<Label>("prompt");

            // Everything is visible from the first frame: in the WebGL build, splash elements shown later
            // (opacity, visibility or display changes) never appeared. F is accepted after promptDelay.
            root.schedule.Execute(() => acceptingInput = true).ExecuteLater((long)(promptDelay * 1000f));
        }

        private void OnPressF()
        {
            if (!acceptingInput || leaving) return;
            leaving = true;
            if (uiSounds != null) uiSounds.PlayPressF(); // SoundEvent survives the scene load
            studioLogo.AddToClassList("splash__studio-logo--pressed");
            prompt.text = "Respect paid.";
            StartCoroutine(LoadNextScene());
        }

        private IEnumerator LoadNextScene()
        {
            yield return new WaitForSecondsRealtime(exitDuration);
            GameFlow.LoadScene(nextSceneName);
        }
    }
}
