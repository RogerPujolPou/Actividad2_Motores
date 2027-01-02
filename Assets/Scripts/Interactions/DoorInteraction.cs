using UnityEngine;

// Gestiona las dos puertas del nivel según su requisito: activar todos los botones o conseguir la llave de la capilla.
public class DoorInteraction : MonoBehaviour, InterfaceInteractable
{
    // Enum que permite elegir el tipo de puerta desde el Inspector.
    public enum DoorRequirement
    {
        Buttons,
        ChapelKey
    }

    // Requisito de apertura asignado a esta puerta.
    [Header("Door Settings")]
    [SerializeField] DoorRequirement requirement = DoorRequirement.Buttons;

    // Punto de reaparición que se guardará al abrir la primera puerta.
    [Header("Checkpoint Settings")]
    [SerializeField] Transform checkpointPoint;

    private GameManager gameManager;
    private bool isOpen = false;

    // Buscamos el gestor y restauramos la primera puerta si estaba abierta en un checkpoint anterior.
    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();

        // Si su apertura ya se guardó, desactivamos el objeto para dejar libre el paso.
        if (requirement == DoorRequirement.Buttons &&
            CheckpointManager.FirstDoorOpened)
        {
            isOpen = true;
            gameObject.SetActive(false);
        }
    }

    // Comprueba si podemos abrir la puerta cuando el jugador interactúa con ella.
    public void Interact()
    {
        // Evita repetir la apertura o acceder a un gestor inexistente.
        if (isOpen || gameManager == null)
            return;

        // Seleccionamos la condición que corresponde a esta puerta.
        switch (requirement)
        {
            case DoorRequirement.Buttons:

                // La puerta intermedia permanece cerrada mientras falten botones por activar.
                if (!gameManager.AllButtonsActivated)
                {
                    Debug.Log("Puerta bloqueada. Faltan botones por activar.");
                    return;
                }

                // No abrimos la primera puerta si no se ha configurado su checkpoint.
                if (checkpointPoint == null)
                {
                    Debug.LogError("Checkpoint de la puerta no asignado.");
                    return;
                }

                // Guardamos la apertura de la primera puerta y el nuevo punto de reaparición.
                CheckpointManager.SaveFirstDoor(
                    checkpointPoint.position
                );

                break;

            case DoorRequirement.ChapelKey:

                // La puerta de la capilla exige que el jugador haya recogido la llave.
                if (!gameManager.HasChapelKey)
                {
                    Debug.Log("Puerta bloqueada. Necesitas la llave de la capilla.");
                    return;
                }

                break;
        }

        // Si el requisito se cumple, ejecutamos la apertura común.
        OpenDoor();
    }

    // Marcamos la puerta como abierta y desactivamos su GameObject para liberar el paso; no hay animación todavía.
    private void OpenDoor()
    {
        isOpen = true;

        Debug.Log("Puerta abierta: " + gameObject.name);

        gameObject.SetActive(false);
    }
}