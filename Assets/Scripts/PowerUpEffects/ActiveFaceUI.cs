
using TMPro;
using UnityEngine;

public class ActiveFaceUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DiceFaceDetector faceDetector;
    [SerializeField] private TMP_Text activeFaceText;

    private void OnEnable()
    {
        if (faceDetector == null)
            return;

        faceDetector.OnTopFaceChanged += UpdateActiveFace;

        // Actualise l'affichage au démarrage
        UpdateActiveFace(faceDetector.CurrentTopFace);
    }

    private void OnDisable()
    {
        if (faceDetector != null)
            faceDetector.OnTopFaceChanged -= UpdateActiveFace;
    }

    private void UpdateActiveFace(int faceNumber)
    {
        if (activeFaceText == null)
            return;

        if (faceNumber == 0)
        {
            activeFaceText.text = "-";
            return;
        }

        activeFaceText.text = faceNumber.ToString();
    }
}
