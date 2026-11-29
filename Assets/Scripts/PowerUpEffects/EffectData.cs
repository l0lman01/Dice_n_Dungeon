
using UnityEngine;

public enum EffectType
{
    Passive,
    Active
}

public enum ActiveEffectMode
{
    Instant,
    Duration
}

[CreateAssetMenu(
    fileName = "NewEffect",
    menuName = "Dice N Dungeon/Effects/Effect Data"
)]
public class EffectData : ScriptableObject
{
    [Header("General")]
    [SerializeField] private string effectName;
    [TextArea(2, 5)]
    [SerializeField] private string description;
    [SerializeField] private Sprite icon;

    [Header("Effect Type")]
    [SerializeField] private EffectType effectType;

    [Header("Active Effect Settings")]
    [SerializeField] private ActiveEffectMode activeEffectMode;
    [SerializeField] private float cooldown = 5f;
    [SerializeField] private float duration = 10f;

    public string EffectName => effectName;
    public string Description => description;
    public Sprite Icon => icon;

    public EffectType Type => effectType;
    public ActiveEffectMode ActiveMode => activeEffectMode;

    public float Cooldown => cooldown;
    public float Duration => duration;

    private void OnValidate()
    {
        cooldown = Mathf.Max(0f, cooldown);
        duration = Mathf.Max(0f, duration);
    }
}
