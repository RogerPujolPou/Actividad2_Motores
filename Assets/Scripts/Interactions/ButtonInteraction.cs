using UnityEngine;

public class ButtonInteraction : MonoBehaviour, InterfaceInteractable
{
    [Header("Visual Settings")]
    [SerializeField] Renderer buttonRenderer;
    [SerializeField] Color activatedColor = Color.green;

    [Header("Checkpoint Settings")]
    [SerializeField] int buttonID;
    [SerializeField] Transform checkpointPoint;

    private bool isActivated = false;
    private GameManager gameManager;

    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();

        if (CheckpointManager.IsButtonActivated(buttonID))
        {
            isActivated = true;
            buttonRenderer.material.color = activatedColor;
        }
    }

    public void Interact()
    {
        if (isActivated || gameManager == null)
            return;

        if (checkpointPoint == null || buttonID <= 0)
        {
            Debug.LogError("Checkpoint mal configurado: " +
                gameObject.name);
            return;
        }

        isActivated = true;

        buttonRenderer.material.color = activatedColor;

        Debug.Log("Botón activado: " + gameObject.name);

        CheckpointManager.SaveButton(
            buttonID,
            checkpointPoint.position
        );

        gameManager.RegisterButtonActivation();
    }
}