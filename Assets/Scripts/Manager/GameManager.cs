using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Progression Settings")]
    [SerializeField] int requiredButtons = 5;

    private int activatedButtons = 0;
    private bool gameOver = false;
    private bool hasChapelKey = false;

    public bool AllButtonsActivated
    {
        get
        {
            return activatedButtons >= requiredButtons;
        }
    }

    public bool HasChapelKey
    {
        get
        {
            return hasChapelKey;
        }
    }

    public void RegisterButtonActivation()
    {
        if (gameOver || AllButtonsActivated)
            return;

        activatedButtons++;

        Debug.Log("Botones activados: " +
            activatedButtons + "/" + requiredButtons);

        if (AllButtonsActivated)
        {
            Debug.Log("Primera puerta desbloqueada");
        }
    }

    public void CollectChapelKey()
    {
        if (gameOver || hasChapelKey)
            return;

        hasChapelKey = true;

        Debug.Log("Llave de la capilla recogida");
    }

    public void WinGame()
    {
        if (gameOver || !AllButtonsActivated || !HasChapelKey)
            return;

        gameOver = true;

        Debug.Log("¡VICTORIA! Has completado la partida.");

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        if (gameOver)
            return;

        gameOver = true;

        Debug.Log("Jugador capturado. Reiniciando partida.");

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}