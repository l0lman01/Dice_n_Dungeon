using UnityEngine;

[CreateAssetMenu(
    fileName = "Hero's Luck", 
    menuName = "Dice N Dungeon/Effects/Passives/HerosLuck"
)]
public class HerosLuck : PassiveEffectData
{
    public override void Apply(EffectContext context, int level)
    {
        if (context == null || context.PlayerStats == null)
            return;

        EffectLevelData levelData = GetLevelData(level);

        if (levelData == null)
            return;

        float multiplier = 1f + levelData.Value;

        context.PlayerStats.AddHerosLuckModifier(
            this,
            multiplier
        );

        Debug.Log(
            $"Hero's Luck activated! Level {level}: +{levelData.Value * 100}% to block incoming attacks."
        );
    }

    public override void Remove(EffectContext context)
    {
        if (context == null || context.PlayerStats == null)
            return;

        context.PlayerStats.RemoveHerosLuckModifier(this);

        Debug.Log("Hero's Luck' deactivated.");
    }
}
