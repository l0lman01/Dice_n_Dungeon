using System;
using DiceNDungeon.Inputs;
using UnityEngine.UIElements;

namespace DiceNDungeon.UI
{
    /// <summary>
    /// Logic for ControlsPanel.uxml (plain C#, reused by the main menu and the pause menu).
    /// Key names are read from the input actions each time the panel opens, in the player's keyboard
    /// layout, so the screen stays right if a binding changes.
    /// </summary>
    public class ControlsPanel : OverlayPanel
    {
        /// <summary>One line of the table. Override replaces an unreadable name (mouse delta shows "Delta").</summary>
        private readonly struct Row
        {
            public readonly string Label;
            public readonly string ActionPath;
            public readonly string KeyboardOverride;

            public Row(string label, string actionPath, string keyboardOverride = null)
            {
                Label = label;
                ActionPath = actionPath;
                KeyboardOverride = keyboardOverride;
            }
        }

        private static readonly Row[] Rows =
        {
            new Row("Move", "Player/Move"),
            new Row("Turn camera", "Player/Look", keyboardOverride: "Mouse"),
            new Row("Roll (dodge)", "Player/Roll"),
            new Row("Use ability", "Player/Attack"),
            new Row("Map", "Menu/Map"),
            new Row("Pause", "Menu/Pause"),
        };

        private const string MissingKey = "-";

        private readonly VisualElement rows;
        private readonly Button backButton;

        /// <param name="root">The instanced ControlsPanel template.</param>
        /// <param name="onClosed">Called after Back (e.g. to show the previous menu again).</param>
        public ControlsPanel(VisualElement root, Action onClosed) : base(root, "controlsBackButton", onClosed)
        {
            rows = root.Q("controlsRows");
            backButton = root.Q<Button>("controlsBackButton");
        }

        protected override void OnOpening()
        {
            rows.Clear();
            foreach (Row row in Rows)
            {
                var line = new VisualElement();
                line.AddToClassList("controls__row");
                line.Add(Cell(row.Label, "controls__cell--action"));
                line.Add(KeyCell(row.KeyboardOverride ?? InputBindingText.Primary(row.ActionPath, InputBindingText.KeyboardMouse)));
                line.Add(KeyCell(InputBindingText.Primary(row.ActionPath, InputBindingText.Gamepad)));
                rows.Add(line);
            }
        }

        protected override Focusable FocusTarget() => backButton;

        private static Label Cell(string text, string modifier = null)
        {
            var label = new Label(text);
            label.AddToClassList("controls__cell");
            if (modifier != null) label.AddToClassList(modifier);
            return label;
        }

        private static Label KeyCell(string key)
        {
            Label label = Cell(string.IsNullOrEmpty(key) ? MissingKey : key);
            label.AddToClassList("controls__key");
            if (string.IsNullOrEmpty(key)) label.AddToClassList("controls__key--missing");
            return label;
        }
    }
}
