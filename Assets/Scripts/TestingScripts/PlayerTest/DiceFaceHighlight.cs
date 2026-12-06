
using UnityEngine;

public class DiceFaceHighlight : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DiceFaceDetector faceDetector;
    [SerializeField] private Transform diceVisual;

    [Header("Highlight")]
    [SerializeField] private Color highlightColor = Color.white;

    private const int FaceCount = 6;

    private Renderer[][] faceRenderers;
    private MaterialPropertyBlock propertyBlock;

    private static readonly int BaseColorID =
        Shader.PropertyToID("_BaseColor");

    private static readonly int ColorID =
        Shader.PropertyToID("_Color");

    private Color[][] originalColors;
    private int[] colorPropertyIDs;

    private void Awake()
    {
        propertyBlock = new MaterialPropertyBlock();

        InitializeFaces();
    }

    private void OnEnable()
    {
        if (faceDetector == null)
            return;

        faceDetector.OnTopFaceChanged += UpdateHighlight;

        UpdateHighlight(faceDetector.CurrentTopFace);
    }

    private void OnDisable()
    {
        if (faceDetector != null)
            faceDetector.OnTopFaceChanged -= UpdateHighlight;

        RestoreAllFaces();
    }

    private void InitializeFaces()
    {
        faceRenderers = new Renderer[FaceCount][];
        originalColors = new Color[FaceCount][];
        colorPropertyIDs = new int[FaceCount];

        if (diceVisual == null)
            return;

        for (int i = 0; i < FaceCount; i++)
        {
            Transform face = diceVisual.Find($"Face {i + 1}");

            if (face == null)
            {
                Debug.LogWarning($"Face {i + 1} not found.");
                continue;
            }

            // Récupère toutes les sphères et leurs Renderers enfants.
            faceRenderers[i] =
                face.GetComponentsInChildren<Renderer>();

            originalColors[i] =
                new Color[faceRenderers[i].Length];

            for (int j = 0; j < faceRenderers[i].Length; j++)
            {
                Material material =
                    faceRenderers[i][j].sharedMaterial;

                if (material == null)
                    continue;

                if (material.HasProperty(BaseColorID))
                {
                    colorPropertyIDs[i] = BaseColorID;
                    originalColors[i][j] =
                        material.GetColor(BaseColorID);
                }
                else if (material.HasProperty(ColorID))
                {
                    colorPropertyIDs[i] = ColorID;
                    originalColors[i][j] =
                        material.GetColor(ColorID);
                }
            }
        }
    }

    private void UpdateHighlight(int activeFace)
    {
        RestoreAllFaces();

        if (activeFace < 1 || activeFace > FaceCount)
            return;

        int faceIndex = activeFace - 1;

        /*if (faceRenderers[faceIndex] == null)
            return;*/

        foreach (Renderer sphereRenderer in faceRenderers[faceIndex])
        {
            if (sphereRenderer == null)
                continue;

            sphereRenderer.GetPropertyBlock(propertyBlock);

            propertyBlock.SetColor(
                GetColorPropertyID(sphereRenderer),
                highlightColor
            );

            sphereRenderer.SetPropertyBlock(propertyBlock);
        }
    }

    private void RestoreAllFaces()
    {
        if (faceRenderers == null)
            return;

        for (int i = 0; i < FaceCount; i++)
        {
            if (faceRenderers[i] == null)
                continue;

            for (int j = 0; j < faceRenderers[i].Length; j++)
            {
                Renderer sphereRenderer = faceRenderers[i][j];

                if (sphereRenderer == null)
                    continue;

                sphereRenderer.GetPropertyBlock(propertyBlock);

                propertyBlock.SetColor(
                    GetColorPropertyID(sphereRenderer),
                    originalColors[i][j]
                );

                sphereRenderer.SetPropertyBlock(propertyBlock);
            }
        }
    }

    private int GetColorPropertyID(Renderer sphereRenderer)
    {
        Material material = sphereRenderer.sharedMaterial;

        if (material != null && material.HasProperty(BaseColorID))
            return BaseColorID;

        return ColorID;
    }
}
