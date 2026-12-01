
using UnityEngine;

[CreateAssetMenu(
    fileName = "SpeedUp",
    menuName = "Dice N Dungeon/Effects/Passives/Speed Up"
)]
public class SpeedUpEffect : PassiveEffectData
{
    public override void Apply(EffectContext context, int level)
    {
        if (context == null || context.PlayerStats == null)
            return;

        EffectLevelData levelData = GetLevelData(level);

        if (levelData == null)
            return;

        float multiplier = 1f + levelData.Value;

        context.PlayerStats.AddSpeedMultiplier(
            this,
            multiplier
        );

        Debug.Log(
            $"Speed Up activated: Level {level}, " +
            $"Speed multiplier: x{multiplier}"
        );
    }

    public override void Remove(EffectContext context)
    {
        if (context == null || context.PlayerStats == null)
            return;

        context.PlayerStats.RemoveSpeedModifier(this);

        Debug.Log("Speed Up deactivated.");
    }
}
