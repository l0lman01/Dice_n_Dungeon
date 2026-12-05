using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DiceNDungeon.Inputs
{
    /// <summary>
    /// Reads the "Menu" action map (Pause, PressF, Map). Used by the splash screen and the in-game menus.
    /// Like <see cref="PlayerInputReader"/>, it is the only place menus touch the Input System.
    /// </summary>
    public class MenuInputReader : MonoBehaviour
    {
        [Tooltip("Button action that opens/closes the pause menu.")]
        [SerializeField] private string pauseActionName = "Menu/Pause"; // path of the pause action

        [Tooltip("Button action used by the studio splash screen (the F key).")]
        [SerializeField] private string pressFActionName = "Menu/PressF"; // path of the 'press F' action

        [Tooltip("Button action that opens/closes the full-screen map.")]
        [SerializeField] private string mapActionName = "Menu/Map"; // path of the map action

        private InputAction pauseAction;
        private InputAction pressFAction;
        private InputAction mapAction;

        public event Action PausePressed;
        public event Action PressFPressed;
        public event Action MapPressed;

        private void OnEnable()
        {
            InputActionAsset actions = InputSystem.actions;
            if (actions == null)
            {
                Debug.LogError("No project-wide Input Actions assigned (Project Settings > Input System Package).", this);
                return;
            }

            pauseAction = actions.FindAction(pauseActionName, throwIfNotFound: false);
            pressFAction = actions.FindAction(pressFActionName, throwIfNotFound: false);

            if (pauseAction != null) { pauseAction.Enable(); pauseAction.performed += OnPause; }
            else Debug.LogWarning($"Input action '{pauseActionName}' not found.", this);

            if (pressFAction != null) { pressFAction.Enable(); pressFAction.performed += OnPressF; }
            else Debug.LogWarning($"Input action '{pressFActionName}' not found.", this);

            mapAction = actions.FindAction(mapActionName, throwIfNotFound: false);
            if (mapAction != null) { mapAction.Enable(); mapAction.performed += OnMap; }
            else Debug.LogWarning($"Input action '{mapActionName}' not found.", this);
        }

        private void OnDisable()
        {
            if (pauseAction != null) pauseAction.performed -= OnPause;
            if (pressFAction != null) pressFAction.performed -= OnPressF;
            if (mapAction != null) mapAction.performed -= OnMap;
        }

        private void OnPause(InputAction.CallbackContext _) => PausePressed?.Invoke();
        private void OnPressF(InputAction.CallbackContext _) => PressFPressed?.Invoke();
        private void OnMap(InputAction.CallbackContext _) => MapPressed?.Invoke();
    }
}
