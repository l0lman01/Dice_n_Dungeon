
using System;
using DiceNDungeon.Combat;
using UnityEngine;

public class CharacterHealth : MonoBehaviour, IDamageable, IResourceReceiver
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 5f;
    [SerializeField] private float startingHealth = 5f;

    [Header("Shield")]
    [SerializeField] private float maxShield = 3f;
    [SerializeField] private float startingShield = 3f;

    [Header("Debug")]
    [SerializeField] private bool debugAutoRestore;

    [Header("Death")]
    [SerializeField] private bool destroyOnDeath;
    [SerializeField] private float destroyDelay = 1f;

    [Header("Stats")]
    [SerializeField] private PlayerStats playerStats;

    private float currentHealth;
    private float currentShield;
    private bool isDead;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    public float CurrentShield => currentShield;
    public float MaxShield => maxShield;

    public bool IsDead => isDead;

    public bool DebugAutoRestore
    {
        get => debugAutoRestore;
        set => debugAutoRestore = value;
    }

    public event Action<float, float> OnHealthChanged;
    public event Action<float, float> OnShieldChanged;
    public event Action OnDeath;

    private void Awake()
    {
        maxHealth = Mathf.Max(0.5f, maxHealth);
        maxShield = Mathf.Max(0f, maxShield);

        currentHealth = Mathf.Clamp(
            startingHealth,
            0f,
            maxHealth
        );

        currentShield = Mathf.Clamp(
            startingShield,
            0f,
            maxShield
        );

        NotifyChanges();
    }

    // --------------------------------------------------
    // DAMAGE
    // --------------------------------------------------

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;

        float remainingDamage = damage;
        float blockChance = UnityEngine.Random.Range(0,100);

        // Les boucliers absorbent les dégâts en premier.
        if (currentShield > 0f)
        {
            //Hero's Luck
            print($"TEST: {blockChance} < {playerStats.BlockChance}");
            if(blockChance < playerStats.BlockChance)
            {
                print("BLOCKED");
            }
            float absorbedDamage = Mathf.Min(
                currentShield,
                remainingDamage
            );

            currentShield -= absorbedDamage;
            remainingDamage -= absorbedDamage;

            currentShield = Mathf.Max(0f, currentShield);

            OnShieldChanged?.Invoke(
                currentShield,
                maxShield
            );
        }

        // Les dégâts restants touchent les PV.
        if (remainingDamage > 0f)
        {
            currentHealth -= remainingDamage;
            currentHealth = Mathf.Max(0f, currentHealth);

            OnHealthChanged?.Invoke(
                currentHealth,
                maxHealth
            );
        }

        // Vérification de la mort.
        if (currentHealth <= 0f)
        {
            HandleDeath();
        }
    }

    // --------------------------------------------------
    // DEATH
    // --------------------------------------------------

    private void HandleDeath()
    {
        if (debugAutoRestore)
        {
            // Restaure uniquement les PV.
            currentHealth = maxHealth;

            OnHealthChanged?.Invoke(
                currentHealth,
                maxHealth
            );

            Debug.Log($"{name}: Health restored by Debug Mode.");

            return;
        }

        //Heroism Check
        /*float chance = UnityEngine.Random.Range(0, 100);
        print($"{playerStats.Resurection} > {chance} ");
        if(playerStats.Resurection > chance)
        {
            // Restaure uniquement les PV.
            currentHealth = 1.5f;

            OnHealthChanged?.Invoke(
                currentHealth,
                maxHealth
            );

            Debug.Log($"{name}: Health restored by Heroism.");

            return;
        }*/

        isDead = true;

        OnDeath?.Invoke();

        Debug.Log($"{name} died.");

        if (destroyOnDeath)
        {
            Destroy(gameObject, destroyDelay);
        }
    }

    // --------------------------------------------------
    // RESTORE
    // --------------------------------------------------

    public void RestoreHealth(float amount)
    {
        if (isDead || amount <= 0f)
            return;

        currentHealth = Mathf.Min(
            maxHealth,
            currentHealth + amount
        );

        OnHealthChanged?.Invoke(
            currentHealth,
            maxHealth
        );
    }

    public void RestoreShield(float amount)
    {
        if (isDead || amount <= 0f)
            return;

        currentShield = Mathf.Min(
            maxShield,
            currentShield + amount
        );

        OnShieldChanged?.Invoke(
            currentShield,
            maxShield
        );
    }

    // --------------------------------------------------
    // RESOURCE PICKUPS
    // --------------------------------------------------

    public bool TryReceiveResource(ResourceType type, int amount)
    {
        if (isDead || amount <= 0)
            return false;

        switch (type)
        {
            case ResourceType.Health:

                if (currentHealth >= maxHealth)
                    return false;

                RestoreHealth(amount);
                return true;

            case ResourceType.Shield:

                if (currentShield >= maxShield)
                    return false;

                RestoreShield(amount);
                return true;

            default:
                return false;
        }
    }

    private void NotifyChanges()
    {
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        OnShieldChanged?.Invoke(currentShield, maxShield);
    }
}
