using UnityEngine;

[CreateAssetMenu(
    fileName = "Heroism", 
    menuName = "Dice N Dungeon/Effects/Passives/Heroism"
)]
public class Heroism : PassiveEffectData
{
    public override void Apply(EffectContext context, int level)
    {
        if (context == null || context.PlayerStats == null)
            return;

        EffectLevelData levelData = GetLevelData(level);

        if (levelData == null)
            return;

        float multiplier = 1f + levelData.Value;

        context.PlayerStats.AddHeroismModifier(
            this,
            multiplier
        );

        Debug.Log(
            $"Heroism activated! Level {level}: +{levelData.Value * 100}% to resurect."
        );
    }

    public override void Remove(EffectContext context)
    {
        if (context == null || context.PlayerStats == null)
            return;

        context.PlayerStats.RemoveHeroismModifier(this);

        Debug.Log("Heroism deactivated.");
    }
}
