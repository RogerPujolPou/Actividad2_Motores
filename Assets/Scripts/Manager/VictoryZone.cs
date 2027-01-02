using UnityEngine;

// Detecta la entrada del jugador en la zona final de la capilla y solicita al GameManager que compruebe la victoria.
public class VictoryZone : MonoBehaviour
{
    private GameManager gameManager;

    // Buscamos el gestor para poder comunicarle la llegada al final.
    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }

    // Unity llama a este evento cuando otro collider 2D entra en el trigger de la zona.
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Si no existe un gestor, no podemos comprobar la victoria.
        if (gameManager == null)
            return;

        // Filtramos por la capa Player para que los enemigos u otros objetos no activen el final.
        if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            // Solicitamos la victoria; el gestor comprueba los botones y la llave antes de aceptarla.
            gameManager.WinGame();
        }
    }
}
