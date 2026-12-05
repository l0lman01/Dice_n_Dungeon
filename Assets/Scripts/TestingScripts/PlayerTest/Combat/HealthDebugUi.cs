
using UnityEngine;
using UnityEngine.UI;

public class HealthDebugUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CharacterHealth playerHealth;
    [SerializeField] private Toggle debugToggle;

    [Header("Colors")]
    [SerializeField] private Color enabledColor = Color.green;
    [SerializeField] private Color disabledColor = Color.red;

    private Graphic targetGraphic;

    private void Awake()
    {
        if (debugToggle != null)
            targetGraphic = debugToggle.targetGraphic;
    }

    private void OnEnable()
    {
        if (debugToggle == null || playerHealth == null)
            return;

        debugToggle.onValueChanged.AddListener(ToggleDebugMode);

        // Synchronise le Toggle avec l'état réel du Debug.
        debugToggle.SetIsOnWithoutNotify(
            playerHealth.DebugAutoRestore
        );

        UpdateVisuals(playerHealth.DebugAutoRestore);
    }

    private void OnDisable()
    {
        if (debugToggle != null)
            debugToggle.onValueChanged.RemoveListener(ToggleDebugMode);
    }

    private void ToggleDebugMode(bool isEnabled)
    {
        playerHealth.DebugAutoRestore = isEnabled;

        UpdateVisuals(isEnabled);
    }

    private void UpdateVisuals(bool isEnabled)
    {
        if (targetGraphic == null)
            return;

        targetGraphic.color = isEnabled
            ? enabledColor
            : disabledColor;
    }
}
