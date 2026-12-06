
using UnityEngine;

public class EffectContext
{
    public PlayerStats PlayerStats { get; }
    public CharacterHealth CharacterHealth { get; }
    public GameObject Owner { get; }

    public EquippedEffect EquippedEffect { get; private set; }

    public EffectContext(
        PlayerStats playerStats,
        CharacterHealth characterHealth,
        GameObject owner)
    {
        PlayerStats = playerStats;
        CharacterHealth = characterHealth;
        Owner = owner;
    }

    public void SetEquippedEffect(EquippedEffect equippedEffect)
    {
        EquippedEffect = equippedEffect;
    }
}
