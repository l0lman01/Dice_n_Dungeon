using UnityEngine;

[CreateAssetMenu(
    fileName = "DamageUp",
    menuName = "Dice N Dungeon/Effects/Passives/Damage Up"
)]
public class DamageUpEffect : PassiveEffectData
{
    public override void Apply(EffectContext context, int level)
    {
        if (context == null || context.PlayerStats == null)
            return;

        EffectLevelData levelData = GetLevelData(level);

        if (levelData == null)
            return;

        float multiplier = 1f + levelData.Value;

        context.PlayerStats.AddDamageMultiplier(
            this,
            multiplier
        );

        Debug.Log(
            $"Damage Up activated! Level {level}: +{levelData.Value * 100}% damage."
        );
    }

    public override void Remove(EffectContext context)
    {
        if (context == null || context.PlayerStats == null)
            return;

        context.PlayerStats.RemoveDamageModifier(this);

        Debug.Log("Damage Up deactivated.");
    }
}