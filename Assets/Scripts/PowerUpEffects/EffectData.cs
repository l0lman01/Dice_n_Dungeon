
using UnityEngine;

public enum EffectType
{
    Passive,
    Active
}

public abstract class EffectData : ScriptableObject
{
    [Header("General")]
    [SerializeField] private string effectID;
    [SerializeField] private string effectName;

    [TextArea(2, 5)]
    [SerializeField] private string description;

    [SerializeField] private Sprite icon;

    public string EffectID => effectID;
    public string EffectName => effectName;
    public string Description => description;
    public Sprite Icon => icon;

    public abstract EffectType Type { get; }

#if UNITY_EDITOR
    protected virtual void OnValidate()
    {
        if (string.IsNullOrWhiteSpace(effectID))
            effectID = name;
    }
#endif
}
