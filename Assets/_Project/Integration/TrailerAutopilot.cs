#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using DiceNDungeon.Core;
using DiceNDungeon.Level;
using DiceNDungeon.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

/// <summary>
/// TEMPORARY (Editor only, delete after the jam trailer): plays Splash -> MainMenu -> Prototype by itself by injecting
/// keyboard input, so the Unity Recorder (Editor/TrailerRecorder) can film a gameplay video.
/// Only active when EditorPrefs "DnD.TrailerAutopilot" is true.
/// </summary>
public class TrailerAutopilot : MonoBehaviour
{
    public const string PrefKey = "DnD.TrailerAutopilot";

    /// <summary>Raised once the run is over (victory shown, or time cap).</summary>
    public static event Action Finished;

    /// <summary>Short status for debugging from the CLI.</summary>
    public static string Status = "";

    private const float MaxGameplaySeconds = 150f; // hard cap so the video stays short
    private const int RoomsBeforeBoss = 3; // visited rooms (start included) before heading to the boss

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        if (!UnityEditor.EditorPrefs.GetBool(PrefKey)) return;
        var go = new GameObject("Trailer Autopilot");
        DontDestroyOnLoad(go);
        go.AddComponent<TrailerAutopilot>();
    }

    private readonly HashSet<Key> held = new();
    private readonly HashSet<Key> pulse = new();
    private string sceneName;
    private float sceneTime;
    private bool pressedF;
    private bool loadingGame;

    private Transform player;
    private CharacterHealth playerHealth;
    private PlayerTeleporter teleporter;
    private OrbitCameraController orbit;
    private FieldInfo yawField;
    private float yaw;
    private float gameTime;
    private float endTimer = -1f;
    private bool done;
    private float lastAttack;
    private float lastRoll;
    private Vector3 stuckCheckPos;
    private float stuckCheckTime;
    private float strafeUntil;
    private int strafeSign = 1;
    private RoomExit goalExit;
    private Transform chased;
    private readonly Dictionary<Transform, float> firstTargeted = new();
    private static readonly FieldInfo PickupField =
        typeof(WorldPickup).GetField("pickupData", BindingFlags.NonPublic | BindingFlags.Instance);

    /// <summary>True once <paramref name="t"/> has been a candidate for longer than <paramref name="seconds"/>.</summary>
    private bool GaveUp(Transform t, float seconds)
    {
        if (!firstTargeted.TryGetValue(t, out float since)) firstTargeted[t] = since = Time.time;
        return Time.time - since > seconds;
    }
    private float chaseStart;
    private readonly HashSet<Transform> ignored = new();
    private bool bossTeleportDone;

    private InputSettings.EditorInputBehaviorInPlayMode previousInputBehavior;

    private void Start()
    {
        previousInputBehavior = InputSystem.settings.editorInputBehaviorInPlayMode;
        InputSystem.settings.editorInputBehaviorInPlayMode =
            InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
    }

    private void Update()
    {
        string active = SceneManager.GetActiveScene().name;
        if (active != sceneName)
        {
            sceneName = active;
            sceneTime = 0f;
            player = null;
        }
        sceneTime += Time.unscaledDeltaTime;
        held.Clear();

        switch (sceneName)
        {
            case "Splash":
                if (!pressedF && sceneTime > 4f) { pressedF = true; pulse.Add(Key.F); }
                break;
            case "MainMenu":
                if (!loadingGame && sceneTime > 3.5f) { loadingGame = true; GameFlow.LoadScene("Prototype"); }
                break;
            default:
                Gameplay();
                break;
        }
        SendKeys();
    }

    private void SendKeys()
    {
        var keys = held.Concat(pulse).ToArray();
        pulse.Clear();
        if (Keyboard.current != null) InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(keys));
    }

    private bool Setup()
    {
        if (player != null) return true;
        GameObject p = PlayerLookup.Find();
        if (p == null) return false;
        player = p.transform;
        playerHealth = p.GetComponent<CharacterHealth>();
        teleporter = p.GetComponent<PlayerTeleporter>();
        var stats = p.GetComponent<PlayerStats>();
        if (stats != null) stats.SetBaseAttackDamage(2f); // quicker fights for the video
        orbit = FindAnyObjectByType<OrbitCameraController>();
        yawField = typeof(OrbitCameraController).GetField("yaw", BindingFlags.NonPublic | BindingFlags.Instance);
        if (orbit != null) yaw = orbit.transform.eulerAngles.y;
        stuckCheckPos = player.position;
        return true;
    }

    private void Gameplay()
    {
        if (done || !Setup() || sceneTime < 2f) return;
        float dt = Time.deltaTime;
        gameTime += dt;

        // Never die during the video: top the hearts up when low.
        if (playerHealth != null && !playerHealth.IsDead && playerHealth.CurrentHealth <= 2f)
            playerHealth.RestoreHealth(playerHealth.MaxHealth);

        var boss = FindAnyObjectByType<BossController>();
        if (endTimer < 0f && ((boss != null && boss.CurrentPhase == BossPhase.Defeated) || gameTime > MaxGameplaySeconds))
            endTimer = 0f;
        if (endTimer >= 0f)
        {
            endTimer += Time.unscaledDeltaTime;
            Status = $"ending {endTimer:F1}";
            if (endTimer > 6.5f) { done = true; Finished?.Invoke(); }
            return;
        }
        if (teleporter != null && teleporter.IsTraveling) return;

        Vector3 pos = player.position;
        var rooms = FindObjectsByType<Room>();
        Room current = rooms.FirstOrDefault(r => Inside(r.WorldBounds, pos));
        var arena = FindAnyObjectByType<BossArena>();
        Room bossRoom = arena != null ? arena.GetComponentInParent<Room>() : boss != null ? boss.GetComponentInParent<Room>() : null;
        bool inBossRoom = bossRoom != null && current == bossRoom;

        Transform enemy = NearestEnemy(pos, 40f, ignored);
        if (enemy != chased) { chased = enemy; chaseStart = Time.time; }
        else if (enemy != null && Time.time - chaseStart > 10f) { ignored.Add(enemy); chased = null; } // unreachable: skip it
        if (enemy != null) { Fight(enemy, 1.9f, true); Status = "fight " + enemy.name; return; }

        // Pick up dropped power-ups nearby (each one is given up after 6 s if it can't be reached).
        Transform pickup = FindObjectsByType<WorldPickup>()
            .Where(w => PickupField.GetValue(w) is PowerUpPickupData)
            .Select(w => w.transform)
            .Where(t => (t.position - pos).sqrMagnitude < 30f * 30f && !ignored.Contains(t))
            .OrderBy(t => (t.position - pos).sqrMagnitude)
            .FirstOrDefault();
        if (pickup != null && GaveUp(pickup, 6f)) { ignored.Add(pickup); pickup = null; }
        if (pickup != null) { Fight(pickup, 0f, false); Status = "pickup " + pickup.name; return; }

        if (inBossRoom && boss != null)
        {
            if (boss.CurrentPhase == BossPhase.PhaseOne) { Fight(boss.transform, 2.6f, true); Status = "boss"; }
            else { Turn(yaw + 20f * dt, dt); Status = "boss waits " + boss.CurrentPhase; } // slow look-around while waiting
            return;
        }

        // Room clear: walk to the next door, or go to the boss after a few rooms.
        int visited = rooms.Count(r => r.Visited);
        bool goBoss = visited >= RoomsBeforeBoss || gameTime > MaxGameplaySeconds * 0.45f;
        if (goalExit == null || goalExit.Room != current) goalExit = PickExit(current, bossRoom, goBoss);

        if (goalExit == null && goBoss && bossRoom != null && !bossTeleportDone && teleporter != null)
        {
            RoomExit arrival = FindObjectsByType<RoomExit>().FirstOrDefault(e => e.Room == bossRoom);
            if (arrival != null && teleporter.TryTravel(arrival.ArrivalPoint, bossRoom.Enter)) bossTeleportDone = true;
            Status = "teleport to boss";
            return;
        }
        if (goalExit != null) { Fight(goalExit.transform, 0f, false); Status = "door " + goalExit.name; }
    }

    private RoomExit PickExit(Room current, Room bossRoom, bool goBoss)
    {
        if (current == null) return null;
        var exits = FindObjectsByType<RoomExit>().Where(e => e.Room == current).ToList();
        Room DestRoom(RoomExit e) => e.FindDestination()?.Room;
        if (goBoss) return exits.FirstOrDefault(e => DestRoom(e) == bossRoom);
        return exits.Where(e => DestRoom(e) != null && !DestRoom(e).Visited && DestRoom(e) != bossRoom)
                    .OrderBy(e => (e.transform.position - player.position).sqrMagnitude)
                    .FirstOrDefault();
    }

    /// <summary>Turns the camera toward the target, walks to it, and attacks / rolls when close.</summary>
    private void Fight(Transform target, float stopDistance, bool attack)
    {
        float dt = Time.deltaTime;
        Vector3 to = target.position - player.position;
        to.y = 0f;
        float distance = to.magnitude;
        float wanted = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
        Turn(wanted, dt);
        float off = Mathf.Abs(Mathf.DeltaAngle(yaw, wanted));

        if (distance > stopDistance)
        {
            if (off < 50f)
            {
                held.Add(Key.W);
                if (Time.time < strafeUntil) held.Add(strafeSign > 0 ? Key.D : Key.A);
                if (attack && distance > 4f && distance < 9f && Time.time - lastRoll > 3.5f)
                {
                    pulse.Add(Key.Space);
                    int side = UnityEngine.Random.Range(0, 3); // straight, left or right: different faces come up
                    if (side == 1) pulse.Add(Key.A);
                    if (side == 2) pulse.Add(Key.D);
                    lastRoll = Time.time;
                }
            }
            CheckStuck();
        }
        else if (attack && off < 25f && Time.time - lastAttack > 0.3f)
        {
            pulse.Add(Key.Enter);
            lastAttack = Time.time;
        }
    }

    private void CheckStuck()
    {
        if (Time.time - stuckCheckTime < 1f) return;
        if ((player.position - stuckCheckPos).sqrMagnitude < 0.25f)
        {
            strafeUntil = Time.time + 0.9f;
            strafeSign = -strafeSign;
        }
        stuckCheckPos = player.position;
        stuckCheckTime = Time.time;
    }

    private void Turn(float wanted, float dt)
    {
        yaw = Mathf.MoveTowardsAngle(yaw, wanted, 220f * dt);
        if (orbit != null && yawField != null) yawField.SetValue(orbit, yaw);
    }

    private static Transform NearestEnemy(Vector3 from, float radius, HashSet<Transform> skip)
    {
        Transform best = null;
        float bestSqr = radius * radius;
        foreach (var e in FindObjectsByType<EnemyController>())
        {
            var health = e.GetComponent<CharacterHealth>();
            if ((health != null && health.IsDead) || skip.Contains(e.transform)) continue;
            Vector3 d = e.transform.position - from;
            d.y = 0f;
            if (d.sqrMagnitude < bestSqr) { bestSqr = d.sqrMagnitude; best = e.transform; }
        }
        return best;
    }

    private static bool Inside(Bounds b, Vector3 p) =>
        p.x >= b.min.x && p.x <= b.max.x && p.z >= b.min.z && p.z <= b.max.z;

    private void OnDestroy()
    {
        InputSystem.settings.editorInputBehaviorInPlayMode = previousInputBehavior;
    }
}
#endif
