using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private bool gameOver = false;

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