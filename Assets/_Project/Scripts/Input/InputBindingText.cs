using System;
using System.Collections.Generic;
using UnityEngine.InputSystem;

namespace DiceNDungeon.Inputs
{
    /// <summary>
    /// Human-readable key names for UI (controls screen, prompts). Uses the player's keyboard layout,
    /// so an AZERTY player sees "Z/Q/S/D" where a QWERTY player sees "W/A/S/D".
    /// </summary>
    public static class InputBindingText
    {
        public const string KeyboardMouse = "Keyboard&Mouse";
        public const string Gamepad = "Gamepad";

        /// <summary>Primary binding of a project-wide action ("Map/Action") for a control scheme, or null.</summary>
        public static string Primary(string actionPath, string controlScheme)
        {
            InputAction action = InputSystem.actions != null
                ? InputSystem.actions.FindAction(actionPath, throwIfNotFound: false)
                : null;
            return action != null ? PrimaryOf(action, controlScheme) : null;
        }

        /// <summary>
        /// Display string of the FIRST binding (or composite, e.g. WASD) in that control scheme, or null.
        /// Only the first one: an action bound to both WASD and the arrows shows "W/A/S/D", not both.
        /// Not an overload of <see cref="Primary"/> on purpose: callers of the string version (UI)
        /// would otherwise need a reference to the Input System assembly just to resolve the overload.
        /// </summary>
        public static string PrimaryOf(InputAction action, string controlScheme)
        {
            var bindings = action.bindings;
            for (int i = 0; i < bindings.Count; i++)
            {
                InputBinding binding = bindings[i];
                if (binding.isPartOfComposite) continue;

                if (binding.isComposite)
                {
                    string composite = CompositeText(action, i, controlScheme);
                    if (composite != null) return composite;
                }
                else if (IsInScheme(binding, controlScheme))
                {
                    return action.GetBindingDisplayString(i);
                }
            }
            return null;
        }

        /// <summary>
        /// "W/A/S/D" for the composite at compositeIndex, keeping only the first key of each part (up, down...)
        /// in the scheme. The kept parts go into a temporary copy of the composite so Unity formats it
        /// (part order Up/Left/Down/Right comes from the composite type, not from the binding order).
        /// A composite belongs to a scheme through its parts (the composite binding itself has no group).
        /// </summary>
        private static string CompositeText(InputAction action, int compositeIndex, string controlScheme)
        {
            var bindings = action.bindings;
            var copy = new InputAction(action.name);
            var composite = copy.AddCompositeBinding(bindings[compositeIndex].path);
            var seenParts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = compositeIndex + 1; i < bindings.Count && bindings[i].isPartOfComposite; i++)
            {
                InputBinding part = bindings[i];
                if (IsInScheme(part, controlScheme) && seenParts.Add(part.name))
                {
                    composite.With(part.name, part.effectivePath, part.groups);
                }
            }
            return seenParts.Count > 0 ? copy.GetBindingDisplayString(0) : null;
        }

        private static bool IsInScheme(InputBinding binding, string controlScheme)
        {
            if (string.IsNullOrEmpty(binding.groups)) return false;
            foreach (string group in binding.groups.Split(InputBinding.Separator))
            {
                if (string.Equals(group, controlScheme, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }
    }
}
