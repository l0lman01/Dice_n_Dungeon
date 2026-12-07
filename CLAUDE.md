# Dice n Dungeon

Game jam project (3–4 people, 1–2 weeks). The player is a die in a dungeon.
Unity 6000.6.9f1, URP, Input System 1.20 (project-wide actions), Cinemachine 6.6.

## Game design (3C)
- **Camera**: Cinemachine Camera, Orbital Follow in **Three Ring** style, vertical axis locked (fixed height and pitch), horizontal axis orbits around the player's Y axis (Look action). Binding Mode = World Space so the camera does not turn with the player. Rotation Composer looks at the player.
- **Character**: always faces the camera forward projected on the ground (pitch ignored).
- **Controls**: movement is relative to the character's orientation (W forward, A/D strafe). Space / Gamepad East = **Roll** (dodge with i-frames). When the roll ends the die lands on a face; that face equips its ability (passive: stat modifiers, active: skill fired with Attack).
- The dungeon / map generation (`Assets/Scripts/MapMaker.cs`) is owned by another team member: don't modify it unless asked.

## Code layout
```
Assets/_Project/
  Scripts/      Game.Runtime.asmdef, namespace DiceNDungeon.<Folder>
    Core/       Stat + StatModifier (pure C#), OrientationMath (pure C#), ObstacleSteering (pure C#: enemy wall avoidance, no NavMesh), event channels (ScriptableObject)
    Input/      PlayerInputReader + MenuInputReader + InputMaps (namespace DiceNDungeon.Inputs): the ONLY place that touches the Input System
    Audio/      SoundEvent (ScriptableObject: clips, volume, pitch range, 2D/3D, min interval) -> sound.Play(position) from any script ;
                OneShotAudio (temporary source, real time, survives scene loads), SoundVariation (pure C#),
                HealthSounds (Health damaged/died, player + enemies), PlayerSounds (roll, roll denied, face landed, attack)
    Vfx/        VfxEvent (ScriptableObject: prefab + tint + size + offset) -> vfx.Play(position[, follow[, tint]]) returns the instance ;
                VfxEvent.Stop(instance) for looping effects ; HealthVfx (Health damaged/died), PlayerVfx (attack, roll denied,
                face landed) ; VfxTiming (pure C#: lifetime, tint)
    Level/      PlayerZone (trigger base) -> SoundZone, VfxZone, EventZone (e.g. exit raises RunWonEvent), RoomExit ; DamageZone (hazard) ;
                Billboard (labels). Rooms (same scene, placed by MapMaker): Room (visited, first entry spawns its EnemySpawnPoints ; entered by
                teleport or by walking in: RoomWalkInZone, created at runtime over the floor),
                RoomExit (teleport zone with its own Id; Destination = another zone's Id, or empty = back to the zone that leads
                here, so zones work in linked two-way pairs), RoomEntrance (one-way arrival point), both IRoomArrival ;
                RoomPicker (pure C#: unvisited, then nearest), RoomLinker + RoomGrid (pure C#): linked door zones between
                neighbouring rooms of a spread-out grid ; FloorShape (pure C#): a room's walkable floor for the map,
                MapReveal + MapMath (pure C#: fog-of-war reveal, links, world -> map projection).
                Setup guide for level design: Docs/Rooms-for-level-design.md
    Camera/     CameraSensitivity, CameraTeleportWarp (camera cuts on teleport) (own asmdef Game.Cinemachine, namespace DiceNDungeon.CameraControl)
    Player/     PlayerLookup (finds the player: ours or any "Player"-tagged object, also spawned late), PlayerOrientation, PlayerMotor, PlayerRoll, PlayerDie, PlayerAbilities, PlayerStats, PlayerContext,
                PlayerTeleporter (fade out -> move -> "while hidden" callback -> fade in ; frozen + invulnerable meanwhile ;
                CharacterController or Rigidbody player, Pause While Traveling = other rigs' movement scripts)
    Dice/       DieFaceData, DieDefinition (ScriptableObjects), DieRoller, DieOrientation (pure C#)
    Abilities/  Ability -> PassiveAbility (stat modifiers) / ActiveAbility (Activate) -> ShockwaveAbility example
    Combat/     Health, IHealthSource (read-only health for UI/game flow), IBossFight (boss HP bar), IDamageable, IInvulnerabilitySource, DamageInfo
    Loot/       LootTable (weights, counts, nothing weight) -> PickupDefinition (world prefab + LootEffect[]) ;
                LootDropper (drops on Health.Died or Drop()), LootSpawner, Pickup (trigger), PickupCollector (on the player prefab)
                Effects/: HealEffect, StatBoostEffect (duration 0 = permanent). New loot kind = new LootEffect subclass.
    Core/       also GameSettings (PlayerPrefs: volume, mouse sensitivity), GameFlow (scene loads, quit, resets pause state)
  Integration/  NO asmdef (= Assembly-CSharp, sees the teammates' scripts in Assets/Scripts): adapters from their code to
                our interfaces, e.g. CharacterHealthSource (their CharacterHealth -> IHealthSource), BossArena (starts their
                BossController on first room entry, victory on its death). Their code is only touched for marked "// Fix:" bugs.
                PlayerHudBinder (on Prefabs/Prototype/Player HUD.prefab = Daniel's hearts/shields/face-slots Canvas): binds
                their HealthUI / PowerUpSlotsUI / ActiveFaceUI to the player once PlayerLookup finds it (our HP bar is hidden then).
  Prefabs/Prototype/  variants of the LD room prefabs (P_*, x2 ground scale, edge walls, Room, EnemySpawnPoints ; P_Room_Boss =
                last room: Boss prefab + BossArena ; P_Room_Start: LD's player copy swapped for Prefab/Player Character + teleporter/adapters), made by menu Dice n Dungeon > Prototype >
                Rebuild Room Variants (Editor/PrototypeMenu.cs, settings PrototypeRoomSettings.asset). Rebuild after LD changes
                (also deletes variants whose LD room is gone, adds the RewardSpawner for enemy drops).
  UI/           UI Toolkit, Game.UI.asmdef, namespace DiceNDungeon.UI, one feature folder = .uxml + .uss + controller
    Theme/DiceTheme.tss  shared tokens/styles (assigned in PanelSettings.asset)
    Splash/     "Press F Studio" opening screen: waits for the F key (Menu/PressF), then loads MainMenu
    MainMenu/   Play / Settings / Controls / Credits / Quit
    Shared/     OverlayPanel: base of the plain C# panels (Open/Close/Back, focus) ; UISounds (button select/back, press F,
                game over / victory stings; buttons named *BackButton play "back"), assigned on the Splash/MainMenu/Game controllers
    Settings/   SettingsPanel.uxml template + SettingsPanel.cs (OverlayPanel), reused by main menu and pause
    Controls/   ControlsPanel (OverlayPanel): key table read from the input actions (InputBindingText), main menu + pause
    Credits/    CreditsPanel (OverlayPanel): team names live in CreditsPanel.uxml (edit there), main menu
    Game/       GameUI.uxml: HUD (HudController) + pause + game over / victory with RunStats (GameMenusController) ;
                ScreenFadeController (black overlay driven by Data/ScreenFadeEvent, under the menus) ; full map screen (M / Select)
    Map/        MapController (rooms the player stood in, minimap + full map), MapView (painter2D, colors/zoom = --map-* in Map.uss)
  Data/Audio/   one SoundEvent per game sound (Player_*, Enemy_*, Melee_*, Ranged_*, Special_*, Pickup_*, UI_*, Dungeon_*) + UISounds ;
                clips come from Assets/SFX (Git LFS). Only referenced clips are committed: add the .wav + .meta when you use a new one.
  Data/VFX/     one VfxEvent per game effect (Vfx_Player_*, Vfx_Enemy_*, Vfx_Melee_*, Vfx_Ranged_*, Vfx_Special_*, Vfx_Pickup_*) ;
                prefabs are the one-shot FX_* in Prefabs/VFX, built from Assets/_Creepy_Cat (only _Materials/_Prefabs of that pack are kept).
  Data/Loot/    example loot assets (Heal3, SpeedBoost10s, DamageUpPermanent, pickups, EnemyBasicLoot table) ; Prefabs/Loot/ orb visuals
  Editor/       Game.Editor.asmdef (custom inspectors, debug tools; menu Dice n Dungeon > Debug: Kill Player, Win Run,
                Drop Selected Loot Table At Player). LootTable inspector shows % per entry and simulates 1000 drops.
  Tests/EditMode/ Game.Tests.EditMode.asmdef (NUnit tests for pure C# logic)
```
Player flow: `PlayerInputReader` -> `PlayerOrientation` (faces camera) -> `PlayerMotor` (moves, can be overridden) ;
`PlayerRoll.RollEnded` -> `PlayerDie.Roll()` -> `FaceRolled` -> `PlayerAbilities` equips the face's `Ability`.
The die mesh is a child (`dieVisual`); the root with the CharacterController never rolls.

