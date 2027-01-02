using UnityEngine;

// Controla la IA del enemigo: patrulla por puntos, detecta y persigue al jugador, intenta regresar a su ruta y le aplica daño si lo alcanza.
public class EnemyPatrol : MonoBehaviour
{
    // Ruta, referencia de los pies, velocidad, tolerancia de llegada y tipo de recorrido (circular o ida y vuelta).
    [Header("Patrol Settings")]
    [SerializeField] Transform patrolRoute;
    [SerializeField] Transform feetPoint;
    [SerializeField] float moveSpeed = 1.5f;
    [SerializeField] float arrivalDistance = 0.05f;
    [SerializeField] bool loop = false;

    // Cuerpo físico y lista de puntos; currentWaypoint indica el destino y patrolDirection indica el sentido de avance.
    private Rigidbody2D rb;
    private Transform[] waypoints;
    private int currentWaypoint = 0;
    private int patrolDirection = 1;

    // Radios para detectar y perder al jugador, y capas que bloquean la línea de visión.
    [Header("Detection Settings")]
    [SerializeField] Transform playerFeetPoint;
    [SerializeField] float detectionRadius = 3f;
    [SerializeField] float loseRadius = 5f;
    [SerializeField] LayerMask obstacleLayers;

    // Estado que indica si el jugador sigue detectado.
    private bool playerDetected = false;

    // Velocidad durante la persecución y distancia mínima a la que el enemigo intenta detenerse.
    [Header("Chase Settings")]
    [SerializeField] float chaseSpeed = 2.5f;
    [SerializeField] float stoppingDistance = 0.1f;

    // Radio usado para comprobar que haya espacio suficiente al volver a un punto de la patrulla.
    [Header("Return Settings")]
    [SerializeField] float returnCheckRadius = 0.35f;

    // Indica que habrá que recuperar la ruta tras una persecución.
    private bool returningToPatrol = false;

    // Distancia máxima de ataque y daño que se intenta aplicar a la vida del jugador.
    [Header("Attack Settings")]
    [SerializeField] float captureDistance = 0.30f;
    [SerializeField] int attackDamage = 1;

    // Referencia al sistema de vida del jugador para poder solicitar daño.
    private PlayerHealth playerHealth;

    // Inicializamos las referencias y construimos la ruta a partir de los hijos del objeto patrolRoute.
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        playerHealth = FindAnyObjectByType<PlayerHealth>();

        if (patrolRoute == null)
            return;

        // Creamos un array con tantos elementos como puntos tenga la ruta en la jerarquía.
        waypoints = new Transform[patrolRoute.childCount];

