using DiceNDungeon.Combat;
using DiceNDungeon.Core;
using DiceNDungeon.Player;
using UnityEditor;
using UnityEngine;

namespace DiceNDungeon.Editor
{
    /// <summary>
    /// Play Mode shortcuts to test the end-of-run screens before gameplay can trigger them:
    /// Dice n Dungeon > Debug > Kill Player / Win Run.
    /// </summary>
    public static class DebugMenu
    {
        [MenuItem("Dice n Dungeon/Debug/Kill Player")]
        public static void KillPlayer()
        {
            PlayerDie player = Object.FindAnyObjectByType<PlayerDie>();
            Health health = player != null ? player.GetComponent<Health>() : null;
            if (health == null)
            {
                Debug.LogWarning("Dice n Dungeon: no player Health found in the scene.");
                return;
            }
            if (health.IsInvulnerable) Debug.LogWarning("Dice n Dungeon: player is invulnerable (rolling?), try again.");
            health.TakeDamage(new DamageInfo(health.Current, null, player.transform.position));
        }

        [MenuItem("Dice n Dungeon/Debug/Win Run")]
        public static void WinRun()
        {
            var channel = AssetDatabase.LoadAssetAtPath<VoidEventChannel>(UISetupMenu.RunWonChannelPath);
            if (channel == null)
            {
                Debug.LogWarning($"Dice n Dungeon: no event channel at {UISetupMenu.RunWonChannelPath}. " +
                                 "Run 'Dice n Dungeon/UI/2. Add Game UI To Open Scene' once.");
                return;
            }
            channel.Raise();
        }

        [MenuItem("Dice n Dungeon/Debug/Kill Player", true)]
        [MenuItem("Dice n Dungeon/Debug/Win Run", true)]
        private static bool IsPlaying() => EditorApplication.isPlaying;
    }
}
