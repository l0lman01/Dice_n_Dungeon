using DiceNDungeon.Combat;
using DiceNDungeon.Core;
using DiceNDungeon.Inputs;
using DiceNDungeon.Player;
using UnityEngine;
using UnityEngine.UIElements;

namespace DiceNDungeon.UI
{
    /// <summary>
    /// Pause menu (Esc / Start), settings from pause, the full-screen map (M / Select, drawn by MapController),
    /// and the end-of-run screens: game over when the player dies, victory when <see cref="runWonChannel"/> is raised.
    /// Pausing, opening the map or ending the run freezes time, disables gameplay input (camera included) and frees the cursor.
    /// </summary>
    [RequireComponent(typeof(UIDocument), typeof(MenuInputReader))]
    public class GameMenusController : MonoBehaviour
    {
        [Tooltip("Scene loaded by the 'Main menu' buttons.")]
        [SerializeField] private string mainMenuSceneName = "MainMenu"; // main menu scene name

        [Tooltip("Player health watched for game over. Empty = found automatically (any IHealthSource on the player, also once it spawns).")]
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
        private VisualElement mapScreen;
        private SettingsPanel settings;
        private ControlsPanel controls;
        private IHealthSource health; // watched for game over
        private float nextLookup; // unscaled time of the next player search while none is found

        private const float LookupInterval = 0.5f; // s

        public bool IsPaused { get; private set; }
        public bool IsMapOpen { get; private set; }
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
            health = playerHealth;
        }

        private void OnEnable()
        {
            input.PausePressed += OnPausePressed;
            input.MapPressed += OnMapPressed;
            if (health != null) health.Died += OnPlayerDied;
            if (playerRoll != null) playerRoll.RollEnded += OnRollEnded;
            if (runWonChannel != null) runWonChannel.Raised += OnRunWon;
        }

        private void OnDisable()
        {
            input.PausePressed -= OnPausePressed;
            input.MapPressed -= OnMapPressed;
            if (health != null) health.Died -= OnPlayerDied;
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
            mapScreen = root.Q("mapScreen");
            settings = new SettingsPanel(root.Q("settingsPanel"), () => BackToPause("pauseSettingsButton"));
            controls = new ControlsPanel(root.Q("controlsPanel"), () => BackToPause("pauseControlsButton"));

            root.Q<Button>("resumeButton").clicked += () => SetPaused(false);
            root.Q<Button>("pauseSettingsButton").clicked += () => OpenFromPause(settings);
            root.Q<Button>("pauseControlsButton").clicked += () => OpenFromPause(controls);
            root.Q<Button>("pauseMainMenuButton").clicked += GoToMainMenu;
            root.Q<Button>("pauseQuitButton").clicked += GameFlow.Quit;
#if UNITY_WEBGL && !UNITY_EDITOR
            root.Q<Button>("pauseQuitButton").AddToClassList("is-hidden"); // a browser tab can't be quit
#endif
            root.Q<Button>("retryButton").clicked += GameFlow.ReloadCurrentScene;
            root.Q<Button>("gameOverMainMenuButton").clicked += GoToMainMenu;
            root.Q<Button>("playAgainButton").clicked += GameFlow.ReloadCurrentScene;
            root.Q<Button>("victoryMainMenuButton").clicked += GoToMainMenu;
            if (uiSounds != null) uiSounds.BindButtons(root);
        }

        private void OnPausePressed()
        {
            if (IsRunOver || settings == null) return;
            if (IsMapOpen) SetMapOpen(false); // Esc on the map = close it
            else if (settings.IsOpen) settings.Close(); // Esc in a sub-panel = Back
            else if (controls.IsOpen) controls.Close();
            else SetPaused(!IsPaused);
        }

        private void OnMapPressed()
        {
            if (IsRunOver || IsPaused || mapScreen == null) return; // the map is not reachable from the pause menu
            SetMapOpen(!IsMapOpen);
        }

        public void SetPaused(bool paused)
        {
            IsPaused = paused;
            Freeze(paused);
            Show(pauseMenu, paused);
            if (paused) pauseMenu.Q<Button>("resumeButton").Focus();
        }

        /// <summary>Opens or closes the full-screen map. The game is frozen while it is open.</summary>
        public void SetMapOpen(bool open)
        {
            if (mapScreen == null || open == IsMapOpen) return;
            IsMapOpen = open;
            Freeze(open);
            Show(mapScreen, open);
            if (uiSounds != null)
            {
                if (open) uiSounds.PlaySelect();
                else uiSounds.PlayBack();
            }
        }

        /// <summary>Shared by pause and map: stop time and gameplay input, free the cursor (or the opposite).</summary>
        private void Freeze(bool frozen)
        {
            Time.timeScale = frozen ? 0f : 1f;
            InputMaps.SetGameplayEnabled(!frozen);
            InputMaps.SetCursorLocked(!frozen && lockCursorInGame);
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

        private void Update()
        {
            // The player may be spawned after this UI (e.g. inside the map generator's start room): bind when it appears.
            if (health != null || Time.unscaledTime < nextLookup) return;
            nextLookup = Time.unscaledTime + LookupInterval;
            GameObject player = PlayerLookup.Find();
            health = player != null ? player.GetComponent<IHealthSource>() : null;
            if (health != null) health.Died += OnPlayerDied;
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
            SetMapOpen(false);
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
