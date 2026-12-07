using DiceNDungeon.Core;
using DiceNDungeon.Inputs;
using UnityEngine;
using UnityEngine.UIElements;

namespace DiceNDungeon.UI
{
    /// <summary>Main menu: Play, Settings, Controls, Credits, Quit.</summary>
    [RequireComponent(typeof(UIDocument))]
    public class MainMenuController : MonoBehaviour
    {
        [Tooltip("Gameplay scene loaded by Play (must be in Build Profiles scene list).")]
        [SerializeField] private string gameSceneName = "Leo"; // scene started by the Play button

        [Tooltip("Button sounds of the menu and its panels. Empty = silent.")]
        [SerializeField] private UISounds uiSounds; // shared UI sounds asset (optional)

        private VisualElement menuButtons;
        private SettingsPanel settings;
        private ControlsPanel controls;
        private Button lastOpener;

        private void Start()
        {
            GameFlow.ResetState();
            InputMaps.SetCursorLocked(false);

            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            menuButtons = root.Q("menuButtons");
            settings = new SettingsPanel(root.Q("settingsPanel"), ShowMenuButtons);
            controls = new ControlsPanel(root.Q("controlsPanel"), ShowMenuButtons);

            Button play = root.Q<Button>("playButton");
            play.clicked += () => GameFlow.LoadScene(gameSceneName);
            BindPanelButton(root.Q<Button>("settingsButton"), settings);
            BindPanelButton(root.Q<Button>("controlsButton"), controls);
            BindPanelButton(root.Q<Button>("creditsButton"), new CreditsPanel(root.Q("creditsPanel"), ShowMenuButtons));
            root.Q<Button>("quitButton").clicked += GameFlow.Quit;
#if UNITY_WEBGL && !UNITY_EDITOR
            root.Q<Button>("quitButton").AddToClassList("is-hidden"); // a browser tab can't be quit
#endif
            if (uiSounds != null) uiSounds.BindButtons(root); // panels are template instances inside root
            play.Focus();
        }

        private void BindPanelButton(Button button, OverlayPanel panel)
        {
            button.clicked += () =>
            {
                lastOpener = button;
                menuButtons.AddToClassList("is-hidden");
                panel.Open();
            };
        }

        /// <summary>After Back: show the buttons again and give focus back to the one that opened the panel.</summary>
        private void ShowMenuButtons()
        {
            menuButtons.RemoveFromClassList("is-hidden");
            lastOpener?.Focus();
        }
    }
}
