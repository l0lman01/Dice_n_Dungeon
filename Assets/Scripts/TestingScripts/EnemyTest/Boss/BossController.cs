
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
    [SerializeField] private BossSummonController summonController;
    [SerializeField] private OrbitCameraController cameraController;

    [Header("Phase Settings")]
    [SerializeField, Range(0f, 1f)]
    private float phaseTwoHealthThreshold = 0.5f;

    [Header("Debug")]
    [SerializeField] private bool debugStartFightOnPlay = true;

    public BossPhase CurrentPhase { get; private set; }

    public event Action<BossPhase> OnPhaseChanged;
    public event Action OnBossDefeated;

    private bool phaseTwoUsed;

    private void Awake()
    {
        if (characterHealth == null)
            characterHealth = GetComponent<CharacterHealth>();

        if (bossMovement == null)
            bossMovement = GetComponent<BossMovement>();

        if (handController == null)
            handController = GetComponent<BossHandController>();

        if (summonController == null)
            summonController = GetComponent<BossSummonController>();

        CurrentPhase = BossPhase.Inactive;
    }

    private void OnEnable()
    {
        if (characterHealth != null)
        {
            characterHealth.OnHealthChanged += HandleHealthChanged;
            characterHealth.OnDeath += HandleDeath;
        }

        if (bossMovement != null)
        {
            bossMovement.OnAscensionComplete += HandleAscensionComplete;
            bossMovement.OnDescentComplete += HandleDescentComplete;
        }

        if (summonController != null)
            summonController.OnAllSummonsDefeated += HandleAllSummonsDefeated;
    }

    private void OnDisable()
    {
        if (characterHealth != null)
        {
            characterHealth.OnHealthChanged -= HandleHealthChanged;
            characterHealth.OnDeath -= HandleDeath;
        }

        if (bossMovement != null)
        {
            bossMovement.OnAscensionComplete -= HandleAscensionComplete;
            bossMovement.OnDescentComplete -= HandleDescentComplete;
        }

        if (summonController != null)
            summonController.OnAllSummonsDefeated -= HandleAllSummonsDefeated;
    }

    private void Start()
    {
        if (debugStartFightOnPlay)
            StartFight();
    }

    // --------------------------------------------------
    // FIGHT
    // --------------------------------------------------

    public void StartFight()
    {
        if (CurrentPhase != BossPhase.Inactive)
            return;

        if (characterHealth == null || characterHealth.IsDead)
            return;

        SetPhase(BossPhase.PhaseOne);

        characterHealth.SetInvulnerable(false);

        bossMovement?.Activate();
        handController?.StartAttacks();

        cameraController?.EnableBossFocus();
    }

    // --------------------------------------------------
    // PHASE 2 - INVOCATION
    // --------------------------------------------------

    private void EnterPhaseTwo()
    {
        if (CurrentPhase != BossPhase.PhaseOne || phaseTwoUsed)
            return;

        if (bossMovement == null || summonController == null)
        {
            Debug.LogError(
                $"{name}: BossMovement or BossSummonController is missing.",
                this
            );

            return;
        }

        // L'invocation ne pourra plus jamais être relancée.
        phaseTwoUsed = true;

        cameraController?.DisableBossFocus();

        characterHealth.SetInvulnerable(true);

        handController?.StopAttacks();

        SetPhase(BossPhase.PhaseTwo);

        bossMovement.BeginInvocation();

        Debug.Log($"{name}: Phase 2 started!");
    }

    private void HandleAscensionComplete()
    {
        if (CurrentPhase != BossPhase.PhaseTwo)
            return;

        Debug.Log($"{name}: Ascension complete. Starting summoning.");

        summonController.BeginSummoning();
    }

    private void HandleAllSummonsDefeated()
    {
        Debug.Log(
            $"{name}: HandleAllSummonsDefeated called. Current phase: {CurrentPhase}",
            this
        );

        if (CurrentPhase != BossPhase.PhaseTwo)
            return;

        Debug.Log($"{name}: All summons defeated. Beginning descent.");

        bossMovement.BeginDescent();
    }

    private void HandleDescentComplete()
    {
        if (CurrentPhase != BossPhase.PhaseTwo)
            return;

        Debug.Log($"{name}:wwDescent complete. Returning to Phase 1.");

        characterHealth.SetInvulnerable(false);

        SetPhase(BossPhase.PhaseOne);

        handController?.StartAttacks();

        cameraController?.EnableBossFocus();
    }

    // --------------------------------------------------
    // HEALTH
    // --------------------------------------------------

    private void HandleHealthChanged(float currentHealth, float maxHealth)
    {
        if (CurrentPhase != BossPhase.PhaseOne || phaseTwoUsed)
            return;

        float healthPercentage = currentHealth / maxHealth;

        if (healthPercentage <= phaseTwoHealthThreshold)
            EnterPhaseTwo();
    }

    // --------------------------------------------------
    // DEATH
    // --------------------------------------------------

    private void HandleDeath()
    {
        SetPhase(BossPhase.Defeated);

        characterHealth.SetInvulnerable(false);

        bossMovement?.StopMovement();
        handController?.StopAttacks();

        cameraController?.DisableBossFocus();

        OnBossDefeated?.Invoke();
    }

    // --------------------------------------------------
    // PHASE MANAGEMENT
    // --------------------------------------------------

    private void SetPhase(BossPhase newPhase)
    {
        if (CurrentPhase == newPhase)
            return;

        CurrentPhase = newPhase;
        OnPhaseChanged?.Invoke(newPhase);
    }
}
