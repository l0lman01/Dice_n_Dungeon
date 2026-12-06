
using UnityEngine;
using UnityEngine.UI;

public class PowerUpSlotsUI : MonoBehaviour
{
    [System.Serializable]
    public class PowerUpSlot
    {
        public Image backgroundImage;
        public Sprite emptyBackground;
    }

    [Header("References")]
    [SerializeField] private DiceEquipment diceEquipment;

    [Header("Power-Up Slots")]
    [SerializeField] private PowerUpSlot[] slots = new PowerUpSlot[6];

    [Header("Alpha")]
    [SerializeField, Range(0, 255)]
    private int emptyAlpha = 100;

    [SerializeField, Range(0, 255)]
    private int equippedAlpha = 255;

    private void OnEnable()
    {
        Debug.Log("[PowerUpSlotsUI] OnEnable called.", this);

        if (diceEquipment == null)
        {
            Debug.LogError(
                "[PowerUpSlotsUI] DiceEquipment reference is missing!",
                this
            );
            return;
        }

        diceEquipment.OnEquipmentChanged += HandleEquipmentChanged;

        Debug.Log(
            $"[PowerUpSlotsUI] Subscribed to DiceEquipment on {diceEquipment.name}.",
            this
        );

        RefreshAllSlots();
    }

    private void OnDisable()
    {
        if (diceEquipment != null)
            diceEquipment.OnEquipmentChanged -= HandleEquipmentChanged;
    }

    private void HandleEquipmentChanged(int faceIndex, EffectData effect)
    {
        Debug.Log(
            $"[PowerUpSlotsUI] Event received! Face: {faceIndex + 1}, " +
            $"Effect: {(effect != null ? effect.EffectName : "NULL")}",
            this
        );

        RefreshSlot(faceIndex);
    }

    private void RefreshAllSlots()
    {
        Debug.Log("[PowerUpSlotsUI] Refreshing all slots.", this);

        for (int i = 0; i < slots.Length; i++)
            RefreshSlot(i);
    }

    private void RefreshSlot(int index)
    {
        if (diceEquipment == null)
            return;

        if (index < 0 || index >= slots.Length)
            return;

        PowerUpSlot slot = slots[index];

        if (slot == null || slot.backgroundImage == null)
        {
            Debug.LogWarning(
                $"[PowerUpSlotsUI] Slot {index + 1} has no Image reference.",
                this
            );
            return;
        }

        EffectData effect = diceEquipment.GetEffectOnFace(index);
        Image image = slot.backgroundImage;

        if (effect != null)
        {
            Debug.Log(
            $"[PowerUpSlotsUI] Subscribed to DiceEquipment: " +
            $"{diceEquipment.name} | ID: {diceEquipment.GetEntityId()}",
            this
            );
        }

        if (effect != null && effect.Icon != null)
        {
            image.sprite = effect.Icon;
            SetAlpha(image, equippedAlpha);
        }
        else
        {
            image.sprite = slot.emptyBackground;
            SetAlpha(image, emptyAlpha);
        }
    }

    private void SetAlpha(Image image, int alpha)
    {
        Color color = image.color;
        color.a = alpha / 255f;
        image.color = color;
    }
}
