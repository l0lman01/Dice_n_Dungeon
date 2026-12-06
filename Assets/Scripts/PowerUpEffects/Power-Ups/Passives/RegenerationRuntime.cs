
using UnityEngine;

public class RegenerationRuntime : MonoBehaviour
{
    private const float HealAmount = 0.5f;

    private CharacterHealth characterHealth;
    private EquippedEffect equippedEffect;
    private DiceEquipment diceEquipment;

    private float regenerationInterval;
    private float timer;

    private bool isActive;
    private bool timerIsRunning;
    private bool isHealing;

    public void Initialize(
        CharacterHealth health,
        EquippedEffect effect,
        float interval)

    {
        characterHealth = health;
        equippedEffect = effect;
        diceEquipment = GetComponent<DiceEquipment>();
        regenerationInterval = Mathf.Max(0.1f, interval);

        if (characterHealth == null || equippedEffect == null)
        {
            Debug.LogError("RegenerationRuntime: Missing references.", this);
            return;
        }

        isActive = true;

        characterHealth.OnHealthChanged += HandleHealthChanged;

        EvaluateHealth();

        Debug.Log(
            $"Regeneration started. Interval: {regenerationInterval}s"
        );
    }

    private void Update()
    {
        if (!isActive || !timerIsRunning)
            return;

        timer -= Time.deltaTime;

        if (timer <= 0f)
            PerformRegeneration();
    }

    private void HandleHealthChanged(float currentHealth, float maxHealth)
    {
        if (!isActive || isHealing)
            return;

        EvaluateHealth();
    }

    private void EvaluateHealth()
    {
        if (characterHealth == null)
            return;

        if (characterHealth.IsDead)
        {
            StopTimer();
            return;
        }

        if (characterHealth.CurrentHealth >= characterHealth.MaxHealth)
        {
            StopTimer();
            return;
        }

        if (equippedEffect == null || equippedEffect.IsHealingDepleted)
        {
            StopTimer();
            return;
        }

        if (!timerIsRunning)
            StartTimer();
    }

    private void StartTimer()
    {
        timer = regenerationInterval;
        timerIsRunning = true;
    }

    private void StopTimer()
    {
        timer = 0f;
        timerIsRunning = false;
    }

    private void PerformRegeneration()
    {
        if (characterHealth == null || equippedEffect == null)
        {
            StopTimer();
            return;
        }

        if (characterHealth.CurrentHealth >= characterHealth.MaxHealth)
        {
            StopTimer();
            return;
        }

        if (!equippedEffect.ConsumeHealing(HealAmount))
        {
            StopTimer();
            return;
        }

        float missingHealth =
            characterHealth.MaxHealth - characterHealth.CurrentHealth;

        float actualHealing = Mathf.Min(HealAmount, missingHealth);

        isHealing = true;
        characterHealth.RestoreHealth(0.5f);
        timer = regenerationInterval;
        actualHealing -= 0.5f;
        isHealing = false;

        Debug.Log(
            $"Regeneration: +{actualHealing} HP. " +
            $"Remaining reserve: {equippedEffect.HealingAmountRemaining}"
        );

        if (equippedEffect.IsHealingDepleted)
        {
            StopTimer();
            isActive = false;

            Debug.Log("Regeneration reserve depleted.");

            if (diceEquipment != null)
            {
                diceEquipment.RemoveEffect(equippedEffect);
            }
            else
            {
                Debug.LogError(
                    "RegenerationRuntime: DiceEquipment reference missing.",
                    this
                );
            }

            return;
        }

        EvaluateHealth();
    }

    public void Deactivate()
    {
        if (characterHealth != null)
            characterHealth.OnHealthChanged -= HandleHealthChanged;

        StopTimer();
        isActive = false;

        Debug.Log("Regeneration deactivated.");
    }

    private void OnDestroy()
    {
        if (characterHealth != null)
            characterHealth.OnHealthChanged -= HandleHealthChanged;
    }
}
