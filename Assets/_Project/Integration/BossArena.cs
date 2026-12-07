using System.Collections;
using DiceNDungeon.Combat;
using DiceNDungeon.Core;
using DiceNDungeon.Level;
using UnityEngine;

/// <summary>
/// Adapter on the boss room (added by the Prototype room builder): starts the teammate <see cref="BossController"/>
/// fight when the player first enters the room, and raises the victory channel once the boss is defeated.
/// Exposes the fight to the HUD (boss HP bar) through <see cref="IBossFight"/>.
/// Lives in Assembly-CSharp (no asmdef in this folder) because BossController does.
/// </summary>
public class BossArena : MonoBehaviour, IBossFight
{
    [Tooltip("The boss of this room. Empty = first BossController among the children.")]
    [SerializeField] private BossController boss; // fight to start

    [Tooltip("Raised when the boss is defeated (Data/Events/RunWonEvent).")]
    [SerializeField] private VoidEventChannel victoryChannel; // victory screen

    [Tooltip("Name shown above the boss HP bar.")]
    [SerializeField] private string bossName = "The Dice Lord"; // HUD title

    [Tooltip("Seconds between entering the room and the boss attacking.")]
    [SerializeField, Min(0f)] private float startDelay = 1.5f; // s

    [Tooltip("Seconds between the boss's death and the victory screen.")]
    [SerializeField, Min(0f)] private float victoryDelay = 2.5f; // s

    private Room room;
    private IHealthSource health;
    private bool started;
    private bool defeated;

    public string BossName => bossName;
    public bool InProgress => started && !defeated;
    public IHealthSource Health => health;

    private void Awake()
    {
        room = GetComponentInParent<Room>();
        if (boss == null) boss = GetComponentInChildren<BossController>(true);
        if (boss != null) health = boss.GetComponent<IHealthSource>();
    }

    private void OnEnable()
    {
        if (room != null) room.FirstEntered += OnRoomEntered;
        if (boss != null) boss.OnBossDefeated += OnBossDefeated;
    }

    private void OnDisable()
    {
        if (room != null) room.FirstEntered -= OnRoomEntered;
        if (boss != null) boss.OnBossDefeated -= OnBossDefeated;
    }

    private void OnRoomEntered(Room _) => StartCoroutine(StartFight());

    private IEnumerator StartFight()
    {
        yield return new WaitForSeconds(startDelay);
        if (boss == null || defeated) yield break;
        started = true;
        boss.StartFight();
    }

    private void OnBossDefeated()
    {
        if (defeated) return;
        defeated = true;
        StartCoroutine(Win());
    }

    private IEnumerator Win()
    {
        yield return new WaitForSeconds(victoryDelay);
        if (victoryChannel != null) victoryChannel.Raise();
    }
}
