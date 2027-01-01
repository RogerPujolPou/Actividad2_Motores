using UnityEngine;

public class DoorInteraction : MonoBehaviour, InterfaceInteractable
{
    public enum DoorRequirement
    {
        Buttons,
        ChapelKey
    }

    [Header("Door Settings")]
    [SerializeField] DoorRequirement requirement = DoorRequirement.Buttons;

    [Header("Checkpoint Settings")]
    [SerializeField] Transform checkpointPoint;

    private GameManager gameManager;
    private bool isOpen = false;

    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();

        if (requirement == DoorRequirement.Buttons &&
            CheckpointManager.FirstDoorOpened)
        {
            isOpen = true;
            gameObject.SetActive(false);
        }
    }

    public void Interact()
    {
        if (isOpen || gameManager == null)
            return;

        switch (requirement)
        {
            case DoorRequirement.Buttons:

                if (!gameManager.AllButtonsActivated)
                {
                    Debug.Log("Puerta bloqueada. Faltan botones por activar.");
                    return;
                }

                if (checkpointPoint == null)
                {
                    Debug.LogError("Checkpoint de la puerta no asignado.");
                    return;
                }

                CheckpointManager.SaveFirstDoor(
                    checkpointPoint.position
                );

                break;

            case DoorRequirement.ChapelKey:

                if (!gameManager.HasChapelKey)
                {
                    Debug.Log("Puerta bloqueada. Necesitas la llave de la capilla.");
                    return;
                }

                break;
        }

        OpenDoor();
    }

    private void OpenDoor()
    {
        isOpen = true;

        Debug.Log("Puerta abierta: " + gameObject.name);

        gameObject.SetActive(false);
    }
}