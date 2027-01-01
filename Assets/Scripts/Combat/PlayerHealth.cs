using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] int maxHealth = 3;

    [Header("Damage Settings")]
    [SerializeField] float invulnerabilityDuration = 1.5f;

    private int currentHealth;
    private float nextDamageTime = 0f;
    private bool isDead = false;

    private GameManager gameManager;

    public int CurrentHealth
    {
        get { return currentHealth; }
    }

    private void Awake()
    {
        currentHealth = maxHealth;

        gameManager = FindAnyObjectByType<GameManager>();
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
            return;

        if (Time.timeScale == 0f)
            return;

        if (Time.time < nextDamageTime)
            return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        nextDamageTime = Time.time + invulnerabilityDuration;

        Debug.Log("Vida del jugador: " +
            currentHealth + "/" + maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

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