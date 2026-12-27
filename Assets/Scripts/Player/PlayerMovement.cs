using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float moveSpeed = 4f;

    [Header("Input Actions")]
    [SerializeField] InputActionReference move;

    Rigidbody2D rb;
    Vector2 rawMovement;

    private void Awake()
    {
        rb = GetComponent <Rigidbody2D>();
    }

    private void OnEnable()
    {
        move.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;
    }

    private void OnMove(InputAction.CallbackContext obj)
    {
        rawMovement = obj.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = rawMovement * moveSpeed;
    }

    private void OnDisable()
    {
        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        move.action.Disable();

        rawMovement = Vector2.zero;
        rb.linearVelocity = Vector2.zero;
    }
}
