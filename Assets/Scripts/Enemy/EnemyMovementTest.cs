using UnityEngine;

public class EnemyMovementTest : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] float moveSpeed = 2f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (player == null)
            return;

        Vector2 direction =
            (Vector2)player.position - rb.position;

        rb.linearVelocity = direction.normalized * moveSpeed;
    }

    private void OnDisable()
    {
        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }
}