using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Base Stats")]
    [SerializeField] private float baseMoveSpeed = 5f;
    [SerializeField] private float baseAttackDamage = 1f;

    private readonly Dictionary<Object, float> speedModifiers = new();
    private readonly Dictionary<Object, float> damageModifiers = new();

    public float BaseMoveSpeed => baseMoveSpeed;
    public float BaseAttackDamage => baseAttackDamage;

    public float MoveSpeed => CalculateModifiedStat(
        baseMoveSpeed,
        speedModifiers
    );

    public float AttackDamage => CalculateModifiedStat(
        baseAttackDamage,
        damageModifiers
    );

    private float CalculateModifiedStat(
        float baseValue,
        Dictionary<Object, float> modifiers)
    {
        float multiplier = 1f;

        foreach (float modifier in modifiers.Values)
            multiplier *= modifier;

        return Mathf.Max(0f, baseValue * multiplier);
    }

    // --------------------------------------------------
    // SPEED
    // --------------------------------------------------

    public void AddSpeedMultiplier(Object source, float multiplier)
    {
        if (source == null)
            return;

        speedModifiers[source] = Mathf.Max(0f, multiplier);
    }

    public void RemoveSpeedModifier(Object source)
    {
        if (source == null)
            return;

        speedModifiers.Remove(source);
    }

    public void SetBaseMoveSpeed(float value)
    {
        baseMoveSpeed = Mathf.Max(0f, value);
    }

    // --------------------------------------------------
    // DAMAGE
    // --------------------------------------------------

    public void AddDamageMultiplier(Object source, float multiplier)
    {
        if (source == null)
            return;

        damageModifiers[source] = Mathf.Max(0f, multiplier);
    }

    public void RemoveDamageModifier(Object source)
    {
        if (source == null)
            return;

        damageModifiers.Remove(source);
    }

    public void SetBaseAttackDamage(float value)
    {
        baseAttackDamage = Mathf.Max(0f, value);
    }
}