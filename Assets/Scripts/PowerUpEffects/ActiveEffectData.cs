
using UnityEngine;

public enum ActiveEffectMode
{
    Instant,
    Duration
}

public abstract class ActiveEffectData : EffectData
{
    [Header("Activation")]
    [SerializeField] private ActiveEffectMode activeEffectMode;

    [SerializeField] private float castTime;
    [SerializeField] private float cooldown = 5f;

    [Header("Duration")]
    [SerializeField] private float duration = 10f;

    [Header("Charges")]
    [SerializeField] private int maxCharges = 1;
    [SerializeField] private float rechargeTime = 5f;

    [Header("Consumption")]
    [SerializeField] private bool destroyAfterUse;

    public override EffectType Type => EffectType.Active;

    public ActiveEffectMode ActiveMode => activeEffectMode;
    public float CastTime => castTime;
    public float Cooldown => cooldown;
    public float Duration => duration;

    public int MaxCharges => maxCharges;
    public float RechargeTime => rechargeTime;

    public bool DestroyAfterUse => destroyAfterUse;

#if UNITY_EDITOR
    protected override void OnValidate()
    {
        base.OnValidate();

        castTime = Mathf.Max(0f, castTime);
        cooldown = Mathf.Max(0f, cooldown);
        duration = Mathf.Max(0f, duration);
        maxCharges = Mathf.Max(1, maxCharges);
        rechargeTime = Mathf.Max(0f, rechargeTime);
    }
#endif
}
