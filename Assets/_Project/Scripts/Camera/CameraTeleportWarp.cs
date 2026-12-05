using DiceNDungeon.Player;
using Unity.Cinemachine;
using UnityEngine;

namespace DiceNDungeon.CameraControl
{
    /// <summary>
    /// When the player teleports (room transitions), tells Cinemachine its target jumped, so the camera cuts to the new
    /// place instead of flying across the map. Put it on the Cinemachine Camera.
    /// </summary>
    [RequireComponent(typeof(CinemachineCamera))]
    public class CameraTeleportWarp : MonoBehaviour
    {
        [Tooltip("Player teleporter. Empty = taken from the camera's Follow target, else found in the scene.")]
        [SerializeField] private PlayerTeleporter teleporter; // source of Teleported

        private CinemachineCamera cinemachineCamera;

        private void Awake()
        {
            cinemachineCamera = GetComponent<CinemachineCamera>();
            if (teleporter == null && cinemachineCamera.Follow != null)
                teleporter = cinemachineCamera.Follow.GetComponentInParent<PlayerTeleporter>();
            if (teleporter == null) teleporter = FindAnyObjectByType<PlayerTeleporter>();
        }

        private void OnEnable()
        {
            if (teleporter != null) teleporter.Teleported += OnTeleported;
        }

        private void OnDisable()
        {
            if (teleporter != null) teleporter.Teleported -= OnTeleported;
        }

        private void OnTeleported(Vector3 delta)
        {
            Transform target = cinemachineCamera.Follow != null ? cinemachineCamera.Follow : teleporter.transform;
            cinemachineCamera.OnTargetObjectWarped(target, delta);
            if (cinemachineCamera.LookAt != null && cinemachineCamera.LookAt != target)
                cinemachineCamera.OnTargetObjectWarped(cinemachineCamera.LookAt, delta);
        }
    }
}
