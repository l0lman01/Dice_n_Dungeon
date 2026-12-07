using DiceNDungeon.Abilities;
using DiceNDungeon.Combat;
using DiceNDungeon.Dice;
using DiceNDungeon.Player;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DiceNDungeon.UI
{
    /// <summary>In-game HUD: current die face and its ability, HP bar, roll and ability cooldowns.</summary>
    [RequireComponent(typeof(UIDocument))]
    public class HudController : MonoBehaviour
    {
        [Tooltip("Player die. Empty = found automatically in the scene.")]
        [SerializeField] private PlayerDie playerDie; // source of the current face

        [Tooltip("Player roll. Empty = found automatically in the scene.")]
        [SerializeField] private PlayerRoll playerRoll; // source of the roll cooldown

        [Tooltip("Player abilities. Empty = found automatically in the scene.")]
        [SerializeField] private PlayerAbilities playerAbilities; // source of the ability cooldown

        [Tooltip("Player health. Empty = found automatically (any IHealthSource on the player, also once it spawns).")]
        [SerializeField] private Health playerHealth; // source of the HP bar

        [Tooltip("Show our HP bar. Off when another HUD shows the player's health (e.g. the teammate hearts canvas).")]
        [SerializeField] private bool showHealthBar = true; // false = hearts HUD instead

        [Tooltip("Milliseconds the die icon stays enlarged after a new face lands.")]
        [SerializeField] private int popDurationMs = 150; // ms

        private VisualElement faceDie;
        private Label faceValue;
        private Label abilityName;
        private Label abilityType;
        private Label abilityDescription;
        private ProgressBar healthBar;
        private ProgressBar rollBar;
        private ProgressBar abilityBar;
        private IHealthSource health;
        private VisualElement bossPanel;
        private Label bossName;
        private ProgressBar bossBar;
        private IBossFight bossFight;
        private float nextBossLookup; // unscaled time of the next boss fight search while none is found
        private float nextLookup; // unscaled time of the next player search while none is found

        private const float LookupInterval = 0.5f; // s

        private void Awake()
        {
            if (playerDie == null) playerDie = FindAnyObjectByType<PlayerDie>();
            if (playerRoll == null) playerRoll = FindAnyObjectByType<PlayerRoll>();
            if (playerAbilities == null) playerAbilities = FindAnyObjectByType<PlayerAbilities>();
            if (playerHealth == null && playerDie != null) playerHealth = playerDie.GetComponent<Health>();
            health = playerHealth;
        }

        private void OnEnable()
        {
            if (playerDie != null) playerDie.FaceRolled += ShowFace;
        }

        private void OnDisable()
        {
            if (playerDie != null) playerDie.FaceRolled -= ShowFace;
        }

        private void Start()
        {
            // Query in Start: UIDocument builds its visual tree in its own OnEnable.
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            faceDie = root.Q("faceDie");
            faceValue = root.Q<Label>("faceValue");
            abilityName = root.Q<Label>("abilityName");
            abilityType = root.Q<Label>("abilityType");
            abilityDescription = root.Q<Label>("abilityDescription");
            healthBar = root.Q<ProgressBar>("healthBar");
            rollBar = root.Q<ProgressBar>("rollBar");
            abilityBar = root.Q<ProgressBar>("abilityBar");
            bossPanel = root.Q("bossPanel");
            bossName = root.Q<Label>("bossName");
            bossBar = root.Q<ProgressBar>("bossBar");

            // Without our die player (e.g. the teammate player prefab), only the HP bar applies.
            bool ourPlayer = playerDie != null;
            root.Q("facePanel")?.EnableInClassList("is-hidden", !ourPlayer);
            rollBar?.EnableInClassList("is-hidden", playerRoll == null);
            abilityBar?.EnableInClassList("is-hidden", playerAbilities == null);
            healthBar?.EnableInClassList("is-hidden", !showHealthBar);
            root.Q("bars")?.EnableInClassList("is-hidden", !showHealthBar && playerRoll == null && playerAbilities == null);
            if (ourPlayer && playerDie.CurrentFace != null) ShowFace(playerDie.CurrentFace);
        }

        private void ShowFace(DieFaceData face)
        {
            if (face == null || faceValue == null) return; // UI not built yet: Start shows the current face

            faceValue.text = face.Value.ToString();
            // Face color comes from data (DieFaceData), so it can't live in USS.
            faceDie.style.backgroundColor = face.Color;

            Ability ability = face.Ability;
            abilityName.text = ability != null ? ability.DisplayName : "No ability";
            abilityType.text = ability switch
            {
                ActiveAbility => "Active - press Attack",
                PassiveAbility => "Passive",
                null => "Roll again!",
                _ => "Ability",
            };
            abilityDescription.text = ability != null ? ability.Description : string.Empty;

            faceDie.AddToClassList("hud__die--pop");
            faceDie.schedule.Execute(() => faceDie.RemoveFromClassList("hud__die--pop")).ExecuteLater(popDurationMs);
        }

        private void Update()
        {
            if (health == null && Time.unscaledTime >= nextLookup)
            {
                nextLookup = Time.unscaledTime + LookupInterval;
                GameObject player = PlayerLookup.Find();
                if (player != null) health = player.GetComponent<IHealthSource>();
            }
            if (health != null && showHealthBar)
            {
                healthBar.value = health.Max > 0f ? health.Current / health.Max : 0f;
                healthBar.title = $"HP {Mathf.CeilToInt(health.Current)} / {Mathf.CeilToInt(health.Max)}";
            }

            UpdateBossBar();

            if (playerRoll != null)
            {
                rollBar.value = Ready(playerRoll.CooldownRemaining, playerRoll.Cooldown);
                rollBar.title = playerRoll.CooldownRemaining > 0f ? "Roll" : "Roll ready";
            }

            if (playerAbilities != null)
            {
                bool hasActive = playerAbilities.Equipped is ActiveAbility;
                abilityBar.EnableInClassList("is-hidden", !hasActive);
                if (playerAbilities.Equipped is ActiveAbility active)
                {
                    abilityBar.value = Ready(playerAbilities.CooldownRemaining, active.Cooldown);
                    abilityBar.title = playerAbilities.CooldownRemaining > 0f ? active.DisplayName : $"{active.DisplayName} ready";
                }
            }
        }

        /// <summary>Boss HP bar at the top while a boss fight (<see cref="IBossFight"/>, e.g. the boss room) is in progress.</summary>
        private void UpdateBossBar()
        {
            if (bossPanel == null) return;
            if (bossFight == null && Time.unscaledTime >= nextBossLookup)
            {
                nextBossLookup = Time.unscaledTime + LookupInterval;
                bossFight = FindObjectsByType<MonoBehaviour>().OfType<IBossFight>().FirstOrDefault();
            }
            bool show = bossFight is Object alive && alive != null && bossFight.InProgress && bossFight.Health != null;
            bossPanel.EnableInClassList("is-hidden", !show);
            if (!show) return;
            IHealthSource boss = bossFight.Health;
            bossName.text = bossFight.BossName;
            bossBar.value = boss.Max > 0f ? boss.Current / boss.Max : 0f;
        }

        /// <summary>0 = just used, 1 = ready.</summary>
        private static float Ready(float remaining, float total) => total > 0f ? 1f - Mathf.Clamp01(remaining / total) : 1f;
    }
}
