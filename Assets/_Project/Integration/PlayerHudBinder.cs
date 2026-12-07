using System.Reflection;
using DiceNDungeon.Player;
using UnityEngine;

/// <summary>
/// Adapter on the teammate HUD canvas (hearts, shields, power-up slots, active face): their UI scripts take the player
/// from inspector fields, but in a generated level the player spawns with the start room. This finds the player
/// (PlayerLookup), fills those fields and only then enables the scripts (they subscribe in OnEnable).
/// Lives in Assembly-CSharp (no asmdef in this folder) because the teammate scripts do.
/// </summary>
public class PlayerHudBinder : MonoBehaviour
{
    [Tooltip("Hearts and shields (kept disabled in the prefab until the player is found).")]
    [SerializeField] private HealthUI healthUI; // reads CharacterHealth

    [Tooltip("Power-up slots (kept disabled in the prefab until the player is found).")]
    [SerializeField] private PowerUpSlotsUI powerUpSlots; // reads DiceEquipment

    [Tooltip("Active face text (kept disabled in the prefab until the player is found).")]
    [SerializeField] private ActiveFaceUI activeFace; // reads DiceFaceDetector

    private const float LookupInterval = 0.5f; // s
    private float nextLookup;
    private bool bound;

    private void Update()
    {
        if (bound || Time.unscaledTime < nextLookup) return;
        nextLookup = Time.unscaledTime + LookupInterval;
        GameObject player = PlayerLookup.Find();
        if (player == null) return;

        Bind(healthUI, "characterHealth", player.GetComponent<CharacterHealth>());
        Bind(powerUpSlots, "diceEquipment", player.GetComponent<DiceEquipment>());
        Bind(activeFace, "faceDetector", player.GetComponent<DiceFaceDetector>());
        bound = true;
    }

    private static void Bind(Behaviour ui, string field, Component source)
    {
        if (ui == null || source == null) return;
        FieldInfo info = ui.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        if (info == null)
        {
            Debug.LogWarning($"PlayerHudBinder: {ui.GetType().Name} has no field '{field}'.", ui);
            return;
        }
        ui.enabled = false;
        info.SetValue(ui, source);
        ui.enabled = true; // OnEnable subscribes to the player's events and draws the current state
    }
}
