
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Base Stats")]
    [SerializeField] private float baseMoveSpeed = 5f;

    private readonly Dictionary<Object, float> speedModifiers = new();

    public float BaseMoveSpeed => baseMoveSpeed;

    public float MoveSpeed
    {
        get
        {
            float multiplier = 1f;

            foreach (float modifier in speedModifiers.Values)
                multiplier *= modifier;

            return Mathf.Max(0f, baseMoveSpeed * multiplier);
        }
    }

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
}
