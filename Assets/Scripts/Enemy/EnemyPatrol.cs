using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Patrol Settings")]
    [SerializeField] Transform patrolRoute;
    [SerializeField] Transform feetPoint;
    [SerializeField] float moveSpeed = 1.5f;
    [SerializeField] float arrivalDistance = 0.05f;
    [SerializeField] bool loop = false;

    private Rigidbody2D rb;
    private Transform[] waypoints;
    private int currentWaypoint = 0;
    private int patrolDirection = 1;

    [Header("Detection Settings")]
    [SerializeField] Transform playerFeetPoint;
    [SerializeField] float detectionRadius = 3f;
    [SerializeField] float loseRadius = 5f;
    [SerializeField] LayerMask obstacleLayers;

    private bool playerDetected = false;

    [Header("Chase Settings")]
    [SerializeField] float chaseSpeed = 2.5f;
    [SerializeField] float stoppingDistance = 0.1f;

    [Header("Return Settings")]
    [SerializeField] float returnCheckRadius = 0.35f;

    private bool returningToPatrol = false;

    [Header("Attack Settings")]
    [SerializeField] float captureDistance = 0.30f;
    [SerializeField] int attackDamage = 1;

    private PlayerHealth playerHealth;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        playerHealth = FindAnyObjectByType<PlayerHealth>();

        if (patrolRoute == null)
            return;

        waypoints = new Transform[patrolRoute.childCount];

        for (int i = 0; i < waypoints.Length; i++)
        {
            waypoints[i] = patrolRoute.GetChild(i);
        }
    }

    private void FixedUpdate()
    {
        DetectPlayer();

        if (CheckCapture())
            return;

        // CHASE
        if (playerDetected && playerFeetPoint != null
            && feetPoint != null)
        {
            returningToPatrol = true;

            ChasePlayer();
            return;
        }

        if (waypoints == null || waypoints.Length < 2
            || feetPoint == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // RETURN TO PATROL
        if (returningToPatrol)
        {
            if (!FindClosestReachableWaypoint())
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }

            returningToPatrol = false;
        }

        // PATROL
        Vector2 target = waypoints[currentWaypoint].position;
        Vector2 direction = target - (Vector2)feetPoint.position;

        if (direction.magnitude <= arrivalDistance)
        {
            NextWaypoint();
            rb.linearVelocity = Vector2.zero;
            return;
        }

        float speed = Mathf.Min(
            moveSpeed,
            direction.magnitude / Time.fixedDeltaTime
        );

        rb.linearVelocity = direction.normalized * speed;
    }

    private void NextWaypoint()
    {
        if (loop)
        {
            currentWaypoint =
                (currentWaypoint + 1) % waypoints.Length;
        }
        else
        {
            if (currentWaypoint == waypoints.Length - 1)
                patrolDirection = -1;
            else if (currentWaypoint == 0)
                patrolDirection = 1;

            currentWaypoint += patrolDirection;
        }
    }

    private void OnDisable()
    {
        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }

    private void DetectPlayer()
    {
        if (playerFeetPoint == null || feetPoint == null)
            return;

        Vector2 direction =
            (Vector2)playerFeetPoint.position -
            (Vector2)feetPoint.position;

        float distance = direction.magnitude;

        bool detected = false;

        float activeRadius = playerDetected
            ? loseRadius
            : detectionRadius;

        if (distance <= activeRadius)
        {
            RaycastHit2D hit = Physics2D.Raycast(
                feetPoint.position,
                direction.normalized,
                distance,
                obstacleLayers
            );

            detected = hit.collider == null;

            Debug.DrawLine(
                feetPoint.position,
                playerFeetPoint.position,
                detected ? Color.green : Color.red
            );
        }

        if (detected != playerDetected)
        {
            playerDetected = detected;

            if (playerDetected)
                Debug.Log("Jugador detectado");
            else
                Debug.Log("Jugador perdido");
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (feetPoint == null)
            return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(
            feetPoint.position,
            detectionRadius
        );

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            feetPoint.position,
            loseRadius
        );
    }

    private void ChasePlayer()
    {
        Vector2 direction =
            (Vector2)playerFeetPoint.position -
            (Vector2)feetPoint.position;

        float distance = direction.magnitude;

        if (distance <= stoppingDistance)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        float speed = Mathf.Min(
            chaseSpeed,
            (distance - stoppingDistance) / Time.fixedDeltaTime
        );

        rb.linearVelocity = direction.normalized * speed;
    }

    private bool FindClosestReachableWaypoint()
    {
        if (waypoints == null || waypoints.Length == 0)
            return false;

        float closestDistance = Mathf.Infinity;
        int closestIndex = -1;

        for (int i = 0; i < waypoints.Length; i++)
        {
            Vector2 direction =
                (Vector2)waypoints[i].position -
                (Vector2)feetPoint.position;

            float distance = direction.magnitude;

            RaycastHit2D hit = Physics2D.CircleCast(
                feetPoint.position,
                returnCheckRadius,
                direction.normalized,
                distance,
                obstacleLayers
            );

            if (hit.collider == null &&
                distance < closestDistance)
            {
                closestDistance = distance;
                closestIndex = i;
            }
        }

        if (closestIndex == -1)
            return false;

        currentWaypoint = closestIndex;

        return true;
    }

    private bool CheckCapture()
    {
        if (!playerDetected || playerFeetPoint == null
            || feetPoint == null || playerHealth == null)
            return false;

        float distance = Vector2.Distance(
            feetPoint.position,
            playerFeetPoint.position
        );

        if (distance <= captureDistance)
        {
            RaycastHit2D obstacle = Physics2D.Linecast(
                feetPoint.position,
                playerFeetPoint.position,
                obstacleLayers
            );

            if (obstacle.collider != null)
                return false;

            returningToPatrol = true;

            rb.linearVelocity = Vector2.zero;

            playerHealth.TakeDamage(attackDamage);

            return true;
        }

        return false;
    }
}