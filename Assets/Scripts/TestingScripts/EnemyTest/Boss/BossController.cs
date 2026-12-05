
using System;
using UnityEngine;

public enum BossPhase
{
    Inactive,
    PhaseOne,
    PhaseTwo,
    Defeated
}

public class BossController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CharacterHealth characterHealth;
    [SerializeField] private BossMovement bossMovement;
    [SerializeField] private BossHandController handController;
    [SerializeField] private OrbitCameraController cameraController;

    [Header("Phase Settings")]
    [SerializeField, Range(0f, 1f)]
    private float phaseTwoHealthThreshold = 0.5f;

    [Header("Debug")]
    [SerializeField] private bool debugStartFightOnPlay = true;

    public BossPhase CurrentPhase { get; private set; }

    public event Action<BossPhase> OnPhaseChanged;
    public event Action OnBossDefeated;

    private void Awake()
    {
        if (characterHealth == null)
            characterHealth = GetComponent<CharacterHealth>();

        if (characterHealth == null)
        {
            Debug.LogError(
                $"{name}: CharacterHealth component is missing."
            );
        }

        CurrentPhase = BossPhase.Inactive;
    }

    private void OnEnable()
    {
        if (characterHealth == null)
            return;

        characterHealth.OnHealthChanged += HandleHealthChanged;
        characterHealth.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        if (characterHealth == null)
            return;

        characterHealth.OnHealthChanged -= HandleHealthChanged;
        characterHealth.OnDeath -= HandleDeath;
    }
    private void Start()
    {
        if (debugStartFightOnPlay)
        {
            StartFight();
        }
    }

    public void StartFight()
    {
        if (CurrentPhase != BossPhase.Inactive)
            return;

        if (characterHealth == null || characterHealth.IsDead)
            return;

        SetPhase(BossPhase.PhaseOne);

        bossMovement?.Activate();
        handController?.StartAttacks();

        cameraController?.EnableBossFocus();
    }

    private void EnterPhaseTwo()
    {
        handController?.StopAttacks();

        SetPhase(BossPhase.PhaseTwo);
        bossMovement?.EnterPhaseTwo();

        Debug.Log($"{name}: Phase 2 started!");
    }

    private void HandleHealthChanged(float currentHealth, float maxHealth)
    {
        if (CurrentPhase != BossPhase.PhaseOne)
            return;

        float healthPercentage = currentHealth / maxHealth;

        if (healthPercentage <= phaseTwoHealthThreshold)
        {
            EnterPhaseTwo();
        }
    }

    private void HandleDeath()
    {
        SetPhase(BossPhase.Defeated);

        bossMovement?.StopMovement();
        handController?.StopAttacks();

        cameraController?.DisableBossFocus();

        OnBossDefeated?.Invoke();
    }

    private void SetPhase(BossPhase newPhase)
    {
        if (CurrentPhase == newPhase)
            return;

        CurrentPhase = newPhase;
        OnPhaseChanged?.Invoke(newPhase);
    }
}
