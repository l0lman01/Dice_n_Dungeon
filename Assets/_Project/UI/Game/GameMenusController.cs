using DiceNDungeon.Combat;
using DiceNDungeon.Core;
using DiceNDungeon.Inputs;
using DiceNDungeon.Player;
using UnityEngine;
using UnityEngine.UIElements;

namespace DiceNDungeon.UI
{
    /// <summary>
    /// Pause menu (Esc / Start), settings from pause, and the end-of-run screens:
    /// game over when the player dies, victory when <see cref="runWonChannel"/> is raised.
    /// Pausing or ending the run freezes time, disables gameplay input (camera included) and frees the cursor.
    /// </summary>
    [RequireComponent(typeof(UIDocument), typeof(MenuInputReader))]
    public class GameMenusController : MonoBehaviour
    {
        [Tooltip("Scene loaded by the 'Main menu' buttons.")]
        [SerializeField] private string mainMenuSceneName = "MainMenu"; // main menu scene name

        [Tooltip("Player health watched for game over. Empty = found automatically in the scene.")]
        [SerializeField] private Health playerHealth; // death triggers the game over screen

        [Tooltip("Player roll counted in the end-of-run stats. Empty = found automatically in the scene.")]
        [SerializeField] private PlayerRoll playerRoll; // each finished roll adds 1 to the 'Rolls' stat

        [Tooltip("Raised by gameplay when the run is won (e.g. last room cleared). Empty = no victory screen.")]
        [SerializeField] private VoidEventChannel runWonChannel; // shows the victory screen

        [Tooltip("Lock and hide the mouse cursor during gameplay.")]
        [SerializeField] private bool lockCursorInGame = true; // cursor state while playing

        [Tooltip("Button sounds and game over / victory stings. Empty = silent.")]
        [SerializeField] private UISounds uiSounds; // shared UI sounds asset (optional)

        private readonly RunStats stats = new RunStats();
        private MenuInputReader input;
        private VisualElement pauseMenu;
        private VisualElement gameOver;
        private VisualElement victory;
        private SettingsPanel settings;
        private ControlsPanel controls;

        public bool IsPaused { get; private set; }
        public bool IsRunOver { get; private set; }
        public RunStats Stats => stats;

        private void Awake()
        {
            input = GetComponent<MenuInputReader>();
            if (playerRoll == null) playerRoll = FindAnyObjectByType<PlayerRoll>();
            if (playerHealth == null)
            {
                PlayerDie player = FindAnyObjectByType<PlayerDie>();
                if (player != null) playerHealth = player.GetComponent<Health>();
            }
        }

        private void OnEnable()
        {
            input.PausePressed += OnPausePressed;
            if (playerHealth != null) playerHealth.Died += OnPlayerDied;
            if (playerRoll != null) playerRoll.RollEnded += OnRollEnded;
            if (runWonChannel != null) runWonChannel.Raised += OnRunWon;
        }

        private void OnDisable()
        {
            input.PausePressed -= OnPausePressed;
            if (playerHealth != null) playerHealth.Died -= OnPlayerDied;
            if (playerRoll != null) playerRoll.RollEnded -= OnRollEnded;
            if (runWonChannel != null) runWonChannel.Raised -= OnRunWon;
        }

        private void Start()
        {
            GameFlow.ResetState();
            InputMaps.SetCursorLocked(lockCursorInGame);

            // Query in Start: UIDocument builds its visual tree in its own OnEnable.
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            pauseMenu = root.Q("pauseMenu");
            gameOver = root.Q("gameOver");
            victory = root.Q("victory");
            settings = new SettingsPanel(root.Q("settingsPanel"), () => BackToPause("pauseSettingsButton"));
            controls = new ControlsPanel(root.Q("controlsPanel"), () => BackToPause("pauseControlsButton"));

            root.Q<Button>("resumeButton").clicked += () => SetPaused(false);
            root.Q<Button>("pauseSettingsButton").clicked += () => OpenFromPause(settings);
            root.Q<Button>("pauseControlsButton").clicked += () => OpenFromPause(controls);
            root.Q<Button>("pauseMainMenuButton").clicked += GoToMainMenu;
            root.Q<Button>("pauseQuitButton").clicked += GameFlow.Quit;
            root.Q<Button>("retryButton").clicked += GameFlow.ReloadCurrentScene;
            root.Q<Button>("gameOverMainMenuButton").clicked += GoToMainMenu;
            root.Q<Button>("playAgainButton").clicked += GameFlow.ReloadCurrentScene;
            root.Q<Button>("victoryMainMenuButton").clicked += GoToMainMenu;
            if (uiSounds != null) uiSounds.BindButtons(root);
        }

        private void OnPausePressed()
        {
            if (IsRunOver || settings == null) return;
            if (settings.IsOpen) settings.Close(); // Esc in a sub-panel = Back
            else if (controls.IsOpen) controls.Close();
            else SetPaused(!IsPaused);
        }

        public void SetPaused(bool paused)
        {
            IsPaused = paused;
            Time.timeScale = paused ? 0f : 1f;
            InputMaps.SetGameplayEnabled(!paused);
            InputMaps.SetCursorLocked(!paused && lockCursorInGame);
            Show(pauseMenu, paused);
            if (paused) pauseMenu.Q<Button>("resumeButton").Focus();
        }

        private void OpenFromPause(OverlayPanel panel)
        {
            Show(pauseMenu, false);
            panel.Open();
        }

        private void BackToPause(string focusedButton)
        {
            Show(pauseMenu, true);
            pauseMenu.Q<Button>(focusedButton).Focus();
        }

        private void GoToMainMenu() => GameFlow.LoadScene(mainMenuSceneName);

        private void OnRollEnded()
        {
            if (!IsRunOver) stats.RecordRoll();
        }

        private void OnPlayerDied()
        {
            if (EndRun(gameOver, "retryButton") && uiSounds != null) uiSounds.PlayGameOver();
        }

        private void OnRunWon()
        {
            if (EndRun(victory, "playAgainButton") && uiSounds != null) uiSounds.PlayVictory();
        }

        /// <summary>
        /// Shared by game over and victory: freeze the game, show the screen with this run's stats.
        /// Returns false if nothing happened (run already over or no screen), so the sting plays only once.
        /// </summary>
        private bool EndRun(VisualElement screen, string focusedButton)
        {
            if (IsRunOver || screen == null) return false; // first ending wins (no victory after death)
            if (settings != null && settings.IsOpen) settings.Close();
            if (controls != null && controls.IsOpen) controls.Close();
            SetPaused(false);

            IsRunOver = true;
            stats.Finish(Time.timeSinceLevelLoad); // scaled time: pauses don't count
            Time.timeScale = 0f;
            InputMaps.SetGameplayEnabled(false);
            InputMaps.SetCursorLocked(false);

            screen.Q<Label>("statTime").text = RunStats.FormatTime(stats.Seconds);
            screen.Q<Label>("statRolls").text = stats.Rolls.ToString();
            Show(screen, true);
            screen.Q<Button>(focusedButton).Focus();
            return true;
        }

        private static void Show(VisualElement element, bool visible) => element.EnableInClassList("is-hidden", !visible);
    }
}
