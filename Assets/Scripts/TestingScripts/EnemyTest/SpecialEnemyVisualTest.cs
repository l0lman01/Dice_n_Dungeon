
using UnityEngine;
using UnityEngine.InputSystem;

public class SpecialEnemyVisualTest : MonoBehaviour
{
    [SerializeField] private SpecialEnemyVisuals visuals;

    private void Update()
    {
        if (Keyboard.current == null || visuals == null)
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            visuals.SetFlying();

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            visuals.SetPreparingDash();

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
            visuals.SetDashing();

        if (Keyboard.current.digit4Key.wasPressedThisFrame)
            visuals.SetRetreating();
    }
}
