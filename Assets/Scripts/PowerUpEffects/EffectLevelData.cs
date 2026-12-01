
using System;
using UnityEngine;

[Serializable]
public class EffectLevelData
{
    [Min(0f)]
    [SerializeField] private float value;

    public float Value => value;
}