Scene flow: `Splash` -> `MainMenu` -> gameplay scene (MainMenuController.gameSceneName = `Prototype`). Scenes and UI objects are created with the
Editor menu **Dice n Dungeon > UI** (`Editor/UISetupMenu.cs`). Input map `Menu`: Pause (Esc / Start), PressF (F), Map (M / Select).

## UI conventions (UI Toolkit)
- All styling in USS (no inline `style=` in UXML, no `element.style.*` in C# except data-driven values like a face color).
- Show/hide with the `is-hidden` class; overlays use `overlay-host overlay`. **WebGL**: the Splash only showed what was visible
  from its first frame (opacity / visibility / display changes, USS transitions stayed invisible there, so it no longer animates);
  menu panels opened by clicks work. The teleport screen fade just cuts in WebGL. UXML `name` camelCase, USS classes kebab-case (BEM: `block__element--modifier`).
- Query UI elements in `Start` (UIDocument builds its tree in its own OnEnable).

## Coding conventions
- Inspector fields are always `[SerializeField] private`, never `public`, each with a `[Tooltip]` and an end-of-line comment giving meaning and unit:
  ```csharp
  [Tooltip("Ground speed in meters per second.")]
  [SerializeField] private float moveSpeed = 6f; // m/s
  ```
  Expose values with read-only properties (`public float MoveSpeed => moveSpeed;`).
- One MonoBehaviour / ScriptableObject per file, file name = class name.
- Communicate with C# events inside the player, ScriptableObject event channels across systems. No new singletons.
- Logic that doesn't need a scene goes in pure C# classes, with an EditMode test.
- ScriptableObject abilities are shared assets: never store per-player state in them.
- Abilities get everything through `PlayerContext`, not `GetComponent`.

## Unity rules for agents
- When moving or renaming an asset, move its `.meta` too (`git mv` both) to keep the GUID, or prefab references break.
- New files and folders need a `.meta` with a unique GUID; commit them.
- Don't hand-edit scenes or prefabs (YAML) unless asked: describe the Editor steps instead.
- Avoid `UnityEngine.Input` (old input manager); use `PlayerInputReader` / `MenuInputReader`.
- There is no Unity Editor in cloud sessions: code can't be compiled or tested there, so review carefully and ask the user to check the Console and Test Runner.

## Team workflow
- Personal sandbox scenes (`Assets/Scenes/<Name>.unity`), shared work goes into prefabs.
- `Assets/Scenes/Prototype.unity`: first playable. MapMaker generates the level from the P_* room variants (Room_Start
  brings the player prefab `Player Character` + camera), rooms 100 m apart linked by door zones (RoomLinker), enemies
  spawn on first entry, boss arena (Room_Boss) is the last room: beating the boss = victory, death = game over.
  Shipped as WebGL (gzip + decompression fallback; build scenes: Splash, MainMenu, Prototype; Quit hidden on WebGL).
  VFX Graph doesn't render on WebGL: gameplay effects use particle prefabs (FX_*). Our own player prefab was removed.
  Our UI (HUD HP bar, pause, map, end screens) works with that player through IHealthSource / PlayerLookup.
- `Assets/Scenes/TestRoom.unity`: manual test of everything (spikes, pickups, dummies with loot, sound pads, exit = victory,
  "6 Rooms" teleport chain with spawned enemies).
- `Docs/SFX-hooks-for-Daniel.md`: SFX + VFX hooks: where to add each `SoundEvent.Play` / `VfxEvent.Play` (and `VfxEvent.Stop` for looping ones) in the enemy test code.
- One feature per branch. Tests: Window > General > Test Runner > EditMode.
