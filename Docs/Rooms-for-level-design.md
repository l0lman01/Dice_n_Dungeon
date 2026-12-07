# Rooms: teleport zones and enemy spawns (for level design)

All rooms live in the same scene (the MapMaker places them on a grid). Stepping on a **teleport zone** fades the screen
to black, moves the player to the linked zone in another room, spawns that room's enemies (first visit only), and fades
back in. Zones are linked in pairs and work **both ways**: zone A takes you to zone B, and stepping on zone B takes you
back to zone A. Nothing here needs code: it's all components on the room prefab. MapMaker itself is not changed.

Rooms placed **side by side** (like the MapMaker grid) don't need teleport zones: walking into a room's floor area
counts as entering it (its enemies spawn the first time). Untick **Enter On Walk In** on the `Room` to allow teleport
entry only.

## Setting up a room prefab

| On... | Add | Settings |
|---|---|---|
| The room's root object | `Room` | Tick **Is Start Room** only on the start room (its enemies spawn when the level starts, and the map shows it). |
| A child with a collider (a pad, a doorway box) | `RoomExit` (teleport zone) | **Id**: this zone's name. **Destination Id**: the zone to reach, or empty (see below). **Arrival Distance**: how far in front of this zone players land when they arrive here (default 2.5 m). |
| Empty children where enemies appear | `EnemySpawnPoint` | **Enemies**: prefabs from `Assets/Prefab/Enemies` (one is picked at random per enemy), **Count**, **Radius** (spread). Red gizmo. |

### Linking two zones

- **Zone A**: Id `Hall`, Destination `Crypt`.
- **Zone B**: Id `Crypt`, Destination **empty**: it goes back to the zone that leads to it (zone A).
  You can also write `Hall` there, which does the same thing.

The player lands **in front of** the destination zone (its blue axis, so rotate the zone to face into the room), not on
it. To go back, they step on it. A room with a single doorway just needs one zone with an empty destination.

Rules of thumb:
- Make zone colliders **tall** (2-3 m): the trigger needs to overlap the player's capsule. They become triggers automatically.
- Keep **Arrival Distance** larger than half the zone's size, so the player lands next to it, not inside it.
- IDs are not case-sensitive. Several zones can share an ID: generated maps repeat prefabs, so a zone going to `Crypt`
  picks a **room not visited yet** first, then the **nearest** one. With an empty destination, the zone sends the player
  back to whichever zone they actually came from.
- If nothing matches, the Console says so and the player stays put.
- `RoomEntrance` is a one-way arrival point (an empty object with an Id): use it for places with no way back.

## Already set up (nothing to do)

- The player (`Player Character`, inside `Room_Start`) gets a `PlayerTeleporter` in the prototype's start room variant:
  fade timings (out / hold / in), whoosh sound, arrival effect. The player is frozen during the trip.
- The game UI has the black fade (`ScreenFadeController`) and the map (`MapController`); the Cinemachine camera has
  `CameraTeleportWarp` (the camera cuts instead of flying across the map). For a new gameplay scene: menu
  **Dice n Dungeon > UI > 2. Add Game UI To Open Scene** adds all of them.

## The map

The minimap (top right) and the full map (**M** / gamepad **Select**, pauses the game) show every room the player has
stood in, and a line between two rooms once the player went from one to the other. Nothing to set up: any object with a
`Room` component appears, sized from its renderers (floors, walls). A room the player never entered stays hidden.

## The prototype

`Assets/Scenes/Prototype.unity` generates the level with the MapMaker from **variants** of your prefabs in
`Assets/_Project/Prefabs/Prototype` (`P_<your prefab name>`): your originals in `Assets/LD` are untouched, and your changes
to them show up in the variants. The variants enlarge the rooms (x2 on the ground: 60 m), add invisible walls on the
edges, a `Room` and two `EnemySpawnPoint`s (placed on free floor).
- `Room_Start`: the copy of the player inside your prefab is replaced by the up-to-date `Prefab/Player Character`.
- `Room_Boss` is the last room of the level (`Room_End` is only used if there is no boss room): the boss stands in the
  middle and attacks 1.5 s after the player enters; beating it wins the run.
- Keep each room's root at floor level: decor may hang below it, but the "walked into the room" trigger sits on the
  root's height.

Rooms are spread apart on the grid (100 m). When the level starts, `RoomLinker` puts a **door** (purple pad, a
`RoomExit`) in the middle of each side that faces another room: the east door of a room leads to the west door of the
room to its east, and back. The map draws each room's real floor (walls and holes included).

**New or changed LD room?** Menu **Dice n Dungeon > Prototype > Rebuild Room Variants** (with `Prototype.unity` open,
then save). Every prefab in `Assets/LD/Room` and `Assets/LD/KeyRoom` gets its variant; the scale, gap, enemies and
door look are in `Prefabs/Prototype/PrototypeRoomSettings.asset`. Edit the variants by hand only for one-off tweaks:
a rebuild resets them.

## Try it

`Assets/Scenes/TestRoom.unity`, station **6 Rooms** (purple pad east of the sound pads): `Hub` <-> `TestA` (Room A,
2 melee + 1 ranged). From Room A: `A_East` <-> `TestB` (Room B, special + melee) and `A_North` <-> `TestC` (Room C,
1 melee). Every far-side zone has an empty destination and takes you back. Going back to a room spawns nothing new.
Press M for the map.
