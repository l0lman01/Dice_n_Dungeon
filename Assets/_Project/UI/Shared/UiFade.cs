using System.Collections.Generic;
using UnityEngine.UIElements;
using UnityEngine.UIElements.Experimental;

namespace DiceNDungeon.UI
{
    /// <summary>
    /// Opacity fades driven from code (UI Toolkit value animations on the panel scheduler) instead of USS transitions,
    /// which stayed stuck at their start value in the WebGL build (splash logo never appeared). The animated opacity is
    /// a runtime value, so it is set inline; the elements' resting look stays in USS.
    /// </summary>
    public static class UiFade
    {
        private static readonly Dictionary<VisualElement, ValueAnimation<float>> Running = new();

        /// <summary>Fades <paramref name="element"/> from its current opacity to <paramref name="to"/>.</summary>
        public static void To(VisualElement element, float to, float seconds)
        {
            if (element == null) return;
            if (Running.TryGetValue(element, out ValueAnimation<float> previous) && previous.isRunning) previous.Stop();
            Running.Remove(element);

            float from = element.resolvedStyle.opacity;
            if (seconds <= 0f || element.panel == null)
            {
                element.style.opacity = to;
                return;
            }
            ValueAnimation<float> animation = element.experimental.animation
                .Start(from, to, (int)(seconds * 1000f), (e, value) => e.style.opacity = value)
                .Ease(Easing.InOutQuad);
            animation.KeepAlive(); // we may Stop() it later: don't let UI Toolkit recycle it
            animation.onAnimationCompleted = () => Running.Remove(element);
            Running[element] = animation;
        }
    }
}
