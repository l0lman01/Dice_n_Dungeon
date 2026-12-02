using DiceNDungeon.Inputs;
using NUnit.Framework;
using UnityEngine.InputSystem;

namespace DiceNDungeon.Tests
{
    /// <summary>Gamepad paths only: their display names don't depend on the machine's keyboard layout.</summary>
    public class InputBindingTextTests
    {
        [Test]
        public void Primary_ReturnsOnlyTheFirstBindingOfTheScheme()
        {
            var action = new InputAction("Roll");
            action.AddBinding("<Gamepad>/buttonEast", groups: InputBindingText.Gamepad);
            action.AddBinding("<Gamepad>/buttonSouth", groups: InputBindingText.Gamepad);

            Assert.AreEqual("B", InputBindingText.PrimaryOf(action, InputBindingText.Gamepad));
        }

        [Test]
        public void Primary_SkipsBindingsOfOtherSchemes()
        {
            var action = new InputAction("Roll");
            action.AddBinding("<Keyboard>/space", groups: InputBindingText.KeyboardMouse);
            action.AddBinding("<Gamepad>/buttonEast", groups: InputBindingText.Gamepad);

            Assert.AreEqual("B", InputBindingText.PrimaryOf(action, InputBindingText.Gamepad));
        }

        [Test]
        public void Primary_ShowsAWholeCompositeAsOneEntry()
        {
            var action = new InputAction("Move");
            action.AddCompositeBinding("2DVector")
                .With("Up", "<Gamepad>/dpad/up", InputBindingText.Gamepad)
                .With("Down", "<Gamepad>/dpad/down", InputBindingText.Gamepad)
                .With("Left", "<Gamepad>/dpad/left", InputBindingText.Gamepad)
                .With("Right", "<Gamepad>/dpad/right", InputBindingText.Gamepad);
            action.AddBinding("<Gamepad>/leftStick", groups: InputBindingText.Gamepad);

            string text = InputBindingText.PrimaryOf(action, InputBindingText.Gamepad);
            Assert.AreEqual(action.GetBindingDisplayString(0), text); // the composite (index 0), not the stick
            StringAssert.Contains("/", text);                          // "D-Pad Up/D-Pad Down/..."
        }

        [Test]
        public void Primary_KeepsOnlyTheFirstKeyOfEachCompositePart()
        {
            // Like the project's WASD composite, which also puts the arrow keys on the same parts.
            var action = new InputAction("Move");
            action.AddCompositeBinding("2DVector")
                .With("Up", "<Gamepad>/dpad/up", InputBindingText.Gamepad)
                .With("Up", "<Gamepad>/buttonNorth", InputBindingText.Gamepad)
                .With("Down", "<Gamepad>/dpad/down", InputBindingText.Gamepad)
                .With("Down", "<Gamepad>/buttonSouth", InputBindingText.Gamepad);

            var primaryOnly = new InputAction("Move");
            primaryOnly.AddCompositeBinding("2DVector")
                .With("Up", "<Gamepad>/dpad/up", InputBindingText.Gamepad)
                .With("Down", "<Gamepad>/dpad/down", InputBindingText.Gamepad);

            string text = InputBindingText.PrimaryOf(action, InputBindingText.Gamepad);
            Assert.AreEqual(primaryOnly.GetBindingDisplayString(0), text);
            StringAssert.DoesNotContain("|", text); // "|" is how Unity joins several keys on one part
        }

        [Test]
        public void Primary_ReturnsNullWhenTheSchemeHasNoBinding()
        {
            var action = new InputAction("Look");
            action.AddBinding("<Pointer>/delta", groups: InputBindingText.KeyboardMouse);

            Assert.IsNull(InputBindingText.PrimaryOf(action, InputBindingText.Gamepad));
        }
    }
}
