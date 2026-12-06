using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(
    fileName = "Attack Speed Up", 
    menuName = "Dice N Dungeon/Effects/Passives/Attack Speed Up"
)]
public class AttackSpeedUp : PassiveEffectData
{
    public override void Apply(EffectContext context, int level)
    {
        if (context == null || context.PlayerStats == null)
            return;

        EffectLevelData levelData = GetLevelData(level);

        if (levelData == null)
            return;

        float multiplier = levelData.Value;

        context.PlayerStats.AddAttackSpeedMultiplier(
            this,
            multiplier
        );

        Debug.Log(
            $"Attack Speed Up activated! Level {level}: +{levelData.Value * 100}% Attack Speed."
        );
    }

    public override void Remove(EffectContext context)
    {
        if (context == null || context.PlayerStats == null)
            return;

        context.PlayerStats.RemoveAttackSpeedModifier(this);

        Debug.Log("Attack Speed Up deactivated.");
    }
}
