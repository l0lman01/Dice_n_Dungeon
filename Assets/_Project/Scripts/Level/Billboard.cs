using UnityEngine;

namespace DiceNDungeon.Level
{
    /// <summary>Keeps a world-space label (TextMesh, health bar) facing the main camera.</summary>
    public class Billboard : MonoBehaviour
    {
        private Transform cameraTransform;

        private void LateUpdate()
        {
            if (cameraTransform == null)
            {
                if (Camera.main == null) return;
                cameraTransform = Camera.main.transform;
            }
            transform.rotation = Quaternion.LookRotation(transform.position - cameraTransform.position, Vector3.up);
        }
    }
}
