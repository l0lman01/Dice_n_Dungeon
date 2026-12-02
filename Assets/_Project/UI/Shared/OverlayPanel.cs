using System;
using UnityEngine.UIElements;

namespace DiceNDungeon.UI
{
    /// <summary>
    /// Base for full-screen panels opened from a menu (Settings, Controls, Credits): plain C# around an
    /// instanced UXML template. Open/Close toggle the <c>is-hidden</c> class; the back button closes it.
    /// </summary>
    public abstract class OverlayPanel
    {
        private const string HiddenClass = "is-hidden";

        protected readonly VisualElement Root;
        private readonly Action onClosed;

        public bool IsOpen => !Root.ClassListContains(HiddenClass);

        /// <param name="root">The instanced template.</param>
        /// <param name="backButtonName">Name of the button that closes the panel.</param>
        /// <param name="onClosed">Called after closing (e.g. to show the previous menu again).</param>
        protected OverlayPanel(VisualElement root, string backButtonName, Action onClosed)
        {
            Root = root;
            this.onClosed = onClosed;
            root.Q<Button>(backButtonName).clicked += Close;
        }

        public void Open()
        {
            OnOpening();
            Root.RemoveFromClassList(HiddenClass);
            FocusTarget()?.Focus();
        }

        public void Close()
        {
            if (!IsOpen) return;
            OnClosing();
            Root.AddToClassList(HiddenClass);
            onClosed?.Invoke();
        }

        /// <summary>Refresh displayed values before the panel shows.</summary>
        protected virtual void OnOpening() { }

        /// <summary>Save or clean up before the panel hides.</summary>
        protected virtual void OnClosing() { }

        /// <summary>Element focused on open (keyboard/gamepad navigation starts there).</summary>
        protected abstract Focusable FocusTarget();
    }
}
