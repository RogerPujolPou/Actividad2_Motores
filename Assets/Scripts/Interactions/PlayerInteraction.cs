using UnityEngine;
using UnityEngine.InputSystem;

// Permite interactuar con el objeto cercano más próximo que no esté bloqueado por obstáculos.
public class PlayerInteraction : MonoBehaviour
{
    // Referencia a la acción de interacción del Input System.
    [Header("Input Settings")]
    [SerializeField] InputActionReference interactAction;

    // Origen y radio de interacción, capas de objetos interactuables y capas que bloquean la interacción.
    [Header("Interaction Settings")]
    [SerializeField] Transform feetPoint;
    [SerializeField] float interactionRadius = 1f;
    [SerializeField] LayerMask interactableLayers;
    [SerializeField] LayerMask obstacleLayers;

    // Activamos la acción y nos suscribimos al evento que se ejecuta al realizarla.
    private void OnEnable()
    {
        interactAction.action.Enable();
        interactAction.action.performed += OnInteract;
    }

    // Quitamos la suscripción y desactivamos la acción cuando el componente deja de estar activo.
    private void OnDisable()
    {
        interactAction.action.performed -= OnInteract;
        interactAction.action.Disable();
    }

    // Al pulsar el control de interacción, buscamos los objetos dentro del radio definido.
    private void OnInteract(InputAction.CallbackContext context)
    {
        // OverlapCircleAll devuelve los colliders de las capas indicadas que se solapan con el círculo.
        Collider2D[] nearbyObjects = Physics2D.OverlapCircleAll(
            feetPoint.position,
            interactionRadius,
            interactableLayers
        );

        // Empezamos sin candidato y vamos guardando el objeto más cercano que cumpla las condiciones.
        Collider2D closestObject = null;
        float closestDistance = Mathf.Infinity;

        foreach (Collider2D nearbyObject in nearbyObjects)
        {
            // Usamos el centro del collider para medir la distancia al jugador.
            Vector2 target = nearbyObject.bounds.center;

            float distance = Vector2.Distance(
                feetPoint.position,
                target
            );

            // Comprobamos si existe un obstáculo entre los pies del jugador y el objeto.
            RaycastHit2D obstacle = Physics2D.Linecast(
                feetPoint.position,
                target,
                obstacleLayers
            );

            // Si hay un obstáculo, descartamos este candidato y seguimos con el siguiente.
            if (obstacle.collider != null)
                continue;

            // Actualizamos el candidato si está más cerca que el anterior.
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestObject = nearbyObject;
            }
        }

        // Si hay un candidato, buscamos su interfaz en el propio objeto o en sus padres.
        if (closestObject != null)
        {
            InterfaceInteractable interactable =
                closestObject.GetComponentInParent<InterfaceInteractable>();

            // Llamamos al método común Interact sin necesitar saber si es una puerta, un botón o una llave.
            if (interactable != null)
            {
                interactable.Interact();
            }
        }
    }

    // Representa el radio de interacción en cian para poder ajustarlo visualmente en el editor.
    private void OnDrawGizmosSelected()
    {
        if (feetPoint == null)
            return;

        Gizmos.color = Color.cyan;

        Gizmos.DrawWireSphere(
            feetPoint.position,
            interactionRadius
        );
    }
}