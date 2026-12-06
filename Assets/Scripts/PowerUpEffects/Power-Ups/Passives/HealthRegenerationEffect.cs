
using System.Collections;
using UnityEngine;

[CreateAssetMenu(
    fileName = "Regeneration",
    menuName = "Dice N Dungeon/Effects/Passives/Health Regeneration"
)]
public class RegenerationEffect : PassiveEffectData
{
    public override void Apply(EffectContext context, int level)
    {
        if (context == null || context.PlayerStats == null)
            return;

        EffectLevelData levelData = GetLevelData(level);

        if (levelData == null)
            return;

        int time = (int)levelData.Value;

        context.PlayerStats.AddHealthRegenTimer(
            this,
            time
        );

        Debug.Log(
            $"Regeneration activated: Level {level}, " +
            $"Regeneration amount: +1 per {time}s"
        );
    }

    public override void Remove(EffectContext context)
    {
        if (context == null || context.PlayerStats == null)
            return;

        context.PlayerStats.RemoveHealthRegenTimer(this);

        Debug.Log("Health Regeneration deactivated.");
    }
}
