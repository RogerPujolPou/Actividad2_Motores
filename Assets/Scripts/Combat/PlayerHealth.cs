using UnityEngine;

// Gestiona la vida del jugador, la invulnerabilidad temporal tras recibir daño y el reinicio por muerte.
public class PlayerHealth : MonoBehaviour
{
    // Vida inicial y máxima del jugador, configurable desde el Inspector.
    [Header("Health Settings")]
    [SerializeField] int maxHealth = 3;

    // Tiempo de invulnerabilidad después de recibir un golpe, para evitar perder toda la vida de forma instantánea.
    [Header("Damage Settings")]
    [SerializeField] float invulnerabilityDuration = 1.5f;

    // Estado actual de la vida, tiempo del próximo daño permitido y estado de muerte.
    private int currentHealth;
    private float nextDamageTime = 0f;
    private bool isDead = false;

    private GameManager gameManager;

    // Propiedad de lectura para consultar la vida sin permitir que otros scripts la modifiquen directamente.
    public int CurrentHealth
    {
        get { return currentHealth; }
    }

    // Inicializamos la vida al máximo y buscamos el gestor de la partida.
    private void Awake()
    {
        currentHealth = maxHealth;

        gameManager = FindAnyObjectByType<GameManager>();
    }

    // Método que utilizan los enemigos para intentar restar vida al jugador.
    public void TakeDamage(int damage)
    {
        // Ignoramos los golpes si el jugador está muerto o el daño no es positivo.
        if (isDead || damage <= 0)
            return;

        // No permitimos recibir daño mientras el tiempo del juego está detenido.
        if (Time.timeScale == 0f)
            return;

        // Si el jugador sigue en el periodo de invulnerabilidad, no pierde vida.
        if (Time.time < nextDamageTime)
            return;

        // Restamos el daño sin permitir que la vida sea negativa y fijamos cuándo podrá recibir otro golpe.
        currentHealth = Mathf.Max(0, currentHealth - damage);

        nextDamageTime = Time.time + invulnerabilityDuration;

        Debug.Log("Vida del jugador: " +
            currentHealth + "/" + maxHealth);

        // Si la vida llega a cero, ejecutamos el procedimiento de muerte.
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // Marcamos la muerte y solicitamos al GameManager que recargue el nivel conservando los checkpoints.
    private void Die()
    {
        isDead = true;

        Debug.Log("El jugador ha muerto.");

        if (gameManager != null)
        {
            gameManager.RestartGame();
        }
    }
}