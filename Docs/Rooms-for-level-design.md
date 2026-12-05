# Rooms: teleport exits and enemy spawns (for level design)

All rooms live in the same scene (the MapMaker places them on a grid). Walking into a room's **exit** fades the screen
to black, moves the player to another room's **entrance**, spawns that room's enemies (first visit only), and fades back in.
Nothing here needs code: it's all components on the room prefab. MapMaker itself is not changed.

## Setting up a room prefab

| On... | Add | Settings |
|---|---|---|
| The room's root object | `Room` | Tick **Is Start Room** only on the start room (its enemies spawn when the level starts). |
| An empty child on the floor, where the player arrives | `RoomEntrance` | **Id**: a name exits will use, e.g. `Corridor`, `Arena`, `Boss`. The green gizmo arrow shows its facing. |
| A child with a collider (a pad, a doorway box) | `RoomExit` | **Destination Id**: the entrance to reach. The collider becomes a trigger automatically. |
| Empty children where enemies appear | `EnemySpawnPoint` | **Enemies**: prefabs from `Assets/Prefab/Enemies` (one is picked at random per enemy), **Count**, **Radius** (spread). Red gizmo. |

### Two-way doors (rooms with a single doorway)

Put a `RoomEntrance` **and** a `RoomExit` on the same object: the door is where the player arrives *and* where they leave.
- Set the entrance's **Arrival Distance** to ~2.5 m and rotate the door so its blue axis points **into** the room: the
  player lands next to the door, not on it (arriving on it would not send them away anyway, but they'd have to step off
  and back on).
- On a dead-end room, tick **Go Back** on the exit: it returns the player to the door they came in through, wherever
  that was. No ID to set.
- A door can also point to an ID like any exit; going back through it then works because the other side's door
  remembers where the player came from.

Rules of thumb:
- Put the entrance **away from the room's own exit**, otherwise the player is sent away again on arrival.
- Make exit colliders **tall** (2-3 m): the trigger needs to overlap the player's capsule.
- IDs are not case-sensitive. Several rooms can share an ID: generated maps repeat prefabs, so an exit going to
  `Corridor` picks a **room not visited yet** first, then the **nearest** one. A room never sends you back into itself
  unless it's the only match.
- If nothing matches, the Console says `no RoomEntrance with ID '...'` and the player stays put.

## Already set up (nothing to do)

- The player prefab (`Mike Dieson`) has `PlayerTeleporter`: fade timings (out / hold / in), whoosh sound, arrival effect.
  The player is frozen and can't take damage during the trip.
- The game UI has the black fade (`ScreenFadeController`) and the Cinemachine camera has `CameraTeleportWarp` (the camera
  cuts instead of flying across the map). For a new gameplay scene: menu **Dice n Dungeon > UI > 2. Add Game UI To Open
  Scene** adds both.

## The map

The minimap (top right) and the full map (**M** / gamepad **Select**, pauses the game) show every room the player has
stood in, and a line between two rooms once the player went from one to the other. Nothing to set up: any object with a
`Room` component appears, sized from its renderers (floors, walls). A room the player never entered stays hidden.
Mark the start room with **Is Start Room** so it is not empty at the start.

## Try it

`Assets/Scenes/TestRoom.unity`, station **6 Rooms** (purple pad east of the sound pads): hub -> Room A (2 melee + 1 ranged)
-> Room B (special + melee) -> back to the hub. Room A's orange door (north) leads to Room C, a dead end with a single
two-way door (Go Back returns you to Room A's door). Going back to a room spawns nothing new. Press M for the map.
