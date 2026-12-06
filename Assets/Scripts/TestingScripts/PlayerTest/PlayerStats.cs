using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Base Stats")]
    [SerializeField] private float baseMoveSpeed = 5f;
    [SerializeField] private float baseAttackDamage = 1f;
    [SerializeField] private float baseAttackSpeed = 1.5f;
    [SerializeField] private int baseHealthRegenerationTimer = 30;
    [SerializeField] private float baseResurectionChance = 0f;
    [SerializeField] private float baseBlockChance = 0f;

    private readonly Dictionary<Object, float> speedModifiers = new();
    private readonly Dictionary<Object, float> damageModifiers = new();
    private readonly Dictionary<Object, float> attackSpeedModifiers = new();
    private readonly Dictionary<Object, float> healthRegenerationTimerModifiers = new();
    private readonly Dictionary<Object, float> resurectionChanceModifiers = new();
    private readonly Dictionary<Object, float> blockChanceModifiers = new();

    public float BaseMoveSpeed => baseMoveSpeed;
    public float BaseAttackDamage => baseAttackDamage;
    public float BaseAttackSpeed => baseAttackSpeed;
    public int BaseHealthRegenerationTimerModifiers => baseHealthRegenerationTimer;
    public float BaseResurectionChanceModifiers => baseResurectionChance;
    public float BaseBlockChanceModifiers => baseBlockChance;

    public float MoveSpeed => CalculateModifiedStat(
        baseMoveSpeed,
        speedModifiers
    );

    public float AttackDamage => CalculateModifiedStat(
        baseAttackDamage,
        damageModifiers
    );

    public float AttackSpeed => CalculateModifiedStat(
        baseAttackSpeed,
        attackSpeedModifiers
    );
    public float HealthRegenerationTimer => CalculateModifiedStat(
        baseHealthRegenerationTimer,
        healthRegenerationTimerModifiers
    );

    public float Resurection => CalculateModifiedStat(
        baseResurectionChance,
        resurectionChanceModifiers
    );

    public float BlockChance => CalculateModifiedStat(
        baseBlockChance,
        blockChanceModifiers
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
    // REGENERATION
    // --------------------------------------------------
    public void AddHealthRegenTimer(Object source, int time)
    {
        if (source == null)
            return;

        healthRegenerationTimerModifiers[source] = Mathf.Max(0f, time);
    }

    public void RemoveHealthRegenTimer(Object source)
    {
        if (source == null)
            return;

        healthRegenerationTimerModifiers.Remove(source);
    }

    public void SetBaseHealthRegenTimer(float value)
    {
        baseHealthRegenerationTimer = (int)Mathf.Max(0f, (float)value);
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

    // --------------------------------------------------
    // ATTACK SPEED
    // --------------------------------------------------

    public void AddAttackSpeedMultiplier(Object source, float multiplier)
    {
        if (source == null)
            return;

        attackSpeedModifiers[source] = Mathf.Max(0f, multiplier);
    }

    public void RemoveAttackSpeedModifier(Object source)
    {
        if (source == null)
            return;

        attackSpeedModifiers.Remove(source);
    }

    public void SetBaseAttackSpeed(float value)
    {
        baseAttackSpeed = Mathf.Max(0f, value);
    }

    // --------------------------------------------------
    // HEROISM (AUTO RESURECTION)
    // --------------------------------------------------

    public void AddHeroismModifier(Object source, float multiplier)
    {
        if (source == null)
            return;

        resurectionChanceModifiers[source] = Mathf.Max(0f, multiplier);
    }

    public void RemoveHeroismModifier(Object source)
    {
        if (source == null)
            return;

        resurectionChanceModifiers.Remove(source);
    }

    public void SetHeroismChance(float value)
    {
        baseResurectionChance = Mathf.Max(0f, value);
    }

    // --------------------------------------------------
    // HERO'S LUCK (BLOCK CHANCE)
    // --------------------------------------------------

    public void AddHerosLuckModifier(Object source, float multiplier)
    {
        if (source == null)
            return;

        blockChanceModifiers[source] = Mathf.Max(0f, multiplier);
    }

    public void RemoveHerosLuckModifier(Object source)
    {
        if (source == null)
            return;

        blockChanceModifiers.Remove(source);
    }

    public void SetHerosLuckChance(float value)
    {
        baseBlockChance = Mathf.Max(0f, value);
    }
}