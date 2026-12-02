using System;
using UnityEngine.UIElements;

namespace DiceNDungeon.UI
{
    /// <summary>
    /// Logic for CreditsPanel.uxml (plain C#, opened from the main menu).
    /// The team list lives in the UXML so anyone can edit names without touching code.
    /// </summary>
    public class CreditsPanel : OverlayPanel
    {
        private readonly Button backButton;

        /// <param name="root">The instanced CreditsPanel template.</param>
        /// <param name="onClosed">Called after Back (e.g. to show the main menu buttons again).</param>
        public CreditsPanel(VisualElement root, Action onClosed) : base(root, "creditsBackButton", onClosed)
        {
            backButton = root.Q<Button>("creditsBackButton");
        }

        protected override Focusable FocusTarget() => backButton;
    }
}
