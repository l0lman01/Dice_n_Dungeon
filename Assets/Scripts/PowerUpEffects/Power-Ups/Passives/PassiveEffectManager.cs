
using UnityEngine;

public class PassiveEffectManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DiceEquipment diceEquipment;
    [SerializeField] private DiceFaceDetector faceDetector;
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private CharacterHealth characterHealth;

    private EffectContext context;
    private PassiveEffectData currentPassive;

    private void Awake()
    {
        if (diceEquipment == null)
            diceEquipment = GetComponent<DiceEquipment>();

        if (faceDetector == null)
            faceDetector = GetComponent<DiceFaceDetector>();

        if (playerStats == null)
            playerStats = GetComponent<PlayerStats>();

        if (characterHealth == null)
            characterHealth = GetComponent<CharacterHealth>();

        if (playerStats == null ||
            characterHealth == null)
        {
            Debug.LogError(
                "PassiveEffectManager: Missing PlayerStats or CharacterHealth reference.",
                this
            );

            return;
        }

        context = new EffectContext(
            playerStats,
            characterHealth,
            gameObject
        );
    }

    private void OnEnable()
    {
        if (faceDetector != null)
            faceDetector.OnTopFaceChanged += HandleFaceChanged;

        if (diceEquipment != null)
            diceEquipment.OnEquipmentChanged += HandleEquipmentChanged;

        RefreshCurrentPassive();
    }

    private void OnDisable()
    {
        if (faceDetector != null)
            faceDetector.OnTopFaceChanged -= HandleFaceChanged;

        if (diceEquipment != null)
            diceEquipment.OnEquipmentChanged -= HandleEquipmentChanged;

        DeactivateCurrentPassive();
    }

    private void HandleFaceChanged(int faceNumber)
    {
        RefreshCurrentPassive();
    }

    private void HandleEquipmentChanged(
        int faceIndex,
        EffectData changedEffect)
    {
        if (faceDetector == null)
            return;

        int currentFaceIndex = faceDetector.CurrentTopFace - 1;

        if (faceIndex != currentFaceIndex)
            return;

        RefreshCurrentPassive();
    }

    private void RefreshCurrentPassive()
    {
        DeactivateCurrentPassive();

        if (diceEquipment == null ||
            faceDetector == null ||
            context == null)
            return;

        int faceNumber = faceDetector.CurrentTopFace;

        if (faceNumber < 1 ||
            faceNumber > DiceEquipment.FaceCount)
            return;

        EquippedEffect equipped =
            diceEquipment.GetEquippedEffect(faceNumber - 1);

        if (equipped == null)
            return;

        if (equipped.Data is not PassiveEffectData passive)
            return;

        if (passive.ActivationMode != PassiveActivationMode.TopFace)
            return;

        context.SetEquippedEffect(equipped);

        currentPassive = passive;

        currentPassive.Apply(context, equipped.Level);
    }

    private void DeactivateCurrentPassive()
    {
        int faceNumber = faceDetector.CurrentTopFace;

        if (faceNumber < 1 ||
            faceNumber > DiceEquipment.FaceCount)
            return;
        EquippedEffect equipped =
            diceEquipment.GetEquippedEffect(faceNumber - 1);
        if (equipped == null)
            return;
        if (equipped.Data is not PassiveEffectData passive)
            return;
        //if (passive.ActivationMode == PassiveActivationMode.AlwaysActive)
        //    return;

        if (currentPassive == null || context == null)
            return;

        currentPassive.Remove(context);
        currentPassive = null;
    }
}
