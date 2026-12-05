# Hooking the sound effects into the enemy / player test code

The sounds already exist as assets in `Assets/_Project/Data/Audio/` (branch `Leo-UI`).
To play one from a script, you need two lines:

```csharp
using DiceNDungeon.Audio;

[Tooltip("Played when ...")]
[SerializeField] private SoundEvent attackSound; // drag e.g. Melee_Attack.asset here

attackSound.Play(transform.position); // where the sound should happen
```

An empty field is a problem: `Play` on a null field throws. Either assign the field in the prefab, or write
`if (attackSound != null) attackSound.Play(transform.position);`.

Line numbers below are from `origin/Daniel` (commit cd6f991). All paths are under `Assets/Scripts/TestingScripts/`.

| Sound asset | Script | Method | Add the line... |
|---|---|---|---|
| `Enemy_Hurt` (enemies) / `Player_Hurt` (player) | `PlayerTest/Combat/CharacterHealth.cs` | `TakeDamage` | after `float remainingDamage = damage;` (line 74) |
| `Enemy_Death` | `PlayerTest/Combat/CharacterHealth.cs` | `HandleDeath` | after `OnDeath?.Invoke();` (line 137) |
| `Player_Attack` | `PlayerTest/PlayerTestActions.cs` | `PerformAttack` | after `StartCoroutine(AttackCooldown());` (line 94) |
| `Melee_Attack` | `EnemyTest/MeleeAI.cs` | `AttackRoutine` | inside the `if`, next to `enemyCombat.TryAttack(target);` (line 59) |
| `Ranged_Projectile` | `EnemyTest/RangedAI.cs` | `FireProjectile` | after the `projectile.Initialize(...)` call (line 111), at `projectileSpawnPoint.position` |
| `Ranged_ProjectileImpact` | `EnemyTest/EnemyProjectile.cs` | `OnTriggerEnter` | just before `Destroy(gameObject);` (line 73), so it also plays on walls |
| `Ranged_Casting` | `EnemyTest/GroundSpell.cs` | `Execute` | after `Vector3 lockedPosition = transform.position;` (line 53) |
| `Ranged_AoE` | `EnemyTest/GroundSpell.cs` | `Execute` | after `eruptionVisual.SetActive(true);` (line 71), at `lockedPosition` |
| `Special_Prepare` | `EnemyTest/SpecialAI.cs` | `EnterPreparingDash` | after `visuals.SetPreparingDash();` (line 183) |
| `Special_Charge` | `EnemyTest/SpecialAI.cs` | `EnterDashing` | after `visuals.SetDashing();` (line 197) |
| `Special_Flee` | `EnemyTest/SpecialAI.cs` | `EnterRetreating` | after `visuals.SetRetreating();` (line 212) |

`CharacterHealth` is on the player and on all 4 enemy prefabs. Give each prefab its own assets:
`Player_Hurt` for the player and `Enemy_Hurt` / `Enemy_Death` for the enemies.

Two rules to follow:
- **Never put a sound in an `Update` / `FixedUpdate` state switch.** It would play every frame. Use the
  `Enter...()` methods, which run once per state change. `SpecialAI` and `RangedAI.Update` both run every frame.
- **Not hooked anywhere yet:**
  - `Player_Slowed` and `Player_Stun`: no slow or stun mechanic exists. Play them where the effect starts.
  - Locked Roll (`Player_RollDenied`): already done on `Leo-UI` (`PlayerRoll.RollDenied`, played by `PlayerSounds`).

To hear every sound without enemies, open `Assets/Scenes/TestRoom.unity` and walk on the blue pads.
