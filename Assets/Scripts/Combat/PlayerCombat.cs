using UnityEngine;
using UnityEngine.InputSystem;

// Gestiona el ataque del jugador mediante una acción de entrada, un radio de alcance y un tiempo de espera entre ataques.
public class PlayerCombat : MonoBehaviour
{
    // Acción de ataque configurada en el Input System.
    [Header("Input Settings")]
    [SerializeField] InputActionReference attackAction;

    // Punto de origen, alcance, daño y tiempo mínimo entre ataques.
    [Header("Attack Settings")]
    [SerializeField] Transform feetPoint;
    [SerializeField] float attackRadius = 0.8f;
    [SerializeField] int attackDamage = 1;
    [SerializeField] float attackCooldown = 0.7f;

    // Capas de enemigos a detectar y capas de obstáculos que impiden golpear.
    [Header("Layer Settings")]
    [SerializeField] LayerMask enemyLayers;
    [SerializeField] LayerMask obstacleLayers;

    // Instante a partir del cual se podrá ejecutar otro ataque.
    private float nextAttackTime = 0f;

    // Activamos la acción y asociamos el evento performed a nuestro método de ataque.
    private void OnEnable()
    {
        attackAction.action.Enable();
        attackAction.action.performed += OnAttack;
    }

    // Eliminamos la suscripción y desactivamos la acción para evitar eventos cuando no corresponda.
    private void OnDisable()
    {
        attackAction.action.performed -= OnAttack;
        attackAction.action.Disable();
    }

    // Recibe la entrada del jugador e impide atacar si la partida está detenida o no hay referencia a los pies.
    private void OnAttack(InputAction.CallbackContext context)
    {
        if (Time.timeScale == 0f || feetPoint == null)
            return;

        // Bloqueamos los ataques antes de que termine el cooldown.
        if (Time.time < nextAttackTime)
            return;

        // Programamos el siguiente instante permitido aunque no haya un enemigo al alcance.
        nextAttackTime = Time.time + attackCooldown;

        Attack();
    }

    // Busca y selecciona un único enemigo válido dentro del alcance del ataque.
    private void Attack()
    {
        // Obtenemos los colliders cercanos que pertenecen a las capas de enemigos.
        Collider2D[] nearbyEnemies = Physics2D.OverlapCircleAll(
            feetPoint.position,
            attackRadius,
            enemyLayers
        );

        // Guardamos el candidato más cercano y su distancia para compararlo con los demás.
        EnemyHealth closestEnemy = null;
        float closestDistance = Mathf.Infinity;

        foreach (Collider2D nearbyEnemy in nearbyEnemies)
        {
            // Buscamos EnemyHealth también en los padres, porque el collider puede estar en un objeto hijo.
            EnemyHealth enemy =
                nearbyEnemy.GetComponentInParent<EnemyHealth>();

            // Descartamos objetos sin sistema de vida y enemigos ya eliminados.
            if (enemy == null || enemy.IsDead)
                continue;

            // Usamos el centro del collider como objetivo para medir la distancia y comprobar obstáculos.
            Vector2 target = nearbyEnemy.bounds.center;

            float distance = Vector2.Distance(
                feetPoint.position,
                target
            );

            // Descartamos los candidatos cuyo centro queda fuera del radio aunque su collider lo toque.
            if (distance > attackRadius)
                continue;

            // Comprobamos que no haya obstáculos entre el punto de ataque y el enemigo.
            RaycastHit2D obstacle = Physics2D.Linecast(
                feetPoint.position,
                target,
                obstacleLayers
            );

            if (obstacle.collider != null)
                continue;

            // Conservamos únicamente el enemigo válido más cercano.
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestEnemy = enemy;
            }
        }

        // Si encontramos un objetivo, aplicamos el daño; si no, solo registramos el ataque fallido en consola.
        if (closestEnemy != null)
        {
            Debug.Log("Ataque del jugador: " +
                closestEnemy.gameObject.name);

            closestEnemy.TakeDamage(attackDamage);
        }
        else
        {
            Debug.Log("Ataque sin objetivo");
        }
    }

    // Dibuja el alcance del ataque en magenta al seleccionar el jugador en el editor.
    private void OnDrawGizmosSelected()
    {
        if (feetPoint == null)
            return;

        Gizmos.color = Color.magenta;

        Gizmos.DrawWireSphere(
            feetPoint.position,
            attackRadius
        );
    }
}