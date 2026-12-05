
using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CharacterHealth characterHealth;

    [Header("Heart Icons")]
    [SerializeField] private Image[] heartIcons;
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite halfHeart;
    [SerializeField] private Sprite emptyHeart;

    [Header("Shield Icons")]
    [SerializeField] private Image[] shieldIcons;
    [SerializeField] private Sprite fullShield;
    [SerializeField] private Sprite halfShield;
    [SerializeField] private Sprite emptyShield;

    private void OnEnable()
    {
        if (characterHealth == null)
            return;

        characterHealth.OnHealthChanged += UpdateHealth;
        characterHealth.OnShieldChanged += UpdateShield;

        UpdateHealth(
            characterHealth.CurrentHealth,
            characterHealth.MaxHealth
        );

        UpdateShield(
            characterHealth.CurrentShield,
            characterHealth.MaxShield
        );
    }

    private void OnDisable()
    {
        if (characterHealth == null)
            return;

        characterHealth.OnHealthChanged -= UpdateHealth;
        characterHealth.OnShieldChanged -= UpdateShield;
    }

    private void UpdateHealth(float current, float maximum)
    {
        UpdateIcons(
            heartIcons,
            current,
            maximum,
            fullHeart,
            halfHeart,
            emptyHeart
        );
    }

    private void UpdateShield(float current, float maximum)
    {
        UpdateIcons(
            shieldIcons,
            current,
            maximum,
            fullShield,
            halfShield,
            emptyShield
        );
    }

    private void UpdateIcons(
        Image[] icons,
        float current,
        float maximum,
        Sprite full,
        Sprite half,
        Sprite empty)
    {
        if (icons == null)
            return;

        for (int i = 0; i < icons.Length; i++)
        {
            if (icons[i] == null)
                continue;

            float remaining = current - i;

            if (i >= maximum)
            {
                icons[i].enabled = false;
                continue;
            }

            icons[i].enabled = true;

            if (remaining >= 1f)
            {
                icons[i].sprite = full;
            }
            else if (remaining >= 0.5f)
            {
                icons[i].sprite = half;
            }
            else
            {
                icons[i].sprite = empty;
            }
        }
    }
}
