using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DiceNDungeon.Level;
using DiceNDungeon.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace DiceNDungeon.Editor
{
    /// <summary>
    /// Menu Dice n Dungeon > Prototype. Rebuild Room Variants: makes a P_ prefab variant of every LD room (the LD
    /// originals are never modified, and their later changes flow into the variants) with: ground scale, edge walls,
    /// a Room, enemy spawn points on free floor, the exit pad (end room), and player adapters (start room). If the open
    /// scene has a MapMaker, it is pointed at the variants with the right spacing, and a RoomLinker adds the doors at runtime.
    /// Settings: Prefabs/Prototype/PrototypeRoomSettings.asset.
    /// </summary>
    public static class PrototypeMenu
    {
        public const string Folder = "Assets/_Project/Prefabs/Prototype";
        public const string SettingsPath = Folder + "/PrototypeRoomSettings.asset";
        public const string PlayerHudPath = Folder + "/Player HUD.prefab"; // teammate HUD canvas copy (hearts, shields)

        private const float WallHeight = 6f; // m, invisible walls on the room edges
        private const float SpawnClearance = 1.2f; // m, free radius needed around a spawn point

        // Spawn candidates in an unscaled LD room (meters from its center): diagonals first, away from the side doors.
        private static readonly Vector3[] SpawnCandidates =
        {
            new(7f, 0f, 7f), new(-7f, 0f, -7f), new(7f, 0f, -7f), new(-7f, 0f, 7f),
            new(9f, 0f, 0f), new(-9f, 0f, 0f), new(0f, 0f, 9f), new(0f, 0f, -9f),
        };

        [MenuItem("Dice n Dungeon/Prototype/Rebuild Room Variants")]
        public static void RebuildRoomVariants()
        {
            PrototypeRoomSettings settings = GetOrCreateSettings();
            if (settings.StartRoom == null || settings.EndRoom == null)
            {
                Debug.LogError($"Prototype: set the start and end rooms in {SettingsPath}.", settings);
                Selection.activeObject = settings;
                return;
            }

            Scene preview = EditorSceneManager.NewPreviewScene(); // build away from the open scene (spawn checks need physics)
            var log = new List<string>();
            try
            {
                GameObject start = Variant(preview, settings, settings.StartRoom, root => SetupStart(root, settings));
                GameObject end = settings.BossRoom != null
                    ? Variant(preview, settings, settings.BossRoom, root => SetupBoss(root, settings))
                    : Variant(preview, settings, settings.EndRoom, root => SetupEnd(root, settings));
                List<GameObject> rooms = Folder_(settings.RoomsFolder).Select(src => Variant(preview, settings, src,
                    root => AddSpawns(preview, root, settings, false, log))).ToList();
                List<GameObject> keys = Folder_(settings.KeyRoomsFolder).Select(src => Variant(preview, settings, src,
                    root => AddSpawns(preview, root, settings, true, log))).ToList();
                AssetDatabase.SaveAssets();
                RemoveStaleVariants(new[] { start, end }.Concat(rooms).Concat(keys), log);

                string scene = WireOpenScene(settings, start, end, rooms, keys);
                Debug.Log($"Prototype: {rooms.Count} rooms, {keys.Count} key rooms, start + end rebuilt (x{settings.Scale}, " +
                          $"{settings.RoomSize} m). {scene}\n{string.Join("\n", log)}");
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(preview);
            }
        }

        private static IEnumerable<GameObject> Folder_(string folder) =>
            AssetDatabase.IsValidFolder(folder)
                ? AssetDatabase.FindAssets("t:Prefab", new[] { folder })
                    .Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p)
                    .Select(AssetDatabase.LoadAssetAtPath<GameObject>)
                : Enumerable.Empty<GameObject>();

        private static PrototypeRoomSettings GetOrCreateSettings()
        {
            var settings = AssetDatabase.LoadAssetAtPath<PrototypeRoomSettings>(SettingsPath);
            if (settings == null)
            {
                if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/_Project/Prefabs", "Prototype");
                settings = ScriptableObject.CreateInstance<PrototypeRoomSettings>();
                AssetDatabase.CreateAsset(settings, SettingsPath);
            }

            // Fill empty references with the project defaults (new asset, or fields added since it was created).
            var so = new SerializedObject(settings);
            void Default(string property, string path)
            {
                SerializedProperty p = so.FindProperty(property);
                if (p != null && p.objectReferenceValue == null) p.objectReferenceValue = AssetDatabase.LoadAssetAtPath<Object>(path);
            }
            Default("startRoom", "Assets/LD/Room_Start.prefab");
            Default("endRoom", "Assets/LD/Room_End.prefab");
            Default("bossRoom", "Assets/LD/Room_Boss.prefab");
            Default("boss", "Assets/Prefab/Enemies/Boss.prefab");
            Default("player", "Assets/Prefab/Player Character.prefab");
            Default("voidRoom", "Assets/LD/Void.prefab");
            Default("meleeEnemy", "Assets/Prefab/Enemies/MeleeEnemy.prefab");
            Default("rangedEnemy", "Assets/Prefab/Enemies/RangedEnemy.prefab");
            Default("specialEnemy", "Assets/Prefab/Enemies/SpecialEnemy.prefab");
            Default("doorMaterial", "Assets/_Project/Prefabs/TestRoom/Portal.mat");
            Default("runWonChannel", UISetupMenu.RunWonChannelPath);
            Default("fadeChannel", UISetupMenu.ScreenFadeChannelPath);
            Default("teleportSound", "Assets/_Project/Data/Audio/Player_Teleport.asset");
            Default("teleportVfx", "Assets/_Project/Data/VFX/Vfx_Player_Teleport.asset");
            if (so.ApplyModifiedPropertiesWithoutUndo()) AssetDatabase.SaveAssets();
            return settings;
        }

        /// <summary>Instantiates the LD prefab, applies the common edits + <paramref name="edit"/>, saves it as P_&lt;name&gt; (GUID kept on rebuilds).</summary>
        private static GameObject Variant(Scene preview, PrototypeRoomSettings settings, GameObject source, Action<GameObject> edit)
        {
            string path = $"{Folder}/P_{source.name.Replace(" ", "_")}.prefab";
            var root = (GameObject)PrefabUtility.InstantiatePrefab(source, preview);
            root.transform.position = Vector3.zero;
            ScaleGround(root, settings.Scale);
            AddEdgeWalls(root, settings.RoomSize);
            if (root.GetComponent<Room>() == null) root.AddComponent<Room>();
            edit(root);
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return saved;
        }

        /// <summary>Scales the room's geometry on X/Z around its center; characters and cameras keep their size.</summary>
        private static void ScaleGround(GameObject root, float scale)
        {
            if (Mathf.Approximately(scale, 1f)) return;
            foreach (Transform child in root.transform)
            {
                bool actor = child.GetComponentInChildren<Rigidbody>(true) != null || child.GetComponentInChildren<Camera>(true) != null
                             || child.GetComponentsInChildren<MonoBehaviour>(true).Any(m => m != null && m.GetType().Name.StartsWith("Cinemachine"))
                             || child.name.Contains("Camera");
                if (actor) continue;
                Vector3 p = child.localPosition, s = child.localScale;
                child.localPosition = new Vector3(p.x * scale, p.y, p.z * scale);
                child.localScale = new Vector3(s.x * scale, s.y, s.z * scale);
            }
        }

        /// <summary>Invisible walls on the four edges: rooms are apart, so nobody walks off the floor.</summary>
        private static void AddEdgeWalls(GameObject root, float roomSize)
        {
            var walls = new GameObject("Edge Walls");
            walls.transform.SetParent(root.transform, false);
            float half = roomSize * 0.5f, length = roomSize + 2f;
            void Wall(string name, Vector3 position, Vector3 size)
            {
                var go = new GameObject(name);
                go.transform.SetParent(walls.transform, false);
                go.transform.localPosition = position;
                go.AddComponent<BoxCollider>().size = size;
            }
            Wall("East", new Vector3(half + 0.5f, WallHeight / 2f, 0f), new Vector3(1f, WallHeight, length));
            Wall("West", new Vector3(-half - 0.5f, WallHeight / 2f, 0f), new Vector3(1f, WallHeight, length));
            Wall("North", new Vector3(0f, WallHeight / 2f, half + 0.5f), new Vector3(length, WallHeight, 1f));
            Wall("South", new Vector3(0f, WallHeight / 2f, -half - 0.5f), new Vector3(length, WallHeight, 1f));
        }

        private static void SetupStart(GameObject root, PrototypeRoomSettings settings)
        {
            SetField(root.GetComponent<Room>(), "isStartRoom", p => p.boolValue = true);
            ReplacePlayer(root, settings.Player);

            // Health adapter for our UI (CharacterHealthSource lives in Assembly-CSharp, next to the teammate code).
            Type healthSource = Type.GetType("CharacterHealthSource, Assembly-CSharp");
            MonoBehaviour health = Find(root, "CharacterHealth");
            if (health != null && healthSource != null && health.GetComponent(healthSource) == null)
                health.gameObject.AddComponent(healthSource);

            // Teleporter on the player (the Rigidbody with tag Player): settings copied from our player prefab.
            Rigidbody player = root.GetComponentsInChildren<Rigidbody>(true).FirstOrDefault(b => b.CompareTag(PlayerLookup.PlayerTag));
            if (player != null)
            {
                var teleporter = player.GetComponent<PlayerTeleporter>(); // (Unity "fake null": no ?? on components)
                if (teleporter == null) teleporter = player.gameObject.AddComponent<PlayerTeleporter>();
                SetField(teleporter, "fadeChannel", p => p.objectReferenceValue = settings.FadeChannel);
                SetField(teleporter, "departSound", p => p.objectReferenceValue = settings.TeleportSound);
                SetField(teleporter, "arriveSound", p => p.objectReferenceValue = settings.TeleportSound);
                SetField(teleporter, "arriveVfx", p => p.objectReferenceValue = settings.TeleportVfx);
                Behaviour[] pause = new[] { "PlayerMovement", "PlayerActions" }
                    .Select(n => (Behaviour)Find(player.gameObject, n)).Where(b => b != null).ToArray();
                SetField(teleporter, "pauseWhileTraveling", p =>
                {
                    p.arraySize = pause.Length;
                    for (int i = 0; i < pause.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = pause[i];
                });
            }

            // Camera cut on teleport (Game.Cinemachine assembly, added by type name).
            Type warp = Type.GetType("DiceNDungeon.CameraControl.CameraTeleportWarp, Game.Cinemachine");
            MonoBehaviour cinemachine = Find(root, "CinemachineCamera");
            if (cinemachine != null && warp != null && cinemachine.GetComponent(warp) == null) cinemachine.gameObject.AddComponent(warp);
        }

        private static void SetupEnd(GameObject root, PrototypeRoomSettings settings)
        {
            GameObject pad = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pad.name = "Exit Pad";
            pad.transform.SetParent(root.transform, false);
            pad.transform.localPosition = new Vector3(0f, 0.1f, 0f);
            pad.transform.localScale = new Vector3(4f, 0.2f, 4f);
            if (settings.DoorMaterial != null) pad.GetComponent<Renderer>().sharedMaterial = settings.DoorMaterial;
            pad.GetComponent<BoxCollider>().size = new Vector3(1f, 15f, 1f); // 3 m tall trigger
            var zone = pad.AddComponent<EventZone>();
            SetField(zone, "channel", p => p.objectReferenceValue = settings.RunWonChannel);
            SetField(zone, "once", p => p.boolValue = true);

            var label = new GameObject("Label EXIT");
            label.transform.SetParent(root.transform, false);
            label.transform.localPosition = new Vector3(0f, 2.5f, 0f);
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var text = label.AddComponent<TextMesh>();
            text.text = "EXIT";
            text.font = font;
            text.fontSize = 64;
            text.characterSize = 0.06f;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            label.GetComponent<MeshRenderer>().sharedMaterial = font.material;
            label.AddComponent<Billboard>();
        }

        /// <summary>
        /// Swaps the LD room's own (unpacked, outdated) copy of the player for an instance of the player prefab, then
        /// re-points the links between the player and the room's cameras in both directions.
        /// </summary>
        private static void ReplacePlayer(GameObject root, GameObject prefab)
        {
            Rigidbody oldBody = root.GetComponentsInChildren<Rigidbody>(true).FirstOrDefault(b => b.CompareTag(PlayerLookup.PlayerTag));
            if (prefab == null || oldBody == null) return;
            GameObject old = oldBody.gameObject;
            if (PrefabUtility.GetCorrespondingObjectFromOriginalSource(old) == prefab) return; // already the prefab

            var fresh = (GameObject)PrefabUtility.InstantiatePrefab(prefab, old.transform.parent);
            fresh.transform.SetLocalPositionAndRotation(old.transform.localPosition, old.transform.localRotation);

            // Same object in the new player: the root, a root component of the same type, or a child at the same path.
            Object Map(Object target)
            {
                Transform t = target is Component c ? c.transform : ((GameObject)target).transform;
                string path = AnimationUtility.CalculateTransformPath(t, old.transform);
                Transform mapped = path.Length == 0 ? fresh.transform : fresh.transform.Find(path);
                if (mapped == null) mapped = fresh.transform;
                if (target is GameObject) return mapped.gameObject;
                Component same = mapped.GetComponent(target.GetType());
                return same != null ? same : fresh.GetComponent(target.GetType());
            }

            // 1) The player's links to the room (cameras): copied onto the same components of the new player.
            foreach (Component oldComponent in old.GetComponents<Component>())
            {
                if (oldComponent == null || oldComponent is Transform) continue;
                Component newComponent = fresh.GetComponent(oldComponent.GetType());
                if (newComponent == null) continue;
                var from = new SerializedObject(oldComponent);
                var to = new SerializedObject(newComponent);
                SerializedProperty it = from.GetIterator();
                while (it.Next(true))
                {
                    if (it.propertyType != SerializedPropertyType.ObjectReference || it.objectReferenceValue == null) continue;
                    Transform t = it.objectReferenceValue is Component rc ? rc.transform : it.objectReferenceValue is GameObject rg ? rg.transform : null;
                    if (t == null || !t.IsChildOf(root.transform) || t.IsChildOf(old.transform)) continue;
                    SerializedProperty target = to.FindProperty(it.propertyPath);
                    if (target != null) target.objectReferenceValue = it.objectReferenceValue;
                }
                to.ApplyModifiedPropertiesWithoutUndo();
            }

            // 2) The room's links to the player (camera target): redirected to the new player.
            foreach (Component c in root.GetComponentsInChildren<Component>(true))
            {
                if (c == null || c is Transform || c.transform.IsChildOf(old.transform) || c.transform.IsChildOf(fresh.transform)) continue;
                var so = new SerializedObject(c);
                SerializedProperty it = so.GetIterator();
                bool changed = false;
                while (it.Next(true))
                {
                    if (it.propertyType != SerializedPropertyType.ObjectReference || it.objectReferenceValue == null) continue;
                    Transform t = it.objectReferenceValue is Component rc ? rc.transform : it.objectReferenceValue is GameObject rg ? rg.transform : null;
                    if (t == null || !t.IsChildOf(old.transform)) continue;
                    it.objectReferenceValue = Map(it.objectReferenceValue);
                    changed = true;
                }
                if (changed) so.ApplyModifiedPropertiesWithoutUndo();
            }

            Object.DestroyImmediate(old);
        }

        /// <summary>Boss arena: the boss in the middle, started on first entry by BossArena, victory when it dies.</summary>
        private static void SetupBoss(GameObject root, PrototypeRoomSettings settings)
        {
            if (settings.Boss == null)
            {
                Debug.LogWarning($"Prototype: no boss prefab in {SettingsPath}: the boss room is empty.", settings);
                return;
            }
            var boss = (GameObject)PrefabUtility.InstantiatePrefab(settings.Boss, root.transform);
            boss.transform.SetLocalPositionAndRotation(new Vector3(0f, 0f, 0f), Quaternion.Euler(0f, 180f, 0f));

            // The prefab points at the player prefab asset: clear it so the boss finds the real player by tag.
            SetField(Find(boss, "BossMovement"), "target", p => p.objectReferenceValue = null);
            SetField(Find(boss, "BossHandController"), "playerTarget", p => p.objectReferenceValue = null);
            SetField(Find(boss, "BossController"), "debugStartFightOnPlay", p => p.boolValue = false);

            Type healthSource = Type.GetType("CharacterHealthSource, Assembly-CSharp");
            MonoBehaviour health = Find(boss, "CharacterHealth");
            if (health != null && healthSource != null && health.GetComponent(healthSource) == null)
                health.gameObject.AddComponent(healthSource);

            Type arenaType = Type.GetType("BossArena, Assembly-CSharp");
            if (arenaType == null) return;
            Component arena = root.AddComponent(arenaType);
            SetField(arena, "boss", p => p.objectReferenceValue = Find(boss, "BossController"));
            SetField(arena, "victoryChannel", p => p.objectReferenceValue = settings.RunWonChannel);
        }

        /// <summary>Deletes P_ variants whose LD room no longer exists (renamed or removed by level design).</summary>
        private static void RemoveStaleVariants(IEnumerable<GameObject> built, List<string> log)
        {
            var keep = new HashSet<string>(built.Where(b => b != null).Select(AssetDatabase.GetAssetPath));
            // Files on disk, not FindAssets: a variant whose source was deleted is a broken prefab that the search skips.
            foreach (string path in Directory.GetFiles(Folder, "P_*.prefab").Select(f => f.Replace(Path.DirectorySeparatorChar, '/')))
            {
                if (keep.Contains(path) || !Path.GetFileName(path).StartsWith("P_")) continue;
                AssetDatabase.DeleteAsset(path);
                log.Add($"  removed stale variant {path}");
            }
        }

        /// <summary>Two spawn points on free floor (checked with physics in the preview scene).</summary>
        private static void AddSpawns(Scene preview, GameObject root, PrototypeRoomSettings settings, bool key, List<string> log)
        {
            Physics.SyncTransforms();
            PhysicsScene physics = preview.GetPhysicsScene();
            var overlaps = new Collider[8];
            var spots = new List<Vector3>();
            foreach (Vector3 candidate in SpawnCandidates)
            {
                Vector3 local = candidate * settings.Scale;
                Vector3 world = root.transform.position + local;
                if (physics.OverlapSphere(world + Vector3.up * 1.5f, SpawnClearance, overlaps, ~0, QueryTriggerInteraction.Ignore) > 0) continue;
                if (!physics.Raycast(world + Vector3.up * 3f, Vector3.down, out RaycastHit hit, 6f, ~0, QueryTriggerInteraction.Ignore)
                    || Mathf.Abs(hit.point.y) > 0.3f) continue; // no floor at ground level
                spots.Add(local);
                if (spots.Count == 2) break;
            }
            log.Add($"  {root.name}: spawns at {string.Join(" ", spots.Select(s => $"({s.x:F0},{s.z:F0})"))}");
            if (spots.Count == 0) return;
            Vector3 first = spots[0], second = spots[spots.Count - 1];
            if (key)
            {
                AddSpawn(root, "Spawn Special", first, 1, settings.SpecialEnemy);
                AddSpawn(root, "Spawn Mixed", second, 2, settings.MeleeEnemy, settings.RangedEnemy);
            }
            else
            {
                AddSpawn(root, "Spawn Melee", first, 2, settings.MeleeEnemy);
                AddSpawn(root, "Spawn Ranged", second, 1, settings.RangedEnemy);
            }
        }

        private static void AddSpawn(GameObject root, string name, Vector3 local, int count, params GameObject[] enemies)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root.transform, false);
            go.transform.localPosition = local;
            GameObject[] valid = enemies.Where(e => e != null).ToArray();
            SetField(go.AddComponent<EnemySpawnPoint>(), "enemies", p =>
            {
                p.arraySize = valid.Length;
                for (int i = 0; i < valid.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = valid[i];
            });
            SetField(go.GetComponent<EnemySpawnPoint>(), "count", p => p.intValue = count);
        }

        /// <summary>Points the open scene's MapMaker at the variants and makes sure a RoomLinker is there.</summary>
        private static string WireOpenScene(PrototypeRoomSettings settings, GameObject start, GameObject end,
                                            List<GameObject> rooms, List<GameObject> keys)
        {
            MonoBehaviour maker = Object.FindObjectsByType<MonoBehaviour>().FirstOrDefault(m => m != null && m.GetType().Name == "MapMaker");
            if (maker == null) return "No MapMaker in the open scene: open Prototype.unity and run it again to wire the scene.";

            var so = new SerializedObject(maker);
            so.FindProperty("mapStart").objectReferenceValue = start;
            so.FindProperty("mapEnd").objectReferenceValue = end;
            void List(string name, IReadOnlyList<GameObject> items)
            {
                SerializedProperty p = so.FindProperty(name);
                p.arraySize = items.Count;
                for (int i = 0; i < items.Count; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
            }
            List("mapModules", rooms);
            List("KeyModules", keys);
            List("mapBackgroundModules", settings.VoidRoom != null ? new[] { settings.VoidRoom } : Array.Empty<GameObject>());
            so.FindProperty("spacing").intValue = Mathf.RoundToInt(settings.Spacing);
            so.ApplyModifiedProperties();

            var linker = Object.FindAnyObjectByType<RoomLinker>();
            if (linker == null) linker = maker.gameObject.AddComponent<RoomLinker>();
            SetField(linker, "roomSize", p => p.floatValue = settings.RoomSize);
            SetField(linker, "doorMaterial", p => p.objectReferenceValue = settings.DoorMaterial);

            // Enemy drops (teammate DropController) need one RewardSpawner in the scene.
            Type rewardSpawner = Type.GetType("RewardSpawner, Assembly-CSharp");
            if (rewardSpawner != null && Object.FindAnyObjectByType(rewardSpawner) == null)
                new GameObject("Reward Spawner").AddComponent(rewardSpawner);

            // Teammate HUD (hearts, shields, power-up slots): replaces our HP bar.
            var playerHud = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerHudPath);
            Type binder = Type.GetType("PlayerHudBinder, Assembly-CSharp");
            if (playerHud != null && binder != null && Object.FindAnyObjectByType(binder) == null)
                PrefabUtility.InstantiatePrefab(playerHud, maker.gameObject.scene);
            var hud = Object.FindAnyObjectByType<UI.HudController>();
            if (hud != null && playerHud != null) SetField(hud, "showHealthBar", p => p.boolValue = false);

            GameObject oldBounds = GameObject.Find("Map Bounds"); // walls of the old side-by-side layout
            if (oldBounds != null) Object.DestroyImmediate(oldBounds);

            EditorSceneManager.MarkSceneDirty(maker.gameObject.scene);
            return $"Scene '{maker.gameObject.scene.name}' wired (spacing {settings.Spacing} m): save it.";
        }

        private static MonoBehaviour Find(GameObject root, string typeName) =>
            root.GetComponentsInChildren<MonoBehaviour>(true).FirstOrDefault(m => m != null && m.GetType().Name == typeName);

        private static void SetField(Object target, string property, Action<SerializedProperty> set)
        {
            var so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(property);
            if (p == null)
            {
                Debug.LogWarning($"Prototype: {target.GetType().Name} has no field '{property}'.", target);
                return;
            }
            set(p);
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
