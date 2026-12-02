using System;
using DiceNDungeon.Core;
using UnityEngine.UIElements;

namespace DiceNDungeon.UI
{
    /// <summary>
    /// Logic for SettingsPanel.uxml (plain C#, reused by the main menu and the pause menu).
    /// Sliders write straight into <see cref="GameSettings"/>; Back saves and closes.
    /// </summary>
    public class SettingsPanel : OverlayPanel
    {
        private readonly Slider volumeSlider;
        private readonly Slider sensitivitySlider;

        /// <param name="root">The instanced SettingsPanel template.</param>
        /// <param name="onClosed">Called after Back (e.g. to show the previous menu again).</param>
        public SettingsPanel(VisualElement root, Action onClosed) : base(root, "settingsBackButton", onClosed)
        {
            volumeSlider = root.Q<Slider>("volumeSlider");
            sensitivitySlider = root.Q<Slider>("sensitivitySlider");
            sensitivitySlider.lowValue = GameSettings.MinSensitivity;
            sensitivitySlider.highValue = GameSettings.MaxSensitivity;

            volumeSlider.RegisterValueChangedCallback(evt => GameSettings.Volume = evt.newValue);
            sensitivitySlider.RegisterValueChangedCallback(evt => GameSettings.MouseSensitivity = evt.newValue);
        }

        protected override void OnOpening()
        {
            volumeSlider.SetValueWithoutNotify(GameSettings.Volume);
            sensitivitySlider.SetValueWithoutNotify(GameSettings.MouseSensitivity);
        }

        protected override void OnClosing() => GameSettings.Save();

        protected override Focusable FocusTarget() => volumeSlider;
    }
}
