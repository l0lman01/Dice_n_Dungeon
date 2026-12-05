
using UnityEngine;

[System.Serializable]
public class EquippedEffect
{
    public EffectData Data { get; private set; }

    public int Level { get; private set; }

    public int CurrentCharges { get; private set; }

    public float CooldownEndTime { get; private set; }

    private float rechargeTimer;

    public bool IsOnCooldown =>
        Time.time < CooldownEndTime;

    public float CooldownRemaining =>
        Mathf.Max(0f, CooldownEndTime - Time.time);

    public EquippedEffect(EffectData data)
    {
        Data = data;
        Level = 1;

        if (data is ActiveEffectData activeData)
            CurrentCharges = activeData.MaxCharges;
    }

    public bool Upgrade()
    {
        if (Data is not PassiveEffectData)
            return false;

        if (Level >= 3)
            return false;

        Level++;
        return true;
    }

    public bool ConsumeCharge()
    {
        if (Data is not ActiveEffectData activeData)
            return false;

        if (CurrentCharges <= 0 || IsOnCooldown)
            return false;

        CurrentCharges--;

        CooldownEndTime = Time.time + activeData.Cooldown;

        if (CurrentCharges < activeData.MaxCharges)
            rechargeTimer = activeData.RechargeTime;

        return true;
    }

    public void Tick(float deltaTime)
    {
        if (Data is not ActiveEffectData activeData)
            return;

        if (CurrentCharges >= activeData.MaxCharges)
            return;

        if (activeData.RechargeTime <= 0f)
        {
            CurrentCharges = activeData.MaxCharges;
            return;
        }

        rechargeTimer -= deltaTime;

        if (rechargeTimer > 0f)
            return;

        CurrentCharges++;

        if (CurrentCharges < activeData.MaxCharges)
            rechargeTimer = activeData.RechargeTime;
    }
}
