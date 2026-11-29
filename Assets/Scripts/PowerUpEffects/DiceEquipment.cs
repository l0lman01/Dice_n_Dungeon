
using System;
using System.Collections.Generic;
using UnityEngine;

public class DiceEquipment : MonoBehaviour
{
    public const int FaceCount = 6;

    [Header("Equipment")]
    [SerializeField]
    private EffectData[] equippedEffects =
        new EffectData[FaceCount];

    public event Action<int, EffectData> OnEquipmentChanged;

    public EffectData[] EquippedEffects => equippedEffects;

    private void Awake()
    {
        // Garantit l'existence de six emplacements.
        if (equippedEffects == null ||
            equippedEffects.Length != FaceCount)
        {
            Array.Resize(ref equippedEffects, FaceCount);
        }
    }

    // --------------------------------------------------
    // EQUIPMENT
    // --------------------------------------------------

    public int EquipEffect(EffectData newEffect)
    {
        if (newEffect == null)
            return -1;

        List<int> freeSlots = new List<int>();

        // Recherche des faces libres.
        for (int i = 0; i < FaceCount; i++)
        {
            if (equippedEffects[i] == null)
                freeSlots.Add(i);
        }

        int selectedSlot;

        if (freeSlots.Count > 0)
        {
            // Priorité aux emplacements libres.
            int randomIndex = UnityEngine.Random.Range(
                0,
                freeSlots.Count
            );

            selectedSlot = freeSlots[randomIndex];
        }
        else
        {
            // Toutes les faces sont occupées :
            // remplacement aléatoire.
            selectedSlot = UnityEngine.Random.Range(
                0,
                FaceCount
            );
        }

        EffectData replacedEffect = equippedEffects[selectedSlot];

        equippedEffects[selectedSlot] = newEffect;

        OnEquipmentChanged?.Invoke(
            selectedSlot,
            newEffect
        );

        Debug.Log(
            $"Effect equipped: {newEffect.EffectName} " +
            $"on face {selectedSlot + 1}. " +
            $"Replaced: {(replacedEffect != null ? replacedEffect.EffectName : "None")}"
        );

        return selectedSlot;
    }

    // --------------------------------------------------
    // ACCESS
    // --------------------------------------------------

    public EffectData GetEffectOnFace(int faceIndex)
    {
        if (!IsValidFaceIndex(faceIndex))
            return null;

        return equippedEffects[faceIndex];
    }

    public bool IsFaceOccupied(int faceIndex)
    {
        return GetEffectOnFace(faceIndex) != null;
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

    public EffectData GetEffectOnFaceNumber(int faceNumber)
    {
        if (faceNumber < 1 || faceNumber > FaceCount)
            return null;

        return equippedEffects[faceNumber - 1];
    }
}
