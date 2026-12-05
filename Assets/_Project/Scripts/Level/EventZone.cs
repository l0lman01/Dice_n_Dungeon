using DiceNDungeon.Core;
using UnityEngine;

namespace DiceNDungeon.Level
{
    /// <summary>
    /// Raises an event channel when the player enters. Example: the dungeon exit raises RunWonEvent (victory screen).
    /// </summary>
    public class EventZone : PlayerZone
    {
        [Tooltip("Channel raised when the player enters, e.g. Data/RunWonEvent for an exit.")]
        [SerializeField] private VoidEventChannel channel; // raised on enter

        protected override void OnPlayerEnter(GameObject player)
        {
            if (channel != null) channel.Raise();
        }
    }
}
