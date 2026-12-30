using UnityEngine;

public class DoorInteraction : MonoBehaviour, InterfaceInteractable
{
    private GameManager gameManager;
    private bool isOpen = false;

    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }

    public void Interact()
    {
        if (isOpen || gameManager == null)
            return;

        if (!gameManager.AllButtonsActivated)
        {
            Debug.Log("Puerta bloqueada. Faltan botones por activar.");
            return;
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
