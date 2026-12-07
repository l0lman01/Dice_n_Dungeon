using DiceNDungeon.Audio;
using DiceNDungeon.Core;
using DiceNDungeon.Vfx;
using UnityEngine;

namespace DiceNDungeon.Editor
{
    /// <summary>
    /// Settings of the menu Dice n Dungeon > Prototype > Rebuild Room Variants (asset in Prefabs/Prototype): which LD
    /// prefabs become room variants, how much they are enlarged, which enemies they spawn, and the generator spacing.
    /// </summary>
    [CreateAssetMenu(menuName = "Dice n Dungeon/Prototype Room Settings", fileName = "PrototypeRoomSettings")]
    public class PrototypeRoomSettings : ScriptableObject
    {
        [Header("Source (level design prefabs, never modified)")]
        [Tooltip("Folder of the regular rooms (each prefab becomes a P_ variant).")]
        [SerializeField] private string roomsFolder = "Assets/LD/Room"; // project path

        [Tooltip("Folder of the key rooms (more enemies).")]
        [SerializeField] private string keyRoomsFolder = "Assets/LD/KeyRoom"; // project path

        [Tooltip("Start room (contains the player and camera).")]
        [SerializeField] private GameObject startRoom; // LD prefab

        [Tooltip("End room (gets the exit pad). Used as the level's last room only when there is no boss room.")]
        [SerializeField] private GameObject endRoom; // LD prefab

        [Tooltip("Boss arena: the level's last room when set (the boss is placed in it, beating it wins the run).")]
        [SerializeField] private GameObject bossRoom; // LD prefab

        [Tooltip("Boss placed in the center of the boss room (teammate BossController prefab).")]
        [SerializeField] private GameObject boss; // enemy prefab

        [Tooltip("Player prefab put in the start room in place of the LD room's own copy of the player (keeps it up to date).")]
        [SerializeField] private GameObject player; // player prefab

        [Tooltip("Filler for empty grid cells.")]
        [SerializeField] private GameObject voidRoom; // LD prefab

        [Header("Size")]
        [Tooltip("Width of an LD room as built, in meters.")]
        [SerializeField, Min(1f)] private float baseRoomSize = 30f; // m

        [Tooltip("The variants enlarge the rooms on the ground by this factor (walls keep their height). " +
                 "The player, camera and enemies are not scaled.")]
        [SerializeField, Min(0.25f)] private float scale = 2f; // x

        [Tooltip("Empty space between two rooms on the generated grid (rooms are linked by teleport doors).")]
        [SerializeField, Min(0f)] private float gapBetweenRooms = 40f; // m

        [Header("Content")]
        [Tooltip("Melee enemy prefab.")]
        [SerializeField] private GameObject meleeEnemy; // enemy prefab

        [Tooltip("Ranged enemy prefab.")]
        [SerializeField] private GameObject rangedEnemy; // enemy prefab

        [Tooltip("Special enemy prefab (key rooms).")]
        [SerializeField] private GameObject specialEnemy; // enemy prefab

        [Tooltip("Material of the teleport doors and the exit pad.")]
        [SerializeField] private Material doorMaterial; // pad look

        [Tooltip("Raised by the exit pad (victory).")]
        [SerializeField] private VoidEventChannel runWonChannel; // victory channel

        [Header("Teleport (PlayerTeleporter added to the start room's player)")]
        [Tooltip("Screen fade channel (Data/ScreenFadeEvent). Empty = instant cut.")]
        [SerializeField] private ScreenFadeChannel fadeChannel; // black fade

        [Tooltip("Played when leaving and when arriving (e.g. Data/Audio/Player_Teleport).")]
        [SerializeField] private SoundEvent teleportSound; // whoosh

        [Tooltip("Played on the player when it arrives (e.g. Data/VFX/Vfx_Player_Teleport).")]
        [SerializeField] private VfxEvent teleportVfx; // arrival flash

        public string RoomsFolder => roomsFolder;
        public string KeyRoomsFolder => keyRoomsFolder;
        public GameObject StartRoom => startRoom;
        public GameObject EndRoom => endRoom;
        public GameObject BossRoom => bossRoom;
        public GameObject Boss => boss;
        public GameObject Player => player;
        public GameObject VoidRoom => voidRoom;
        public float BaseRoomSize => baseRoomSize;
        public float Scale => scale;
        public float RoomSize => baseRoomSize * scale;
        public float Spacing => RoomSize + gapBetweenRooms;
        public GameObject MeleeEnemy => meleeEnemy;
        public GameObject RangedEnemy => rangedEnemy;
        public GameObject SpecialEnemy => specialEnemy;
        public Material DoorMaterial => doorMaterial;
        public VoidEventChannel RunWonChannel => runWonChannel;
        public ScreenFadeChannel FadeChannel => fadeChannel;
        public SoundEvent TeleportSound => teleportSound;
        public VfxEvent TeleportVfx => teleportVfx;
    }
}
