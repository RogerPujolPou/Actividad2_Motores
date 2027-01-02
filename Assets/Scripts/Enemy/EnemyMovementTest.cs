using UnityEngine;

// Script de pruebas que hace que un enemigo se desplace directamente hacia el jugador, sin patrullaje ni detección de obstáculos.
public class EnemyMovementTest : MonoBehaviour
{
    // Objetivo y velocidad de persecución configurables desde el Inspector.
    [SerializeField] Transform player;
    [SerializeField] float moveSpeed = 2f;

    private Rigidbody2D rb;

    // Obtenemos el cuerpo físico del enemigo.
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    // Actualizamos el desplazamiento con la frecuencia de la física 2D.
    private void FixedUpdate()
    {
        // Si no hay objetivo asignado, no calculamos una dirección nueva.
        if (player == null)
            return;

        // Restamos la posición del enemigo a la del jugador para obtener el vector que apunta hacia él.
        Vector2 direction =
            (Vector2)player.position - rb.position;

        // Normalizamos para que la velocidad no dependa de la distancia al jugador.
        rb.linearVelocity = direction.normalized * moveSpeed;
    }

    // Detenemos el cuerpo físico al desactivar el script.
    private void OnDisable()
    {
        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }
}