using UnityEngine;

// Permite recoger la llave de la capilla y comunicarlo al gestor de la partida.
public class KeyInteraction : MonoBehaviour, InterfaceInteractable
{
    // Referencia al progreso de la partida y estado para evitar recoger la misma llave dos veces.
    private GameManager gameManager;
    private bool isCollected = false;

    // Localizamos el GameManager al iniciar el objeto.
    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }

    // Se ejecuta cuando PlayerInteraction selecciona la llave como objeto interactuable.
    public void Interact()
    {
        // Si ya está recogida o falta el gestor, no hacemos nada.
        if (isCollected || gameManager == null)
            return;

        // Marcamos la recogida y registramos la llave en GameManager.
        isCollected = true;

        gameManager.CollectChapelKey();

        // Ocultamos y desactivamos el objeto de la llave una vez recogido.
        gameObject.SetActive(false);
    }
}