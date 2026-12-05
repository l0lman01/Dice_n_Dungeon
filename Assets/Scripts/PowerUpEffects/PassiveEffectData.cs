
using UnityEngine;

public enum PassiveActivationMode
{
    TopFace,
    EventBased,
    AlwaysActive
}

[CreateAssetMenu(
    fileName = "NewPassiveEffect",
    menuName = "Dice N Dungeon/Effects/Passive Effect"
)]
public abstract class PassiveEffectData : EffectData
{
    [Header("Activation")]
    [SerializeField] private PassiveActivationMode activationMode;

    [Header("Levels")]
    [SerializeField]
    private EffectLevelData[] levels =
    {
        new EffectLevelData(),
        new EffectLevelData(),
        new EffectLevelData()
    };

    public override EffectType Type => EffectType.Passive;

    public PassiveActivationMode ActivationMode => activationMode;

    public EffectLevelData GetLevelData(int level)
    {
        if (level < 1 || level > 3)
            return null;

        if (levels == null || levels.Length != 3)
            return null;

        return levels[level - 1];
    }

    public abstract void Apply(EffectContext context, int level);

    public abstract void Remove(EffectContext context);

#if UNITY_EDITOR
    protected override void OnValidate()
    {
        base.OnValidate();

        if (levels == null || levels.Length != 3)
            System.Array.Resize(ref levels, 3);

        for (int i = 0; i < 3; i++)
        {
            if (levels[i] == null)
                levels[i] = new EffectLevelData();
        }
    }
#endif
}
