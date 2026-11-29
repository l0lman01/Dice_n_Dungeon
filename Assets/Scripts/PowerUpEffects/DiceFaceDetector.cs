
using System;
using UnityEngine;

public class DiceFaceDetector : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform diceVisual;

    [Header("Detection")]
    [Range(0f, 1f)]
    [SerializeField] private float alignmentThreshold = 0.85f;

    [SerializeField] private Transform[] facePoints = new Transform[6];

    private int currentTopFace = 0;

    public int CurrentTopFace => currentTopFace;

    public event Action<int> OnTopFaceChanged;

    private void Awake()
    {
        // Récupération automatique des six faces
        if (diceVisual != null)
        {
            for (int i = 0; i < 6; i++)
            {
                if (i < diceVisual.childCount)
                {
                    facePoints[i] = diceVisual.Find(
                        $"Face {i + 1}"
                    );
                }
            }
        }
    }

    private void Update()
    {
        DetectTopFace();
    }

    private void DetectTopFace()
    {
        if (diceVisual == null)
            return;

        float highestAlignment = -1f;
        int detectedFace = 0;

        for (int i = 0; i < facePoints.Length; i++)
        {
            Transform face = facePoints[i];

            if (face == null)
                continue;

            // Direction entre le centre du dé et le centre de la face
            Vector3 worldDirection =
                (face.position - diceVisual.position).normalized;

            // Alignement avec la verticale mondiale
            float alignment = Vector3.Dot(
                worldDirection,
                Vector3.up
            );

            if (alignment > highestAlignment)
            {
                highestAlignment = alignment;
                detectedFace = i + 1;
            }
        }

        // Aucune face suffisamment orientée vers le haut
        if (highestAlignment < alignmentThreshold)
            detectedFace = 0;

        if (detectedFace == currentTopFace)
            return;

        currentTopFace = detectedFace;

        OnTopFaceChanged?.Invoke(currentTopFace);
    }
}
