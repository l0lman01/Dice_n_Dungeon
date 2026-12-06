using System;
using DiceNDungeon.Combat;
using UnityEngine;

/// <summary>
/// Adapter: exposes the teammate player's <see cref="CharacterHealth"/> as our <see cref="IHealthSource"/>, so the
/// game UI (HP bar, game over) works with that player prefab. Lives in Assembly-CSharp (no asmdef in this folder)
/// because CharacterHealth does; our asmdefs only see the interface. Add it next to CharacterHealth.
/// </summary>
[RequireComponent(typeof(CharacterHealth))]
public class CharacterHealthSource : MonoBehaviour, IHealthSource
{
    private CharacterHealth health;

    public float Current => Source.CurrentHealth;
    public float Max => Source.MaxHealth;
    public bool IsDead => Source.IsDead;

    public event Action Died;

    private CharacterHealth Source => health != null ? health : health = GetComponent<CharacterHealth>();

    private void OnEnable() => Source.OnDeath += RaiseDied;

    private void OnDisable()
    {
        if (health != null) health.OnDeath -= RaiseDied;
    }

    private void RaiseDied() => Died?.Invoke();
}
