using UnityEngine;

// Activa un botón al interactuar, cambia su aspecto, guarda el checkpoint y actualiza el progreso de la primera puerta.
public class ButtonInteraction : MonoBehaviour, InterfaceInteractable
{
    // Renderer del botón y color que indica que ya está activado.
    [Header("Visual Settings")]
    [SerializeField] Renderer buttonRenderer;
    [SerializeField] Color activatedColor = Color.green;

    // Identificador único positivo del botón y posición de reaparición asociada.
    [Header("Checkpoint Settings")]
    [SerializeField] int buttonID;
    [SerializeField] Transform checkpointPoint;

    // Estado del botón y referencia al gestor de la partida.
    private bool isActivated = false;
    private GameManager gameManager;

    // Buscamos el gestor y recuperamos el estado del botón al cargar la escena.
    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();

        // Si ya se activó antes de morir, restauramos su estado y su color.
        if (CheckpointManager.IsButtonActivated(buttonID))
        {
            isActivated = true;
            buttonRenderer.material.color = activatedColor;
        }
    }

    // Ejecuta la interacción definida por InterfaceInteractable.
    public void Interact()
    {
        // Evitamos activar dos veces el mismo botón o continuar sin gestor de partida.
        if (isActivated || gameManager == null)
            return;

        // Validamos que exista un punto de reaparición y que el identificador sea positivo.
        if (checkpointPoint == null || buttonID <= 0)
        {
            Debug.LogError("Checkpoint mal configurado: " +
                gameObject.name);
            return;
        }

        // Marcamos el botón como activado y cambiamos su aspecto visual.
        isActivated = true;

        buttonRenderer.material.color = activatedColor;

        Debug.Log("Botón activado: " + gameObject.name);

        // Registramos el identificador y la posición para conservar el progreso tras una muerte.
        CheckpointManager.SaveButton(
            buttonID,
            checkpointPoint.position
        );

        // Notificamos al gestor que se ha activado un nuevo botón.
        gameManager.RegisterButtonActivation();
    }
}