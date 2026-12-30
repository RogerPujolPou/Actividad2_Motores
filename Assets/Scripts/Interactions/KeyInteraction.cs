using UnityEngine;

public class KeyInteraction : MonoBehaviour, InterfaceInteractable
{
    private GameManager gameManager;
    private bool isCollected = false;

    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }

    public void Interact()
    {
        if (isCollected || gameManager == null)
            return;

        isCollected = true;

        gameManager.CollectChapelKey();

        gameObject.SetActive(false);
    }
}