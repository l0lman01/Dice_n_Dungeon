
using System;
using System.Collections.Generic;
using UnityEngine;

public class DiceEquipment : MonoBehaviour
{
    public const int FaceCount = 6;

    [Header("Equipment")]
    private EquippedEffect[] equippedEffects =
        new EquippedEffect[FaceCount];

    public event Action<int, EffectData> OnEquipmentChanged;

    public EquippedEffect[] EquippedEffects => equippedEffects;

    private void Update()
    {
        for (int i = 0; i < FaceCount; i++)
        {
            if (equippedEffects[i] != null)
                equippedEffects[i].Tick(Time.deltaTime);
        }
    }

    // --------------------------------------------------
    // EQUIPMENT
    // --------------------------------------------------

    public int EquipEffect(EffectData newEffect)
    {
        if (newEffect == null)
            return -1;

        // Vérifie si le pouvoir est déjà équipé.
        for (int i = 0; i < FaceCount; i++)
        {
            EquippedEffect existing = equippedEffects[i];

            if (existing == null || existing.Data != newEffect)
                continue;

            // Un passif déjà équipé gagne un niveau.
            if (newEffect.Type == EffectType.Passive)
            {
                if (existing.Upgrade())
                {
                    Debug.Log(
                        $"{newEffect.EffectName} upgraded to level {existing.Level}."
                    );

                    OnEquipmentChanged?.Invoke(i, existing.Data);
                }
                else
                {
                    Debug.Log(
                        $"{newEffect.EffectName} is already at maximum level."
                    );
                }
            }
            else
            {
                Debug.Log(
                    $"{newEffect.EffectName} is already equipped."
                );
            }

            return i;
        }

        List<int> freeSlots = new List<int>();

        for (int i = 0; i < FaceCount; i++)
        {
            if (equippedEffects[i] == null)
                freeSlots.Add(i);
        }

        int selectedSlot;

        if (freeSlots.Count > 0)
        {
            int randomIndex = UnityEngine.Random.Range(
                0,
                freeSlots.Count
            );

            selectedSlot = freeSlots[randomIndex];
        }
        else
        {
            selectedSlot = UnityEngine.Random.Range(
                0,
                FaceCount
            );
        }

        EffectData replacedEffect =
            equippedEffects[selectedSlot]?.Data;

        equippedEffects[selectedSlot] =
            new EquippedEffect(newEffect);

        OnEquipmentChanged?.Invoke(
            selectedSlot,
            newEffect
        );

        Debug.Log(
            $"Effect equipped: {newEffect.EffectName} " +
            $"on face {selectedSlot + 1}. " +
            $"Replaced: {(replacedEffect != null ? replacedEffect.EffectName : "None")}"

        );
        Debug.Log(
    $"[DiceEquipment] Sending event from {name} | ID: {GetEntityId()}",
    this
);

        return selectedSlot;
    }

    // --------------------------------------------------
    // REMOVE EFFECT
    // --------------------------------------------------

    public bool RemoveEffect(EquippedEffect effectToRemove)
    {
        if (effectToRemove == null)
            return false;

        for (int i = 0; i < FaceCount; i++)
        {
            if (equippedEffects[i] != effectToRemove)
                continue;

            EffectData removedData = equippedEffects[i].Data;

            equippedEffects[i] = null;

            OnEquipmentChanged?.Invoke(i, removedData);

            Debug.Log(
                $"Effect removed: {removedData.EffectName} " +
                $"from face {i + 1}."
            );

            return true;
        }

        return false;
    }

    // --------------------------------------------------
    // ACCESS
    // --------------------------------------------------

    public EquippedEffect GetEquippedEffect(int faceIndex)
    {
        if (!IsValidFaceIndex(faceIndex))
            return null;

        return equippedEffects[faceIndex];
    }

    public EffectData GetEffectOnFace(int faceIndex)
    {
        return GetEquippedEffect(faceIndex)?.Data;
    }

    public EffectData GetEffectOnFaceNumber(int faceNumber)
    {
        if (faceNumber < 1 || faceNumber > FaceCount)
            return null;

        return GetEffectOnFace(faceNumber - 1);
    }

    public bool IsFaceOccupied(int faceIndex)
    {
        return GetEquippedEffect(faceIndex) != null;
    }

    public bool HasFreeSlot()
    {
        for (int i = 0; i < FaceCount; i++)
        {
            if (equippedEffects[i] == null)
                return true;
        }

        return false;
    }

    private bool IsValidFaceIndex(int faceIndex)
    {
        return faceIndex >= 0 && faceIndex < FaceCount;
    }
}
