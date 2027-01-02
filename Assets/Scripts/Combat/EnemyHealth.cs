using UnityEngine;

// Gestiona los puntos de vida de un enemigo y lo desactiva cuando recibe suficiente daño.
public class EnemyHealth : MonoBehaviour
{
    // Cantidad máxima de vida configurable desde el Inspector.
    [Header("Health Settings")]
    [SerializeField] int maxHealth = 3;

    // Vida actual y estado de muerte del enemigo.
    private int currentHealth;
    private bool isDead = false;

    // Propiedad de lectura para consultar la vida actual.
    public int CurrentHealth
    {
        get { return currentHealth; }
    }
    
    // Permite que otros scripts, como PlayerCombat, comprueben si el enemigo sigue siendo un objetivo válido.
    public bool IsDead
    {
        get { return isDead; }
    }

    // Al inicializar el enemigo, su vida empieza al máximo.
    private void Awake()
    {
        currentHealth = maxHealth;
    }

    // Recibe el daño solicitado por el ataque del jugador.
    public void TakeDamage(int damage)
    {
        // Ignoramos daños no positivos, golpes sobre enemigos eliminados y golpes cuando el tiempo está detenido.
        if (isDead || damage <= 0)
            return;

        if (Time.timeScale == 0f)
            return;

        // Restamos el daño limitando el resultado a un mínimo de cero.
        currentHealth = Mathf.Max(0, currentHealth - damage);

        Debug.Log(gameObject.name + " - Vida: " +
            currentHealth + "/" + maxHealth);

        // Cuando ya no quedan puntos de vida, eliminamos al enemigo de la partida actual.
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // Cómo eliminamos al enemigo de la partida actual.
    private void Die()
    {
        isDead = true;

        Debug.Log("Enemigo eliminado: " + gameObject.name);

        gameObject.SetActive(false);
    }
}