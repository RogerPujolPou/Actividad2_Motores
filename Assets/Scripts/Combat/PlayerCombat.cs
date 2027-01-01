using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    [Header("Input Settings")]
    [SerializeField] InputActionReference attackAction;

    [Header("Attack Settings")]
    [SerializeField] Transform feetPoint;
    [SerializeField] float attackRadius = 0.8f;
    [SerializeField] int attackDamage = 1;
    [SerializeField] float attackCooldown = 0.7f;

    [Header("Layer Settings")]
    [SerializeField] LayerMask enemyLayers;
    [SerializeField] LayerMask obstacleLayers;

    private float nextAttackTime = 0f;

    private void OnEnable()
    {
        attackAction.action.Enable();
        attackAction.action.performed += OnAttack;
    }

    private void OnDisable()
    {
        attackAction.action.performed -= OnAttack;
        attackAction.action.Disable();
    }

    private void OnAttack(InputAction.CallbackContext context)
    {
        if (Time.timeScale == 0f || feetPoint == null)
            return;

        if (Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + attackCooldown;

        Attack();
    }

    private void Attack()
    {
        Collider2D[] nearbyEnemies = Physics2D.OverlapCircleAll(
            feetPoint.position,
            attackRadius,
            enemyLayers
        );

        EnemyHealth closestEnemy = null;
        float closestDistance = Mathf.Infinity;

        foreach (Collider2D nearbyEnemy in nearbyEnemies)
        {
            EnemyHealth enemy =
                nearbyEnemy.GetComponentInParent<EnemyHealth>();

            if (enemy == null || enemy.IsDead)
                continue;

            Vector2 target = nearbyEnemy.bounds.center;

            float distance = Vector2.Distance(
                feetPoint.position,
                target
            );

            if (distance > attackRadius)
                continue;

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
                closestEnemy = enemy;
            }
        }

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