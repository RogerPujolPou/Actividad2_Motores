using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Input Settings")]
    [SerializeField] InputActionReference interactAction;

    [Header("Interaction Settings")]
    [SerializeField] Transform feetPoint;
    [SerializeField] float interactionRadius = 1f;
    [SerializeField] LayerMask interactableLayers;
    [SerializeField] LayerMask obstacleLayers;

    private void OnEnable()
    {
        interactAction.action.Enable();
        interactAction.action.performed += OnInteract;
    }

    private void OnDisable()
    {
        interactAction.action.performed -= OnInteract;
        interactAction.action.Disable();
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        Collider2D[] nearbyObjects = Physics2D.OverlapCircleAll(
            feetPoint.position,
            interactionRadius,
            interactableLayers
        );

        Collider2D closestObject = null;
        float closestDistance = Mathf.Infinity;

        foreach (Collider2D nearbyObject in nearbyObjects)
        {
            Vector2 target = nearbyObject.bounds.center;

            float distance = Vector2.Distance(
                feetPoint.position,
                target
            );

            RaycastHit2D obstacle = Physics2D.Linecast(
                feetPoint.position,
                target,
                obstacleLayers
            );

            if (obstacle.collider != null)
                continue;

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestObject = nearbyObject;
            }
        }

        if (closestObject != null)
        {
            InterfaceInteractable interactable =
                closestObject.GetComponentInParent<InterfaceInteractable>();

            if (interactable != null)
            {
                interactable.Interact();
            }
        }
    }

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