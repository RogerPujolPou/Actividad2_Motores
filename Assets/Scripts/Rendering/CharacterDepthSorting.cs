using UnityEngine;

// Ordena el sprite del personaje según la posición Y de sus pies para simular profundidad en un escenario top-down.
public class CharacterDepthSorting : MonoBehaviour
{
    // Punto de referencia en los pies y sprite cuyo orden de dibujo se modifica.
    [Header("Depth References")]
    [SerializeField] Transform feetPoint;
    [SerializeField] SpriteRenderer spriteRenderer;

    // baseOrder fija el orden de partida y sortingPrecision da más resolución a las diferencias de altura.
    [Header("Sorting Settings")]
    [SerializeField] int baseOrder = 10000;
    [SerializeField] int sortingPrecision = 100;

    // Actualizamos el orden después del movimiento del personaje.
    private void LateUpdate()
    {
        // Si faltan referencias, evitamos intentar acceder a un objeto inexistente.
        if (feetPoint == null || spriteRenderer == null)
            return;

        // Cuanto menor sea la Y de los pies, mayor será el orden: el personaje situado más abajo se dibuja por delante.
        int sortingOrder = baseOrder -
            Mathf.RoundToInt(feetPoint.position.y * sortingPrecision);

        // Limitamos el orden al intervalo permitido por esta configuración, dejando las capas de suelo y detalles (órdenes 0 a 2) por debajo.
        spriteRenderer.sortingOrder =
            Mathf.Clamp(sortingOrder, 3, 32767);
    }
}
