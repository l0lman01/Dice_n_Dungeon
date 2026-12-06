# Hooking sound and visual effects into the enemy / player test code

The sounds exist as assets in `Assets/_Project/Data/Audio/` and the visual effects in `Assets/_Project/Data/VFX/`
(branch `Leo-UI`). Each effect is a ScriptableObject you drag into a field, then play from code.

## Sound (SoundEvent)

To play one from a script, you need two lines:

```csharp
using DiceNDungeon.Audio;

[Tooltip("Played when ...")]
[SerializeField] private SoundEvent attackSound; // drag e.g. Melee_Attack.asset here

attackSound.Play(transform.position); // where the sound should happen
```

## Visual effect (VfxEvent)

Same pattern:

```csharp
using DiceNDungeon.Vfx;

[Tooltip("Spawned when ...")]
[SerializeField] private VfxEvent attackVfx; // drag e.g. Vfx_Melee_Attack.asset here

attackVfx.Play(transform.position);            // one-shot, stays where it was spawned
attackVfx.Play(transform.position, transform); // attached: moves with the object
```

`Play` returns the spawned `GameObject`. One-shot effects destroy themselves. Looping effects (`Vfx_Ranged_Projectile`,
`Vfx_Ranged_Casting`) live until you call `VfxEvent.Stop(instance)` or their parent is destroyed.
Optional third argument: a tint `Color` that replaces the asset's color for that play.

An empty field is a problem: `Play` on a null field throws. Either assign the field in the prefab, or write
`if (attackSound != null) attackSound.Play(transform.position);` (same for `attackVfx`).

## Where to add them

Line numbers below are from `origin/Daniel` (commit cd6f991, identical to `origin/main` for these files).
All paths are under `Assets/Scripts/TestingScripts/`. Put the VFX line next to the sound line.

| Sound asset | VFX asset | Script | Method | Add the lines... |
|---|---|---|---|---|
| `Enemy_Hurt` (enemies) / `Player_Hurt` (player) | `Vfx_Enemy_Hurt` / `Vfx_Player_Hurt` | `PlayerTest/Combat/CharacterHealth.cs` | `TakeDamage` | after `float remainingDamage = damage;` (line 74) |
| `Enemy_Death` | `Vfx_Enemy_Death` | `PlayerTest/Combat/CharacterHealth.cs` | `HandleDeath` | after `OnDeath?.Invoke();` (line 137) |
| `Player_Attack` | `Vfx_Player_Attack` | `PlayerTest/PlayerTestActions.cs` | `PerformAttack` | after `StartCoroutine(AttackCooldown());` (line 94) |
| `Melee_Attack` | `Vfx_Melee_Attack` | `EnemyTest/MeleeAI.cs` | `AttackRoutine` | inside the `if`, next to `enemyCombat.TryAttack(target);` (line 59) |
| `Ranged_Projectile` | `Vfx_Ranged_Projectile` (looping) | `EnemyTest/RangedAI.cs` | `FireProjectile` | after the `projectile.Initialize(...)` call (line 111). Sound at `projectileSpawnPoint.position`; VFX attached: `Play(projectile.transform.position, projectile.transform)` |
| `Ranged_ProjectileImpact` | `Vfx_Ranged_ProjectileImpact` | `EnemyTest/EnemyProjectile.cs` | `OnTriggerEnter` | just before `Destroy(gameObject);` (line 73), so it also plays on walls |
| `Ranged_Casting` | `Vfx_Ranged_Casting` (looping) | `EnemyTest/GroundSpell.cs` / `RangedAI.cs` | see below | sound: after `Vector3 lockedPosition = transform.position;` (GroundSpell line 53) |
| `Ranged_AoE` | `Vfx_Ranged_AoE` | `EnemyTest/GroundSpell.cs` | `Execute` | after `eruptionVisual.SetActive(true);` (line 71), at `lockedPosition` |
| `Special_Prepare` | `Vfx_Special_Prepare` | `EnemyTest/SpecialAI.cs` | `EnterPreparingDash` | after `visuals.SetPreparingDash();` (line 183) |
| `Special_Charge` | `Vfx_Special_Charge` | `EnemyTest/SpecialAI.cs` | `EnterDashing` | after `visuals.SetDashing();` (line 197) |
| `Special_Flee` | `Vfx_Special_Flee` | `EnemyTest/SpecialAI.cs` | `EnterRetreating` | after `visuals.SetRetreating();` (line 212) |

`CharacterHealth` is on the player and on all 4 enemy prefabs. Give each prefab its own assets:
`Player_Hurt` / `Vfx_Player_Hurt` for the player and `Enemy_Hurt` / `Enemy_Death` / `Vfx_Enemy_Hurt` / `Vfx_Enemy_Death`
for the enemies (no death effect on the player).

### The two looping effects

**Projectile orb** (`Vfx_Ranged_Projectile`): played attached to the projectile in `RangedAI.FireProjectile` (line 111).
No `Stop` needed: it is a child of the projectile, so it disappears with it (`EnemyProjectile` destroys itself on hit,
line 73, or after its lifetime, line 52).

**Casting** (`Vfx_Ranged_Casting`): attached to the caster for the whole ground spell sequence (the enemy is locked in
place during it). Everything goes in `EnemyTest/RangedAI.cs`:

| Step | Method | Code |
|---|---|---|
| Field | class | `private GameObject castingInstance;` next to the `[SerializeField] private VfxEvent castingVfx;` |
| Start | `GroundSpellRoutine` | after `enemyMovement.SetMovementLocked(true);` (line 152): `castingInstance = castingVfx.Play(transform.position, transform);` |
| Stop (cast ends) | `GroundSpellRoutine` | after the `yield return StartCoroutine(spell.Execute(...));` block (line 169), before `SetMovementLocked(false)` (line 171): `VfxEvent.Stop(castingInstance);` |
| Stop (interrupted) | new `OnDisable` | `VfxEvent.Stop(castingInstance);` (disabling the component kills the coroutine before line 169) |
| Stop (dies) | `CharacterHealth.OnDeath` | subscribe in `Awake` and call `VfxEvent.Stop(castingInstance);`: `HandleDeath` destroys the enemy only after `destroyDelay` (line 143) and the cast keeps running until then |

If the enemy is destroyed, the effect goes with it (it is a child). `VfxEvent.Stop(null)` is safe.

## Rules

- **Never put a sound or a VFX in an `Update` / `FixedUpdate` state switch.** It would play every frame. Use the
  `Enter...()` methods, which run once per state change. `SpecialAI` and `RangedAI.Update` both run every frame.
- **A looping VFX must be stopped or parented to something that gets destroyed**, otherwise it stays forever.
- **Not hooked anywhere yet:**
  - `Player_Slowed` / `Vfx_Player_Slowed` and `Player_Stun` / `Vfx_Player_Stun`: no slow or stun mechanic exists.
    When it is added, play them where the effect starts, attached to the player (`Play(player.position, player)`),
    and `VfxEvent.Stop` the instance where the effect ends. The stun asset already has an offset above the head.
  - Locked Roll (`Player_RollDenied` / `Vfx_Player_RollDenied`): already done on `Leo-UI` (`PlayerRoll.RollDenied`,
    played by `PlayerSounds` and `PlayerVfx`).
- **Already done on our side** (nothing to add): pickups, face landed, roll denied, player Shockwave attack (`PlayerVfx`),
  and damage / death for anything using our `Health` + `HealthSounds` / `HealthVfx`.

To hear every sound without enemies, open `Assets/Scenes/TestRoom.unity` and walk on the blue pads.
