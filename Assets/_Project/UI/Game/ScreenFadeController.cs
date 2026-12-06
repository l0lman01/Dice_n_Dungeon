using System.Collections.Generic;
using DiceNDungeon.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace DiceNDungeon.UI
{
    /// <summary>
    /// Black full-screen overlay (element "screenFade" in GameUI.uxml) animated by a <see cref="ScreenFadeChannel"/>.
    /// It sits under the pause and game over menus, and never blocks clicks.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class ScreenFadeController : MonoBehaviour
    {
        [Tooltip("Fade requests from gameplay (room transitions).")]
        [SerializeField] private ScreenFadeChannel fadeChannel; // listened to

        private VisualElement screenFade;

        private void OnEnable()
        {
            if (fadeChannel != null) fadeChannel.Raised += OnFade;
        }

        private void OnDisable()
        {
            if (fadeChannel != null) fadeChannel.Raised -= OnFade;
        }

        private void Start()
        {
            // Query in Start: UIDocument builds its visual tree in its own OnEnable.
            screenFade = GetComponent<UIDocument>().rootVisualElement.Q("screenFade");
            if (screenFade == null) Debug.LogWarning("ScreenFadeController: no 'screenFade' element in the UI.", this);
        }

        private void OnFade(FadeRequest request)
        {
            if (screenFade == null) return;
            // Data-driven values (duration and alpha come from the request); the look itself is in GameUI.uss.
            screenFade.style.transitionDuration = new List<TimeValue> { new(request.Seconds, TimeUnit.Second) };
            screenFade.style.opacity = request.Alpha;
        }
    }
}
