
using UnityEngine;

public class PassiveEffectManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DiceEquipment diceEquipment;
    [SerializeField] private DiceFaceDetector faceDetector;
    [SerializeField] private PlayerStats playerStats;

    private EffectContext context;
    private PassiveEffectData currentPassive;

    private void Awake()
    {
        context = new EffectContext(playerStats);
    }

    private void OnEnable()
    {
        if (faceDetector != null)
        {
            faceDetector.OnTopFaceChanged += HandleFaceChanged;
            HandleFaceChanged(faceDetector.CurrentTopFace);
        }
    }

    private void OnDisable()
    {
        if (faceDetector != null)
            faceDetector.OnTopFaceChanged -= HandleFaceChanged;

        DeactivateCurrentPassive();
    }

    private void HandleFaceChanged(int faceNumber)
    {
        DeactivateCurrentPassive();

        if (faceNumber < 1 || faceNumber > DiceEquipment.FaceCount)
            return;

        EquippedEffect equipped =
            diceEquipment.GetEquippedEffect(faceNumber - 1);

        if (equipped == null)
            return;

        if (equipped.Data is not PassiveEffectData passive)
            return;

        if (passive.ActivationMode != PassiveActivationMode.TopFace)
            return;

        currentPassive = passive;

        currentPassive.Apply(context, equipped.Level);
    }

    private void DeactivateCurrentPassive()
    {
        if (currentPassive == null)
            return;

        currentPassive.Remove(context);
        currentPassive = null;
    }
}
