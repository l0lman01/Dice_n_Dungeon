
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemySpawnManager : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    [SerializeField] private GameObject meleePrefab;
    [SerializeField] private GameObject rangedPrefab;
    [SerializeField] private GameObject specialPrefab;
    [SerializeField] private GameObject bossPrefab;

    [Header("Enemy Type Toggles")]
    [SerializeField] private Toggle meleeToggle;
    [SerializeField] private Toggle rangedToggle;
    [SerializeField] private Toggle specialToggle;
    [SerializeField] private Toggle bossToggle;

    [Header("Spawn Settings")]
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private int defaultSpawnAmount = 1;
    [SerializeField] private int minimumSpawnAmount = 1;
    [SerializeField] private int maximumSpawnAmount = 100;

    [Header("UI References")]
    [SerializeField] private TMP_InputField spawnAmountInput;
    [SerializeField] private Button increaseButton;
    [SerializeField] private Button decreaseButton;
    [SerializeField] private Button spawnButton;
    [SerializeField] private Button autoSpawnButton;

    [Header("Auto Spawn")]
    [SerializeField] private float autoSpawnInterval = 30f;
    [SerializeField] private Color autoSpawnActiveColor = Color.green;
    [SerializeField] private Color autoSpawnInactiveColor = Color.red;

    private Coroutine autoSpawnCoroutine;
    private bool isAutoSpawning;

    private int SpawnAmount
    {
        get
        {
            if (int.TryParse(spawnAmountInput.text, out int amount))
                return Mathf.Clamp(
                    amount,
                    minimumSpawnAmount,
                    maximumSpawnAmount
                );

            return defaultSpawnAmount;
        }
    }

    private void Awake()
    {
        // Configuration initiale de l'InputField
        spawnAmountInput.contentType =
            TMP_InputField.ContentType.IntegerNumber;

        spawnAmountInput.SetTextWithoutNotify(
            defaultSpawnAmount.ToString()
        );

        // Désactivation des options de saisie multiples
        ConfigureToggleGroup();

        // Couleur initiale du bouton Auto Spawn
        UpdateAutoSpawnButtonColor();
    }

    private void OnEnable()
    {
        increaseButton.onClick.AddListener(IncreaseSpawnAmount);
        decreaseButton.onClick.AddListener(DecreaseSpawnAmount);

        spawnButton.onClick.AddListener(SpawnEnemies);
        autoSpawnButton.onClick.AddListener(ToggleAutoSpawn);

        spawnAmountInput.onEndEdit.AddListener(ValidateSpawnAmount);
    }

    private void OnDisable()
    {
        increaseButton.onClick.RemoveListener(IncreaseSpawnAmount);
        decreaseButton.onClick.RemoveListener(DecreaseSpawnAmount);

        spawnButton.onClick.RemoveListener(SpawnEnemies);
        autoSpawnButton.onClick.RemoveListener(ToggleAutoSpawn);

        spawnAmountInput.onEndEdit.RemoveListener(ValidateSpawnAmount);

        StopAutoSpawn();
    }

    // --------------------------------------------------
    // TOGGLE CONFIGURATION
    // --------------------------------------------------

    private void ConfigureToggleGroup()
    {
        ToggleGroup group = meleeToggle.group;

        if (group == null)
        {
            Debug.LogWarning(
                "EnemySpawnManager: No ToggleGroup assigned."
            );
            return;
        }

        // Tous les Toggles utilisent le même groupe.
        meleeToggle.group = group;
        rangedToggle.group = group;
        specialToggle.group = group;
        bossToggle.group = group;

        group.allowSwitchOff = false;

        // Sélection initiale si aucun type n'est sélectionné.
        if (!HasSelectedEnemyType())
            meleeToggle.isOn = true;
    }

    private bool HasSelectedEnemyType()
    {
        return meleeToggle.isOn ||
               rangedToggle.isOn ||
               specialToggle.isOn ||
               bossToggle.isOn;
    }

    // --------------------------------------------------
    // SPAWN AMOUNT
    // --------------------------------------------------

    private void IncreaseSpawnAmount()
    {
        SetSpawnAmount(SpawnAmount + 1);
    }

    private void DecreaseSpawnAmount()
    {
        SetSpawnAmount(SpawnAmount - 1);
    }

    private void ValidateSpawnAmount(string input)
    {
        if (!int.TryParse(input, out int amount))
            amount = defaultSpawnAmount;

        SetSpawnAmount(amount);
    }

    private void SetSpawnAmount(int amount)
    {
        amount = Mathf.Clamp(
            amount,
            minimumSpawnAmount,
            maximumSpawnAmount
        );

        spawnAmountInput.SetTextWithoutNotify(amount.ToString());
    }

    // --------------------------------------------------
    // ENEMY TYPE
    // --------------------------------------------------

    private GameObject GetSelectedEnemyPrefab()
    {
        if (meleeToggle.isOn)
            return meleePrefab;

        if (rangedToggle.isOn)
            return rangedPrefab;

        if (specialToggle.isOn)
            return specialPrefab;

        if (bossToggle.isOn)
            return bossPrefab;

        return null;
    }

    // --------------------------------------------------
    // SPAWNING
    // --------------------------------------------------

    private void SpawnEnemies()
    {
        GameObject selectedPrefab = GetSelectedEnemyPrefab();

        if (selectedPrefab == null)
        {
            Debug.LogWarning(
                "EnemySpawnManager: No enemy prefab selected or assigned."
            );
            return;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning(
                "EnemySpawnManager: No spawn points assigned."
            );
            return;
        }

        int amount = SpawnAmount;

        for (int i = 0; i < amount; i++)
        {
            SpawnSingleEnemy(selectedPrefab);
        }
    }

    private void SpawnSingleEnemy(GameObject enemyPrefab)
    {
        // Choix aléatoire d'un point de spawn.
        int randomIndex = Random.Range(0, spawnPoints.Length);

        Transform spawnPoint = spawnPoints[randomIndex];

        if (spawnPoint == null)
            return;

        Instantiate(
            enemyPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );
    }

    // --------------------------------------------------
    // AUTO SPAWN
    // --------------------------------------------------

    private void ToggleAutoSpawn()
    {
        if (isAutoSpawning)
        {
            StopAutoSpawn();
        }
        else
        {
            StartAutoSpawn();
        }
    }

    private void StartAutoSpawn()
    {
        isAutoSpawning = true;

        autoSpawnCoroutine = StartCoroutine(AutoSpawnRoutine());

        UpdateAutoSpawnButtonColor();
    }

    private void StopAutoSpawn()
    {
        isAutoSpawning = false;

        if (autoSpawnCoroutine != null)
        {
            StopCoroutine(autoSpawnCoroutine);
            autoSpawnCoroutine = null;
        }

        UpdateAutoSpawnButtonColor();
    }

    private IEnumerator AutoSpawnRoutine()
    {
        while (isAutoSpawning)
        {
            yield return new WaitForSeconds(autoSpawnInterval);

            if (isAutoSpawning)
                SpawnEnemies();
        }
    }

    private void UpdateAutoSpawnButtonColor()
    {
        if (autoSpawnButton == null)
            return;

        Image buttonImage =
            autoSpawnButton.GetComponent<Image>();

        if (buttonImage == null)
            return;

        buttonImage.color = isAutoSpawning
            ? autoSpawnActiveColor
            : autoSpawnInactiveColor;
    }
}
