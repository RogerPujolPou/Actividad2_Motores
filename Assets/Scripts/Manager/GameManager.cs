using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Progression Settings")]
    [SerializeField] int requiredButtons = 5;

    private int activatedButtons = 0;
    private bool gameOver = false;

    public bool AllButtonsActivated
    {
        get
        {
            return activatedButtons >= requiredButtons;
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
}