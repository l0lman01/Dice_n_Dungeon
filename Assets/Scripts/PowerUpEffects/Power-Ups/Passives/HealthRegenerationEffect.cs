
using UnityEngine;

[CreateAssetMenu(
    fileName = "Regeneration",
    menuName = "Dice N Dungeon/Effects/Passives/Health Regeneration"
)]
public class RegenerationEffect : PassiveEffectData
{
    public override void Apply(EffectContext context, int level)
    {
        if (context == null ||
            context.CharacterHealth == null ||
            context.EquippedEffect == null ||
            context.Owner == null)
        {
            Debug.LogError("RegenerationEffect: Invalid EffectContext.");
            return;
        }

        EffectLevelData levelData = GetLevelData(level);

        if (levelData == null)
            return;

        float interval = levelData.Value;

        RegenerationRuntime runtime =
            context.Owner.AddComponent<RegenerationRuntime>();

        runtime.Initialize(
            context.CharacterHealth,
            context.EquippedEffect,
            interval
        );

        Debug.Log(
            $"Regeneration activated: Level {level}, " +
            $"0.5 HP every {interval} seconds."
        );
    }

    public override void Remove(EffectContext context)
    {
        if (context == null || context.Owner == null)
            return;

        RegenerationRuntime runtime =
            context.Owner.GetComponent<RegenerationRuntime>();

        if (runtime == null)
            return;

        runtime.Deactivate();
        Destroy(runtime);

        Debug.Log("Health Regeneration deactivated.");
    }
}
