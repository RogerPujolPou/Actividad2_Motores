using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

// Controla el desplazamiento del jugador en el plano XY mediante el Input System y la física 2D.
// Unity exige que el objeto tenga un Rigidbody2D para poder aplicar el movimiento.
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    // Velocidad configurable desde el Inspector (unidades por segundo).
    [Header("Movement")]
    [SerializeField] float moveSpeed = 4f;

    // Referencia a la acción Move, que admite las teclas o el mando configurados en el Input System.
    [Header("Input Actions")]
    [SerializeField] InputActionReference move;

    // Guardamos el cuerpo físico y el vector de entrada para utilizarlos durante el movimiento.
    Rigidbody2D rb;
    Vector2 rawMovement;

    // Obtenemos el Rigidbody2D del propio jugador al inicializar el objeto.
    private void Awake()
    {
        rb = GetComponent <Rigidbody2D>();
    }

    // Activamos la acción y nos suscribimos a sus eventos: inicio, cambio de entrada y cancelación.
    private void OnEnable()
    {
        move.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;
    }

    // Leemos la dirección de movimiento como Vector2. Al soltar los controles, la cancelación actualiza el vector a cero.
    private void OnMove(InputAction.CallbackContext obj)
    {
        rawMovement = obj.ReadValue<Vector2>();
    }

    // Aplicamos la velocidad en cada paso de física. No multiplicamos por deltaTime porque linearVelocity ya es una velocidad.
    private void FixedUpdate()
    {
        rb.linearVelocity = rawMovement * moveSpeed;
    }

    // Quitamos las suscripciones y desactivamos la acción para no recibir eventos cuando el script esté deshabilitado.
    private void OnDisable()
    {
        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        move.action.Disable();

        // Reiniciamos la entrada y la velocidad para que el jugador no siga desplazándose al desactivar el script.
        rawMovement = Vector2.zero;
        rb.linearVelocity = Vector2.zero;
    }
}
