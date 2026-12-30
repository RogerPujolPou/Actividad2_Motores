using UnityEngine;

public class VictoryZone : MonoBehaviour
{
    private GameManager gameManager;

    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (gameManager == null)
            return;

        if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            gameManager.WinGame();
        }
    }
}