        // Guardamos los puntos en el mismo orden en el que aparecen como hijos.
        for (int i = 0; i < waypoints.Length; i++)
        {
            waypoints[i] = patrolRoute.GetChild(i);
        }
    }

    // La IA se actualiza en cada paso de física: primero detección y ataque, después persecución o patrulla.
    private void FixedUpdate()
    {
        // Comprobamos la visibilidad antes de elegir qué comportamiento ejecutar.
        DetectPlayer();

        // Si el enemigo está en condiciones de atacar, no realiza otro movimiento en este paso.
        if (CheckCapture())
            return;

        // Si detectamos al jugador, la persecución tiene prioridad sobre la patrulla.
        if (playerDetected && playerFeetPoint != null
            && feetPoint != null)
        {
            // Recordamos que, al perder al jugador, será necesario recuperar la ruta.
            returningToPatrol = true;

            ChasePlayer();
            return;
        }

        // Sin una ruta válida de al menos dos puntos, detenemos el movimiento de patrulla.
        if (waypoints == null || waypoints.Length < 2
            || feetPoint == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // Tras perder al jugador, buscamos un punto cercano al que se pueda llegar en línea recta.
        if (returningToPatrol)
        {
            // Si no encontramos un camino libre, nos detenemos y volveremos a intentarlo en el siguiente paso de física.
            if (!FindClosestReachableWaypoint())
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }

            returningToPatrol = false;
        }

        // Calculamos el desplazamiento desde los pies del enemigo hasta el waypoint actual.
        Vector2 target = waypoints[currentWaypoint].position;
        Vector2 direction = target - (Vector2)feetPoint.position;

        // Cuando estamos suficientemente cerca del punto, seleccionamos el siguiente.
        if (direction.magnitude <= arrivalDistance)
        {
            NextWaypoint();
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // Limitamos la velocidad para no avanzar más que la distancia pendiente en un paso de física.
        float speed = Mathf.Min(
            moveSpeed,
            direction.magnitude / Time.fixedDeltaTime
        );

        // Aplicamos la dirección normalizada y la velocidad calculada al Rigidbody2D.
        rb.linearVelocity = direction.normalized * speed;
    }

    // Selecciona el siguiente punto según la modalidad de patrulla.
    private void NextWaypoint()
    {
        // En el recorrido circular, el módulo devuelve el índice a cero al finalizar la ruta.
        if (loop)
        {
            currentWaypoint =
                (currentWaypoint + 1) % waypoints.Length;
        }
        else
        {
            // En el recorrido de ida y vuelta invertimos el sentido al llegar a uno de los extremos.
            if (currentWaypoint == waypoints.Length - 1)
                patrolDirection = -1;
            else if (currentWaypoint == 0)
                patrolDirection = 1;

            currentWaypoint += patrolDirection;
        }
    }

    // Detenemos el movimiento físico al desactivar al enemigo o su script.
    private void OnDisable()
    {
        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }

    // Comprueba si el jugador está dentro del alcance y si existe una línea de visión libre de obstáculos.
    private void DetectPlayer()
    {
        if (playerFeetPoint == null || feetPoint == null)
            return;

        Vector2 direction =
            (Vector2)playerFeetPoint.position -
            (Vector2)feetPoint.position;

        float distance = direction.magnitude;

        bool detected = false;

        // Si ya detectamos al jugador, usamos loseRadius; si no, detectionRadius. Así puede mantenerse la persecución a mayor distancia.
        float activeRadius = playerDetected
            ? loseRadius
            : detectionRadius;

        if (distance <= activeRadius)
        {
            // Lanzamos un rayo 2D desde los pies del enemigo hacia el jugador, filtrando por las capas de obstáculos.
            RaycastHit2D hit = Physics2D.Raycast(
                feetPoint.position,
                direction.normalized,
                distance,
                obstacleLayers
            );

            // Solo consideramos visible al jugador si el rayo no choca con ningún obstáculo.
            detected = hit.collider == null;

            // Mostramos en Scene una línea verde si hay visión y roja si algo la bloquea.
            Debug.DrawLine(
                feetPoint.position,
                playerFeetPoint.position,
                detected ? Color.green : Color.red
            );
        }

        // Actualizamos el estado y escribimos en consola únicamente cuando cambia la detección.
        if (detected != playerDetected)
        {
            playerDetected = detected;

            if (playerDetected)
                Debug.Log("Jugador detectado");
            else
                Debug.Log("Jugador perdido");
        }
    }

    // Muestra los radios de detección (amarillo) y pérdida (rojo) en el editor al seleccionar el enemigo.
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

    // Mueve al enemigo directamente hacia los pies del jugador, respetando la distancia de frenado.
    private void ChasePlayer()
    {
        Vector2 direction =
            (Vector2)playerFeetPoint.position -
            (Vector2)feetPoint.position;

        float distance = direction.magnitude;

        // Si ya está dentro de la distancia de frenado, la velocidad se pone a cero.
        if (distance <= stoppingDistance)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // Limitamos el avance a la distancia restante menos stoppingDistance para evitar sobrepasar el objetivo.
        float speed = Mathf.Min(
            chaseSpeed,
            (distance - stoppingDistance) / Time.fixedDeltaTime
        );

        rb.linearVelocity = direction.normalized * speed;
    }

    // Busca el waypoint más próximo con un trayecto directo libre; no es un sistema de búsqueda de caminos completo.
    private bool FindClosestReachableWaypoint()
    {
        if (waypoints == null || waypoints.Length == 0)
            return false;

        // Inicializamos la búsqueda sin candidato y con una distancia mayor que cualquier distancia válida.
        float closestDistance = Mathf.Infinity;
        int closestIndex = -1;

        // Examinamos todos los puntos de la ruta para encontrar el mejor candidato.
        for (int i = 0; i < waypoints.Length; i++)
        {
            Vector2 direction =
                (Vector2)waypoints[i].position -
                (Vector2)feetPoint.position;

            float distance = direction.magnitude;

            // A diferencia de un rayo, el CircleCast comprueba también el espacio lateral necesario en el recorrido.
            RaycastHit2D hit = Physics2D.CircleCast(
                feetPoint.position,
                returnCheckRadius,
                direction.normalized,
                distance,
                obstacleLayers
            );

            // Solo conservamos un punto si el trayecto está libre y es más cercano que el candidato anterior.
            if (hit.collider == null &&
                distance < closestDistance)
            {
                closestDistance = distance;
                closestIndex = i;
            }
        }

        // Si ningún waypoint es alcanzable directamente, avisamos al controlador devolviendo false.
        if (closestIndex == -1)
            return false;

        // Elegimos el waypoint encontrado como nuevo destino de patrulla.
        currentWaypoint = closestIndex;

        return true;
    }

    // Comprueba si el enemigo puede atacar al jugador y devuelve si ha realizado el intento de ataque.
    private bool CheckCapture()
    {
        // No intentamos atacar si no hay detección o faltan referencias necesarias.
        if (!playerDetected || playerFeetPoint == null
            || feetPoint == null || playerHealth == null)
            return false;

        float distance = Vector2.Distance(
            feetPoint.position,
            playerFeetPoint.position
        );

        // El enemigo solo puede atacar cuando está suficientemente cerca del jugador.
        if (distance <= captureDistance)
        {
            // Comprobamos que no haya paredes u otros obstáculos entre ambos, aunque estén cerca.
            RaycastHit2D obstacle = Physics2D.Linecast(
                feetPoint.position,
                playerFeetPoint.position,
                obstacleLayers
            );

            if (obstacle.collider != null)
                return false;

            // Recordamos que debe recuperar su ruta cuando termine la persecución.
            returningToPatrol = true;

            rb.linearVelocity = Vector2.zero;

            // Solicitamos aplicar daño. PlayerHealth decide si puede recibirlo según su invulnerabilidad.
            playerHealth.TakeDamage(attackDamage);

            return true;
        }

        return false;
    }
}